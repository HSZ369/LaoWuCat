[CmdletBinding()]
param([switch]$AllAccessories)
$ErrorActionPreference='Stop'
$project=Split-Path -Parent $PSScriptRoot
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if(!(Test-Path -LiteralPath $fx)){ $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$work=Join-Path $project 'work'
[void][IO.Directory]::CreateDirectory($work)
$exe=Join-Path $work ('Outfits851-'+$AllAccessories.IsPresent+'.exe')
$folder=([string][char]0x53d1)+[char]0x7ed9+[char]0x7528+[char]0x6237
$setup=Join-Path $project "output\$folder\LaoWuCat-Setup-8.5.1.exe"
$sha='D50281B5C5DF252F3A1EB73609AFCA714DB18EC0BB9630F3920037ED513795FB'
& "$fx\csc.exe" /nologo /utf8output /codepage:65001 /optimize+ /target:exe "/lib:$fx\WPF" '/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll' "/out:$exe" (Join-Path $PSScriptRoot 'CheckOutfits.cs')
if($LASTEXITCODE){throw 'Could not compile release rendering checks.'}
$checks=@($setup,$sha)
$report='qa851-outfits.log'
if($AllAccessories){$checks+='all-accessories';$report='qa851-accessories.log'}

& $exe @checks | Tee-Object -FilePath (Join-Path $work $report)
if($LASTEXITCODE){throw 'Rendering check failed.'}
