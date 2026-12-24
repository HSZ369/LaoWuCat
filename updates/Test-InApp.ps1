[CmdletBinding()]
param([switch]$PreviousMigration)
$from=if($PreviousMigration){'8.0.2'}else{'8.1.1'}
$to=if($PreviousMigration){'8.0.3'}else{'8.2.0'}
$ErrorActionPreference='Stop'
$project=Split-Path -Parent $PSScriptRoot
$scratch=Join-Path $PSScriptRoot 'scratch'
$id=[guid]::NewGuid().ToString('N')
$session=Join-Path $scratch $id
[void][IO.Directory]::CreateDirectory($session)
Write-Host "Isolated update session $session"
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (!(Test-Path -LiteralPath "$fx\csc.exe")) {$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'}
$utf8=[Text.UTF8Encoding]::new($true)
Push-Location -LiteralPath $project
try {
    $common=@('/nologo','/optimize+','/utf8output','/codepage:65001','/platform:anycpu','/target:winexe',
        "/lib:$fx\WPF",'/win32manifest:app\Client.manifest','/win32icon:assets\app.ico',
        '/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll,System.Core.dll,System.Drawing.dll,System.Windows.Forms.dll,System.Net.Http.dll,System.Web.Extensions.dll,System.Security.dll,System.Xml.dll,Microsoft.CSharp.dll')
    $sourceFiles=@('updates\tests\InAppFlow.cs','updates\UpdateClient.cs','updates\Delivery.cs','updates\AtlasBlock.cs','updates\InAppUpdate.cs')
    $art=@('/resource:assets\frames.txt,frames.txt','/resource:assets\app.ico,app.ico')
    $art+=@(& .\tools\SkinResources.ps1 -Framework $fx -CacheRoot $session)
    if($PreviousMigration){$common+='/define:PREVIOUS_MIGRATION'}
    foreach($version in @($from,$to)) {
        $folder=Join-Path $session $version
        [void][IO.Directory]::CreateDirectory($folder)
        $meta=Join-Path $folder 'Version.cs'
        [IO.File]::WriteAllText($meta,@"
using System.Reflection;
[assembly:System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]
[assembly:AssemblyProduct("老吴的猫")]
[assembly:AssemblyTitle("老吴的猫")]
[assembly:AssemblyCompany("老吴")]
[assembly:AssemblyVersion("$version.0")]
[assembly:AssemblyFileVersion("$version.0")]
[assembly:AssemblyInformationalVersion("$version")]
"@,$utf8)
        $client=Join-Path $folder 'LaoWuCat.exe'
        $worker=Join-Path $folder 'LaoWuCat.Update.exe'
        & "$fx\csc.exe" @common "/out:$worker" /main:LaoWuCat.UpdateWorker /define:INAPP /define:INAPP_TEST /define:HARNESS $meta @sourceFiles updates\UpdateWorker.cs installer\Engine.cs installer\Shell.cs installer\InPlace.cs
        if($LASTEXITCODE){throw 'Isolated worker build failed.'}
        & "$fx\csc.exe" @common @art "/out:$client" /main:LaoWuCat.InAppFlow /define:TEST "/resource:$worker,LaoWuCat.Update.exe" $meta @sourceFiles app\*.cs pet\*.cs tests\*.cs updates\Publisher.cs updates\PublisherCredentials.cs
        if($LASTEXITCODE){throw 'Isolated client build failed.'}
        $fixture=Join-Path $folder 'LaoWuCatSetup.exe'
        & .\installer\Build.ps1 -Version $version -AppPath $client -OutputPath $fixture
        if($version -eq $from) {
            $old=$client
            $oldRemove=Join-Path $folder 'LaoWuCatUninstall.exe'
            $assembly=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes($fixture))
            $inputStream=$assembly.GetManifestResourceStream('Remove.exe')
            $outputStream=[IO.File]::Create($oldRemove)
            try{$inputStream.CopyTo($outputStream)}finally{$inputStream.Dispose();$outputStream.Dispose()}
        }
    }
    foreach ($scenario in @('success','restore','save','local')) {
        $homePath=Join-Path $session $scenario
        [void][IO.Directory]::CreateDirectory($homePath)
        Copy-Item -LiteralPath $old,$oldRemove -Destination $homePath
        [IO.File]::WriteAllText((Join-Path $homePath 'TEST-ONLY'),$id)
        $expected="--updated $to"
        if ($scenario -eq 'local') {
            [IO.File]::WriteAllText((Join-Path $homePath 'simulate-offline'),'test')
        }
        if ($scenario -eq 'save') {
            [IO.File]::WriteAllText((Join-Path $homePath 'simulate-save-failure'),'test')
        }
        if ($scenario -eq 'restore') {
            [IO.File]::WriteAllText((Join-Path $homePath 'simulate-bad-start'),'9')
            $expected="--update-restored $from"
        }
        $exe=Join-Path $homePath 'LaoWuCat.exe'
        $process=Start-Process -FilePath $exe -ArgumentList ('"'+$fixture+'"') -WorkingDirectory $project -WindowStyle Hidden -PassThru
        if (!$process.WaitForExit(30000)) {throw "Handoff did not finish for $scenario."}
        $errorFile=Join-Path $homePath 'failure'
        $finished=Join-Path $homePath 'finished'
        $log=Join-Path $homePath 'result.log'
        $deadline=[DateTime]::UtcNow.AddSeconds(25)
        while ($process.ExitCode -eq 0 -and !(Test-Path -LiteralPath $errorFile) -and !(Test-Path -LiteralPath $finished) -and [DateTime]::UtcNow -lt $deadline) {
            Start-Sleep -Milliseconds 120
        }
        if(Test-Path -LiteralPath $log){Get-Content -LiteralPath $log}
        if(Test-Path -LiteralPath $errorFile){throw [IO.File]::ReadAllText($errorFile)}
        if(!(Test-Path -LiteralPath $finished) -or [IO.File]::ReadAllText($finished) -ne $expected){throw "Handoff $scenario failed, exit $($process.ExitCode)."}
        Write-Host "PASS $expected"
        Start-Sleep -Milliseconds 1050
        $leftovers=Get-ChildItem -LiteralPath $homePath -Force -File | Where-Object {$_.Extension -in @('.tmp','.bak')}
        if ($leftovers) {throw 'Staging files remain.'}
        if ($scenario -in @('success','local') -and (Get-ChildItem -LiteralPath (Join-Path $homePath 'Updates') -Filter '*.lwupdate' -Recurse -File)) {throw 'Package cache not removed.'}
        if ((Get-ChildItem -LiteralPath (Join-Path $homePath 'Updates') -Filter '*.exe' -Recurse -File)) {throw 'Worker not removed.'}
        Write-Host "PASS $scenario clean-up"
    }
    $allowed=[IO.Path]::GetFullPath($scratch).TrimEnd('\')+'\'
    $actual=(Resolve-Path -LiteralPath $session).Path
    if ($actual.StartsWith($allowed,[StringComparison]::OrdinalIgnoreCase) -and [IO.Path]::GetFileName($actual) -eq $id -and [IO.File]::ReadAllText((Join-Path $actual 'success\TEST-ONLY')) -eq $id) {
        Remove-Item -LiteralPath $actual -Force -Recurse
    }
} finally {Pop-Location}
