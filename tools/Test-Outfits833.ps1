[CmdletBinding()]
param([switch]$AllAccessories)
$ErrorActionPreference='Stop'
$project=Split-Path -Parent $PSScriptRoot
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if(!(Test-Path -LiteralPath $fx)){ $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$work=Join-Path $project 'work'
[void][IO.Directory]::CreateDirectory($work)
$exe=Join-Path $work ('Outfits833-'+$AllAccessories.IsPresent+'.exe')
$folder=([string][char]0x53d1)+[char]0x7ed9+[char]0x7528+[char]0x6237
$setup=Join-Path $project "output\$folder\LaoWuCat-Setup-8.3.3.exe"
$sha='80195835E1EFC326FB4AC7BEA7428F52CAAFE0C08D755BFCFB1828E62B754338'
& "$fx\csc.exe" /nologo /utf8output /codepage:65001 /optimize+ /target:exe "/lib:$fx\WPF" '/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll' "/out:$exe" (Join-Path $PSScriptRoot 'CheckOutfits.cs')
if($LASTEXITCODE){throw 'Could not compile release rendering checks.'}
$checks=@($setup,$sha)
$report='qa833-outfits.log'
if($AllAccessories){$checks+='all-accessories';$report='qa833-accessories.log'}
else {
    $checks+='collector'
    $checks+=Join-Path $project "output\$folder\LaoWuCat-Setup-8.3.2.exe"
    $checks+='9237B0711FB59FF408AB8B7A85C089A1957CA969BAE4F2A37F98DD3973139E74'
}
& $exe @checks | Tee-Object -FilePath (Join-Path $work $report)
if($LASTEXITCODE){throw 'Rendering check failed.'}
