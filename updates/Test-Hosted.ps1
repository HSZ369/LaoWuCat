[CmdletBinding(DefaultParameterSetName = 'Client')]
param(
    [Parameter(Mandatory,ParameterSetName='Client')][string]$InstallerPath,
    [Parameter(ParameterSetName='Client')][switch]$WindowPreview,
    [Parameter(ParameterSetName='Client')][string]$PriorManifest,
    [Parameter(ParameterSetName='Client')][switch]$LocalPair,
    [Parameter(Mandatory,ParameterSetName='Release')][switch]$AssetOnly,
    [Parameter(Mandatory,ParameterSetName='Delta')][string]$DeltaFromManifest,
    [switch]$Direct,
    [string]$Site = (Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'LaoWuCat-Website')
)
$ErrorActionPreference = 'Stop'
$fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (!(Test-Path -LiteralPath $fx)) { $fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$parent = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'scratch'))
$sandbox = Join-Path $parent ([Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($sandbox)
try {
    $files = @('UpdateClient.cs','Delivery.cs','AtlasBlock.cs','PublisherKey.cs','PublisherCredentials.cs','Publisher.cs','tests\HostedSmoke.cs','tests\HostedWindow.cs') | ForEach-Object { Join-Path $PSScriptRoot $_ }
    $exe = Join-Path $sandbox 'HostedSmoke.exe'
    & (Join-Path $fx 'csc.exe') /nologo /optimize+ /codepage:65001 /utf8output /target:exe /reference:System.Security.dll /reference:System.Net.Http.dll /reference:System.Web.Extensions.dll "/lib:$fx\WPF" '/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll' "/out:$exe" @files
    if ($LASTEXITCODE) { throw 'Hosted test compilation failed' }
    $inputFile = if ($AssetOnly) { 'asset' } elseif ($DeltaFromManifest) { 'delta' } else { (Get-Item -LiteralPath $InstallerPath).FullName }
    $paramsForTest=@((Get-Item -LiteralPath $Site).FullName,$sandbox,$inputFile)
    if ($LocalPair) {
        if ($WindowPreview -or !$PriorManifest) { throw 'Use -LocalPair with -PriorManifest, without -WindowPreview.' }
        $paramsForTest+='--local-pair'
    } elseif ($WindowPreview) { $paramsForTest+=Join-Path (Split-Path -Parent $PSScriptRoot) 'work' }
    if ($PriorManifest) {
        if (!$WindowPreview -and !$LocalPair) { throw 'Use -WindowPreview or -LocalPair with -PriorManifest.' }
        $paramsForTest+=(Get-Item -LiteralPath $PriorManifest).FullName
    }
    if ($DeltaFromManifest) { $paramsForTest+=(Get-Item -LiteralPath $DeltaFromManifest).FullName }
    if ($Direct) { $paramsForTest+='--direct' }
    & $exe @paramsForTest
    if ($LASTEXITCODE) { throw 'Hosted validation failed' }
} finally {
    $resolved = (Resolve-Path -LiteralPath $sandbox).Path
    if ([IO.Path]::GetDirectoryName($resolved) -eq $parent -and [IO.Path]::GetFileName($resolved) -match '^[0-9a-f]{32}$') {
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}
