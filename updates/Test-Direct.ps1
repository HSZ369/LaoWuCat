[CmdletBinding()]
param([Parameter(Mandatory)][string]$Site, [Parameter(Mandatory)][string]$AppPath, [switch]$DeriveLegacyLayout, [switch]$AssetOnly, [switch]$StaticOnly)
$ErrorActionPreference='Stop'
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (!(Test-Path -LiteralPath "$fx\csc.exe")) { $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$bin=Join-Path $PSScriptRoot 'bin'
[void][IO.Directory]::CreateDirectory($bin)
$exe=Join-Path $bin ('DirectSmoke-'+[guid]::NewGuid().ToString('N')+'.exe')
try {
$files=@('UpdateClient.cs','Delivery.cs','AtlasBlock.cs','PublisherKey.cs','tests\DirectSmoke.cs')| ForEach-Object {Join-Path $PSScriptRoot $_}
& "$fx\csc.exe" /nologo /optimize+ /codepage:65001 /utf8output /target:exe /reference:System.Security.dll /reference:System.Net.Http.dll /reference:System.Web.Extensions.dll "/out:$exe" @files
if($LASTEXITCODE){throw 'Direct probe compilation failed'}
$manifest=(Get-Item -LiteralPath (Join-Path $Site 'feed.json')).FullName
$info=[Text.Encoding]::UTF8.GetString([Convert]::FromBase64String((Get-Content -Raw -LiteralPath $manifest|ConvertFrom-Json).Payload))|ConvertFrom-Json
if($info.Version -notmatch '^\d+\.\d+\.\d+$'){throw 'Missing local package'}
$setup=(Get-Item -LiteralPath (Join-Path $Site ("LaoWuCat-Setup-"+$info.Version+".exe"))).FullName
$check=@($manifest,$setup,(Get-Item -LiteralPath $AppPath).FullName)
if(([int]$AssetOnly.IsPresent+[int]$DeriveLegacyLayout.IsPresent+[int]$StaticOnly.IsPresent) -gt 1){throw 'Choose just one direct check mode.'}
if($DeriveLegacyLayout){$check+='derive'}elseif($AssetOnly){$check+='asset'}elseif($StaticOnly){$check+='static'}
& $exe @check
if($LASTEXITCODE){throw 'Direct check failed'}
} finally {
    if(Test-Path -LiteralPath $exe -PathType Leaf){Remove-Item -LiteralPath $exe -Force}
}
