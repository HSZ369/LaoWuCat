[CmdletBinding()]
param([string] $AppPath)
$ErrorActionPreference = 'Stop'
$testRoot = Join-Path $PSScriptRoot '.tests'
$session = Join-Path $testRoot ([guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($session) | Out-Null
Write-Host "Session: $session"
[IO.File]::WriteAllText((Join-Path $session 'TEST-ONLY'), 'Sandbox packages only. Never ship.')
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) { $compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
function New-Fixture([string] $Version) {
    $path = Join-Path $session "input-$Version.exe"
    $src = Join-Path $session "input-$Version.cs"
    [IO.File]::WriteAllText($src, "[assembly:System.Reflection.AssemblyVersion(""$Version"")] class CatFixture{static void Main(){ System.Console.WriteLine(""$Version""); }}")
    & $compiler /nologo /target:winexe "/out:$path" $src
    if ($LASTEXITCODE -ne 0) { throw "Failed to build input $Version" }
    return $path
}
function Invoke-PackageCheck([string] $File, [string] $Mode) {
    & $File $Mode
    if ($LASTEXITCODE -ne 0) { throw "Failed: $Mode" }
}
$two = if ($AppPath) { (Get-Item -LiteralPath $AppPath).FullName } else { New-Fixture '8.0.6' }
# Exercise the same version number as the embedded app, including the UI.
$version = [Reflection.AssemblyName]::GetAssemblyName($two).Version
if ($version.Build -gt 0) {
    $previous = '{0}.{1}.{2}' -f $version.Major,$version.Minor,($version.Build-1)
} elseif ($version.Minor -gt 0) {
    $previous = '{0}.{1}.0' -f $version.Major,($version.Minor-1)
} elseif ($version.Major -gt 0) {
    $previous = '{0}.0.0' -f ($version.Major-1)
} else { throw 'The test upgrade requires a version greater than 0.0.0.' }
$one = New-Fixture $previous
$old = Join-Path $session 'old.exe'
$new = Join-Path $session 'new.exe'
& (Join-Path $PSScriptRoot 'Build.ps1') -AppPath $one -OutputPath $old -Version $previous -TestBuild
& (Join-Path $PSScriptRoot 'Build.ps1') -AppPath $two -OutputPath $new -Version ($version.ToString(3)) -TestBuild
Invoke-PackageCheck $new 'startup'
Invoke-PackageCheck $old 'first'
Invoke-PackageCheck $new 'upgrade'
Invoke-PackageCheck $old 'downgrade'
Invoke-PackageCheck $new 'repair'
Invoke-PackageCheck $new 'remove'
Invoke-PackageCheck $new 'modified'
Write-Host "All checks passed. UI snapshots: $session"
