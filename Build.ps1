# SPDX-License-Identifier: GPL-3.0-only
[CmdletBinding()]
param(
    [ValidatePattern('^\d+\.\d+\.\d+$')][string]$Version='8.0.5',
    [string]$SourceFile,
    [switch]$Test,
    [switch]$AppOnly,
    [switch]$ClientTest
)
$ErrorActionPreference='Stop'
if (!$PSBoundParameters.ContainsKey('SourceFile')) {
    $SourceFile=Join-Path $PSScriptRoot 'updates\PublicChannel.json'
}
if ($SourceFile) {$SourceFile=(Resolve-Path -LiteralPath $SourceFile).Path}
Push-Location $PSScriptRoot
try {
    $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
    if (!(Test-Path -LiteralPath "$fx\csc.exe")) {$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'}
    $setupName="LaoWuCat-Setup-$Version.exe"
    $setup=Join-Path $PWD "output\发给用户\$setupName"
    $buildDir=Join-Path $PWD 'work'
    if (!(Test-Path -LiteralPath 'assets\app.ico') -or !(Test-Path -LiteralPath 'assets\breeds\orange.png')) {
        throw 'Missing artwork. Use Restore-Assets.ps1 -InstallerPath <official setup 8.0.5> or provide your own artwork. See assets/README.md.'
    }
    # Do not overwrite an existing installer, including a signed reference build.
    if (!$Test -and !$ClientTest -and !$AppOnly -and (Test-Path -LiteralPath $setup)) {
        $buildDir=Join-Path $buildDir 'rebuild'
        $setup=Join-Path $buildDir $setupName
        Write-Host "Version $Version already packaged. Local rebuild only: $setup"
    }
    [void][IO.Directory]::CreateDirectory($buildDir)
    $fileName=Join-Path $buildDir 'LaoWuCat.exe'
    $target=@('/target:winexe','/main:LaoWuCat.Launch')
    if ($Test) {$fileName=Join-Path $buildDir 'Review.exe';$target=@('/target:exe','/define:TEST','/main:LaoWuCat.Checks')}
    if ($ClientTest) {$fileName=Join-Path $buildDir 'Sandbox.exe';$target=@('/target:winexe','/define:SANDBOX','/main:LaoWuCat.Launch')}
    $app=[IO.Path]::GetFullPath($fileName)
    $meta=@"
using System.Reflection;
[assembly:System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]
[assembly:AssemblyProduct("老吴的猫")]
[assembly:AssemblyTitle("老吴的猫")]
[assembly:AssemblyCompany("老吴")]
[assembly:AssemblyFileVersion("$Version.0")]
[assembly:AssemblyVersion("$Version.0")]
[assembly:AssemblyInformationalVersion("$Version")]
"@
    $versionFile=Join-Path $buildDir 'Version.cs'
    [IO.File]::WriteAllText($versionFile,$meta,[Text.UTF8Encoding]::new($true))
    $refs=@('/nologo','/optimize+','/utf8output','/codepage:65001','/platform:anycpu',"/out:$app","/lib:$fx\WPF",'/win32manifest:app\Client.manifest','/win32icon:assets\app.ico',
        '/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll,System.Core.dll,System.Drawing.dll,System.Windows.Forms.dll,System.Net.Http.dll,System.Web.Extensions.dll,System.Security.dll,System.Xml.dll',
        '/resource:assets\frames.txt,frames.txt','/resource:assets\app.ico,app.ico')
    $files=Get-ChildItem -Path 'assets\original','assets\breeds' -File -Filter '*.png'
    foreach ($file in $files) {$refs+="/resource:$($file.FullName),$($file.Name)"}
    if ($SourceFile) {$refs+="/resource:$SourceFile,LaoWuCat.Default.lwsource"}
    $worker=Join-Path $buildDir 'LaoWuCat.Update.exe'
    $workerArgs=@('/nologo','/optimize+','/utf8output','/codepage:65001','/platform:anycpu','/target:winexe',
        '/main:LaoWuCat.UpdateWorker','/define:INAPP',"/out:$worker","/lib:$fx\WPF",'/win32manifest:app\Client.manifest','/win32icon:assets\app.ico',
        '/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll,System.Core.dll,System.Drawing.dll,System.Windows.Forms.dll,System.Net.Http.dll,System.Web.Extensions.dll,System.Security.dll,System.Xml.dll,Microsoft.CSharp.dll')
    if ($SourceFile) {$workerArgs+="/resource:$SourceFile,LaoWuCat.Default.lwsource"}
    $workerSources=@($versionFile,'updates\UpdateClient.cs','updates\Delivery.cs','updates\AtlasBlock.cs','updates\PublisherKey.cs','updates\InAppUpdate.cs',
        'updates\UpdateWorker.cs','installer\Engine.cs','installer\Shell.cs','installer\InPlace.cs')
    & "$fx\csc.exe" @workerArgs @workerSources
    if ($LASTEXITCODE) {throw 'Embedded updater build failed'}
    $refs+="/resource:$worker,LaoWuCat.Update.exe"
    $sources=@($versionFile,'app\*.cs','pet\*.cs','updates\UpdateClient.cs','updates\Delivery.cs','updates\AtlasBlock.cs','updates\PublisherKey.cs','updates\InAppUpdate.cs')
    if ($Test) {$sources+='tests\*.cs'}
    & "$fx\csc.exe" @target @refs @sources
    if ($LASTEXITCODE) {throw 'Client build failed'}
    Write-Host "Built $app"
    if ($Test -or $ClientTest -or $AppOnly) {return}
    & .\installer\Build.ps1 -AppPath $app -OutputPath $setup -Version $Version
    Write-Host "Setup SHA256 $((Get-FileHash -LiteralPath $setup).Hash)"
} finally { Pop-Location }
