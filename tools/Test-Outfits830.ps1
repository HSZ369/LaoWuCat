[CmdletBinding()]
param([switch]$AllAccessories)
$ErrorActionPreference='Stop'
$project=Split-Path -Parent $PSScriptRoot
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if(!(Test-Path -LiteralPath $fx)){ $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$work=Join-Path $project 'work'
[void][IO.Directory]::CreateDirectory($work)
$exe=Join-Path $work 'Outfits830.exe'
$folder=([string][char]0x53d1)+[char]0x7ed9+[char]0x7528+[char]0x6237
$setup=Join-Path $project "output\$folder\LaoWuCat-Setup-8.3.0.exe"
$sha='296863B83232215F5E06676E62845B1934DE11A5BD3EC13E118246EA23457159'
& "$fx\csc.exe" /nologo /utf8output /codepage:65001 /optimize+ /target:exe "/lib:$fx\WPF" '/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll' "/out:$exe" (Join-Path $PSScriptRoot 'CheckOutfits.cs')
if($LASTEXITCODE){throw 'Could not compile release rendering checks.'}
$checks=@($setup,$sha)
$report='qa830-outfits.log'
if($AllAccessories){$checks+='all-accessories';$report='qa830-accessories.log'}
else {
    $checks+='collector'
    $checks+=Join-Path $project "output\$folder\LaoWuCat-Setup-8.2.0.exe"
    $checks+='04B55E0A4D7AF1A4093407BB20B466A062EC6AE3ADAAB99A40A392F3084973F9'
}
& $exe @checks | Tee-Object -FilePath (Join-Path $work $report)
if($LASTEXITCODE){throw 'Rendering check failed.'}
