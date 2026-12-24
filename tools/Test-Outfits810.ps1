[CmdletBinding()]
param([switch]$AllAccessories)
$ErrorActionPreference='Stop'
$project=Split-Path -Parent $PSScriptRoot
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if(!(Test-Path -LiteralPath $fx)){ $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$work=Join-Path $project 'work'
[void][IO.Directory]::CreateDirectory($work)
$exe=Join-Path $work 'Outfits810.exe'
$folder=([string][char]0x53d1)+[char]0x7ed9+[char]0x7528+[char]0x6237
$setup=Join-Path $project "output\$folder\LaoWuCat-Setup-8.1.0.exe"
$sha='3F4F9AC9BCDEAB5C4D8717BC6AB63792041A597F6E93627AA9A95047F23003A4'
& "$fx\csc.exe" /nologo /utf8output /codepage:65001 /optimize+ /target:exe "/lib:$fx\WPF" '/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll' "/out:$exe" (Join-Path $PSScriptRoot 'CheckOutfits.cs')
if($LASTEXITCODE){throw 'Could not compile release rendering checks.'}
$checks=@($setup,$sha)
$report='qa810-outfits.log'
if($AllAccessories){$checks+='all-accessories';$report='qa810-accessories.log'}
else {
    $checks+='collector'
    $checks+=Join-Path $project "output\$folder\LaoWuCat-Setup-8.0.6.exe"
    $checks+='970901E1B519E311386F6FDC807C428BC9CA52007C0541A559CD9A85E2B76881'
}
& $exe @checks | Tee-Object -FilePath (Join-Path $work $report)
if($LASTEXITCODE){throw 'Rendering check failed.'}
