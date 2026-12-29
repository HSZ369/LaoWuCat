# TEST build only. Real UDP discovery, invitations and encrypted room traffic
# over loopback. Each running seat gets a new process and a synthetic profile.
[CmdletBinding()]
param(
    [string]$ExePath=(Join-Path $PSScriptRoot '..\work\Review.exe'),
    [ValidateSet(4,5)][int[]]$Kinds=@(4,5),
    [ValidateSet(2,4)][int[]]$HumanCounts=@(4,2),
    [ValidateSet(0,5000,100000)][int[]]$Units=@(0,100000),
    [ValidateRange(30,360)][int]$TimeoutSeconds=175
)
$ErrorActionPreference='Stop'
$exe=Get-Item -LiteralPath $ExePath
if($exe.Name -ne 'Review.exe' -or $exe.PSIsContainer -or !$Kinds.Count -or !$HumanCounts.Count -or !$Units.Count){
    throw 'Supply a TEST Review.exe with at least one room configuration.'
}
$root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\work\v860\lan'))
$run=Join-Path $root ('run-'+[guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($run)
$summary=Join-Path $run 'summary.log'
$seen=@{}
$completed=0
"Loopback evidence $run" | Tee-Object -FilePath $summary
"TEST SHA256 $((Get-FileHash -LiteralPath $exe.FullName -Algorithm SHA256).Hash)" | Tee-Object -FilePath $summary -Append
foreach($kind in $Kinds){
    foreach($humans in $HumanCounts){
        foreach($unit in $Units){
            $folder=Join-Path $run "kind-$kind-humans-$humans-unit-$unit"
            [void][IO.Directory]::CreateDirectory($folder)
            $sockets=@()
            try{
                for($i=0;$i -lt $humans;$i++){
                    $sockets+=[Net.Sockets.UdpClient]::new([Net.IPEndPoint]::new([Net.IPAddress]::Loopback,0))
                }
                $ports=@($sockets | ForEach-Object {$_.Client.LocalEndPoint.Port})
            }finally{foreach($s in $sockets){$s.Dispose()}}
            $peers=@()
            $clock=[Diagnostics.Stopwatch]::StartNew()
            try{
                for($i=0;$i -lt $humans;$i++){
                    $cli="mj-peer $i $kind $unit "+($ports -join ' ')
                    $p=Start-Process -FilePath $exe.FullName -ArgumentList $cli -WorkingDirectory $folder -WindowStyle Hidden -PassThru -RedirectStandardOutput "$folder/seat-$i.log" -RedirectStandardError "$folder/seat-$i.err"
                    $peers+=$p
                    $null=$p.Handle
                }
                do{
                    $running=0
                    for($i=0;$i -lt $humans;$i++){
                        $p=$peers[$i]
                        if(!$p.HasExited){$running++;continue}
                        $p.WaitForExit()
                        if($p.ExitCode -ne 0){
                            $why=Get-Content -LiteralPath "$folder/seat-$i.err" -Encoding UTF8 -Raw
                            throw "Loopback process failure at $folder seat $i. $why"
                        }
                    }
                    if($clock.Elapsed.TotalSeconds -gt $TimeoutSeconds){throw "Peer timeout at $folder"}
                    if($running){Start-Sleep -Milliseconds 90}
                }while($running)
            }finally{
                foreach($p in $peers){
                    try{if(!$p.HasExited){$p.Kill();[void]$p.WaitForExit(3000)}}finally{$p.Dispose()}
                }
            }
            $logs=@{}
            $processes=@{}
            $balances=@{}
            $wins=@{}
            for($i=0;$i -lt $humans;$i++){
                $lines=@(Get-Content -LiteralPath "$folder/seat-$i.log" -Encoding UTF8 | ForEach-Object {ConvertFrom-Json -InputObject $_})
                if((Get-Item -LiteralPath "$folder/seat-$i.err").Length -or $lines.Count -ne 4 -or
                    ($lines.Event -join ',') -ne 'JOIN,ROUND,ROUND,PASS' -or @($lines|Where-Object {$_.Slot -ne $i}).Count){
                    throw "Incomplete process transcript at $folder seat $i"
                }
                $entry=$lines[0]
                $expectedLinks=if($i -eq 0){$humans-1}else{1}
                if($entry.Kind -ne $kind -or $entry.Humans -ne $humans -or $entry.Unit -ne $unit -or
                    $entry.Port -ne $ports[$i] -or $entry.Initial -ne (20000000+$i) -or $entry.Connections -ne $expectedLinks -or
                    $processes.ContainsKey($entry.Pid) -or $entry.Profile -notmatch "^seat-$i-[a-f0-9]{32}$"){
                    throw "Discovery, roster or profile mismatch at $folder seat $i"
                }
                $processes[$entry.Pid]=$true
                $logs[$i]=$lines
                $balances[$i]=[long]$entry.Initial
                $wins[$i]=0
            }
            $fee=[long]($unit/2)
            $dealer=-1
            foreach($n in 1,2){
                $hostRound=$logs[0][$n]
                $delta=[long[]]$hostRound.Deltas
                $moves=0
                $net=0L
                if($delta.Length -ne 4 -or ($delta|Measure-Object -Sum).Sum -ne 0 -or $hostRound.Frames -lt 2 -or
                    $hostRound.Dealer -notin (0..3) -or $hostRound.Next -notin (0..3) -or ($dealer -ge 0 -and $dealer -ne $hostRound.Dealer)){
                    throw "Score, frame count or dealer at $folder round $n"
                }
                $dealer=$hostRound.Next
                if($unit){
                    if($hostRound.ID -notmatch '^[a-f0-9]{32}$' -or $seen.ContainsKey($hostRound.ID)){throw 'Missing or reused settlement'}
                    $seen[$hostRound.ID]=$true
                }elseif($hostRound.ID){throw 'Friendship table created a paid receipt'}
                for($i=0;$i -lt $humans;$i++){
                    $r=$logs[$i][$n]
                    $expected=if($unit){$delta[$i]-$fee}else{0}
                    if($unit -and $delta[$i] -gt 0){$wins[$i]++}
                    if($r.Round -ne $n -or $r.ID -cne $hostRound.ID -or $r.Public -cne $hostRound.Public -or
                       $r.Frames -ne $hostRound.Frames -or $r.Dealer -ne $hostRound.Dealer -or $r.Next -ne $dealer -or
                       ($r.Deltas -join ',') -cne ($delta -join ',') -or $r.Fee -ne $fee -or $r.Net -ne $expected -or
                       $r.Before -ne $balances[$i] -or $r.After -ne $r.Before+$expected -or $r.Wins -ne $wins[$i] -or $r.Chat -ne $humans*$n -or
                       ($i -gt 0 -and $r.Bots -ne 0) -or ($humans -eq 4 -and $r.Bots -ne 0)){
                        throw "Public replay, settlement or action disagreement at $folder round $n seat $i"
                    }
                    $moves+=$r.Moves+$r.Bots
                    $net+=$r.Net
                    $balances[$i]=$r.After
                }
                if($moves -ne $hostRound.Frames-1 -or ($humans -eq 4 -and $net -ne -$fee*$humans)){
                    throw "Unaccounted for action or wrong net at $folder round $n"
                }
                "ROUND kind=$kind humans=$humans unit=$unit n=$n frames=$($hostRound.Frames) bots=$($hostRound.Bots) deltas=$($delta -join ',') net=$net fees=$($fee*$humans)" |
                    Tee-Object -FilePath $summary -Append
                $completed++
            }
            $leaver=if($kind -eq 4){$humans-1}else{0}
            $writes=if($unit){2}else{0}
            for($i=0;$i -lt $humans;$i++){
                $pass=$logs[$i][3]
                $profile=Join-Path $folder $logs[$i][0].Profile
                $saved=Get-Content -LiteralPath (Join-Path $profile 'home-v8.json') -Encoding UTF8 -Raw | ConvertFrom-Json
                if($pass.Leaver -ne $leaver -or $pass.After -ne $balances[$i] -or $pass.Saves -ne $writes -or
                    $saved.CardRounds -ne $writes -or $saved.CardFees -ne 2*$fee -or $saved.CardWins -ne $wins[$i] -or
                    $saved.LastCardRound -cne $logs[$i][2].ID -or $saved.Total+$saved.CardNet -ne $balances[$i] -or
                    ($i -gt 0 -and ($pass.Proofs -lt 2 -or $pass.Packets -lt $logs[$i][1].Frames+$logs[$i][2].Frames+1))){
                    throw "Third-deal disconnect, proof count or persisted ledger at $folder seat $i"
                }
            }
            "PASS kind=$kind humans=$humans unit=$unit disconnect=$leaver persisted=$humans messages=$($humans*2)" |
                Tee-Object -FilePath $summary -Append
        }
    }
}
"PASS completed=$completed paid=$($seen.Count) disconnects=$($completed/2)" | Tee-Object -FilePath $summary -Append
