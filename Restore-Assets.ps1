# SPDX-License-Identifier: GPL-3.0-only
[CmdletBinding(DefaultParameterSetName='File')]
param(
    [Parameter(Mandatory,ParameterSetName='File',Position=0)][string]$InstallerPath,
    [Parameter(Mandatory,ParameterSetName='Download')][switch]$Download
)
$ErrorActionPreference='Stop'
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if(!(Test-Path -LiteralPath "$fx\csc.exe")){$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'}
$inputFile=if($Download){'--download'}else{(Get-Item -LiteralPath $InstallerPath -ErrorAction Stop).FullName}
$work=Join-Path $PSScriptRoot 'work'
[void][IO.Directory]::CreateDirectory($work)
$exe=Join-Path $work ('RestoreAssets-'+[guid]::NewGuid().ToString('N')+'.exe')
$files=@('tools\RestoreAssets.cs','updates\UpdateClient.cs','updates\AtlasBlock.cs','updates\Delivery.cs','updates\PublisherKey.cs') | ForEach-Object {Join-Path $PSScriptRoot $_}
try {
    & "$fx\csc.exe" /nologo /optimize+ /utf8output /codepage:65001 /target:exe '/r:System.Net.Http.dll,System.Web.Extensions.dll,System.Security.dll' "/out:$exe" @files
    if($LASTEXITCODE){throw 'Could not compile the artwork reader.'}
    & $exe (Join-Path $PSScriptRoot 'assets') $inputFile
    if($LASTEXITCODE){throw 'Could not verify or restore the official artwork. Please use the original 8.2.0 installer.'}
} finally {
    if(Test-Path -LiteralPath $exe -PathType Leaf){Remove-Item -LiteralPath $exe -Force}
}
