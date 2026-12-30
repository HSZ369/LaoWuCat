[CmdletBinding()]
param([switch]$AllAccessories)
$ErrorActionPreference='Stop'
$project=Split-Path -Parent $PSScriptRoot
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if(!(Test-Path -LiteralPath $fx)){ $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$work=Join-Path $project 'work'
[void][IO.Directory]::CreateDirectory($work)
$exe=Join-Path $work ('Outfits870-'+$AllAccessories.IsPresent+'.exe')
$folder=([string][char]0x53d1)+[char]0x7ed9+[char]0x7528+[char]0x6237
$setup=Join-Path $project "output\$folder\LaoWuCat-Setup-8.7.0.exe"
$sha='3E5A3F9EDA9257027A26F51CB1863D899B58AEA3D48371D574201B5A6875A560'
& "$fx\csc.exe" /nologo /utf8output /codepage:65001 /optimize+ /target:exe "/lib:$fx\WPF" '/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll' "/out:$exe" (Join-Path $PSScriptRoot 'CheckOutfits.cs')
if($LASTEXITCODE){throw 'Could not compile release rendering checks.'}
$checks=@($setup,$sha)
$report='qa870-outfits.log'
if($AllAccessories){$checks+='all-accessories';$report='qa870-accessories.log'}

& $exe @checks | Tee-Object -FilePath (Join-Path $work $report)
if($LASTEXITCODE){throw 'Rendering check failed.'}
