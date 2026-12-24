[CmdletBinding()]
param(
    [string] $OldSetupPath,
    [string] $NewSetupPath,
    [string] $AppPath,
    [string] $FromVersion = '8.0.1',
    [string] $ToVersion = '8.0.2',
    # Opt in only for trusted local 8.0.2+ builds. This additionally exercises
    # their profile models with throwaway saves. Neither app entry point runs.
    [switch] $ProfileChecks,
    [string] $ScratchRoot
)
$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
if (-not $ScratchRoot) { $ScratchRoot = $PSScriptRoot }
$session = Join-Path (Join-Path $ScratchRoot '.tests') ([guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($session) | Out-Null
$session = (Get-Item -LiteralPath $session).FullName
[IO.File]::WriteAllText((Join-Path $session 'TEST-ONLY'), 'Isolated update checks.')
Write-Host "In-place test session: $session"
if (-not $OldSetupPath) {
    $delivery = ([string][char]0x53d1) + [char]0x7ed9 + [char]0x7528 + [char]0x6237
    $OldSetupPath = Join-Path $project "output\$delivery\LaoWuCat-Setup-$FromVersion.exe"
}
if (-not $AppPath) { $AppPath = Join-Path $project 'work\LaoWuCat.exe' }
if ($ProfileChecks -and [version]$FromVersion -lt [version]'8.0.2') {
    throw 'The profile checks require an 8.0.2 or newer source client.'
}
if (-not $NewSetupPath) {
    $NewSetupPath = Join-Path $session "fixture-$ToVersion.exe"
    & (Join-Path $PSScriptRoot 'Build.ps1') -AppPath $AppPath -OutputPath $NewSetupPath -Version $ToVersion
}
$old = (Get-Item -LiteralPath $OldSetupPath).FullName
$new = (Get-Item -LiteralPath $NewSetupPath).FullName
$app = (Get-Item -LiteralPath $AppPath).FullName
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (-not (Test-Path -LiteralPath "$framework\csc.exe")) { $framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$test = Join-Path $session 'UpdateChecks.exe'
$argsForChecks = @('/nologo','/codepage:65001','/utf8output','/optimize+','/warnaserror+','/target:exe',
    '/define:INAPP','/define:HARNESS','/main:InPlaceChecks',"/out:$test",'/r:Microsoft.CSharp.dll','/r:System.Xaml.dll',
    "/r:$framework\WPF\WindowsBase.dll","/r:$framework\WPF\PresentationCore.dll","/r:$framework\WPF\PresentationFramework.dll")
foreach ($file in @('Engine.cs','Shell.cs','InPlace.cs','InPlaceChecks.cs')) { $argsForChecks += Join-Path $PSScriptRoot $file }
& "$framework\csc.exe" @argsForChecks
if ($LASTEXITCODE -ne 0) { throw 'Failed to compile isolated update checks.' }
# Run one Apply per helper process, matching the production handoff. The .NET
# reflection-only context cannot bind a second copy of the same assembly name.
$log = Join-Path $session 'checks.log'
$profiles = if ($ProfileChecks) { @('enabled', 'disabled') } else { @('classic') }
foreach ($profileCase in $profiles) {
    foreach ($testCase in @('init','wrong','damage','lock','registry','launch','success')) {
        & $test $old $new $app $FromVersion $ToVersion $testCase $profileCase | Tee-Object -FilePath $log -Append
        if ($LASTEXITCODE -ne 0) { throw "In-place update checks failed: $profileCase / $testCase." }
    }
}
Write-Host ("Passed {0} in-place update assertions." -f (Select-String -LiteralPath $log -Pattern '^PASS').Count)
