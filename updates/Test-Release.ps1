[CmdletBinding()]
param([Parameter(Mandatory = $true)][string]$InstallerPath)
$ErrorActionPreference = 'Stop'
$inputFile = (Get-Item -LiteralPath $InstallerPath).FullName
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (!(Test-Path -LiteralPath $framework)) { $framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$bin = Join-Path $PSScriptRoot 'bin'
New-Item -ItemType Directory -Force -Path $bin | Out-Null
$exe = Join-Path $bin ('ReleaseSmoke-' + [guid]::NewGuid().ToString('N') + '.exe')
$sources = @('UpdateClient.cs','Delivery.cs','AtlasBlock.cs','PublisherCredentials.cs','Publisher.cs','Rehearsal.cs','tests\ReleaseSmoke.cs') | ForEach-Object { Join-Path $PSScriptRoot $_ }
try {
    & (Join-Path $framework 'csc.exe') /nologo /optimize+ /codepage:65001 /utf8output /target:exe /reference:System.Security.dll /reference:System.Net.Http.dll /reference:System.Web.Extensions.dll "/out:$exe" @sources
    if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
    & $exe $inputFile
    if ($LASTEXITCODE -ne 0) { throw 'Release test failed.' }
}
finally {
    if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe -Force }
}
