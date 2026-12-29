#requires -Version 5.1
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$repo = (Get-Item -LiteralPath (Join-Path $PSScriptRoot '..')).FullName
$folder = Join-Path $repo 'work\v851\gifttests'
[void][IO.Directory]::CreateDirectory($folder)
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$exe = Join-Path $folder 'Gift851.exe'
$log = Join-Path $folder 'Gift851.log'
$compiler = Join-Path $framework 'csc.exe'
$opts = @(
    '/nologo', '/langversion:5', '/target:exe', '/main:LaoWuCat.Gift851',
    '/define:GIFT851_STANDALONE', '/optimize+', '/utf8output', '/codepage:65001',
    '/platform:anycpu', "/out:$exe", "/lib:$framework\WPF",
    '/r:PresentationCore.dll,PresentationFramework.dll,WindowsBase.dll,System.Xaml.dll,System.Core.dll,System.Drawing.dll,System.Windows.Forms.dll,System.Net.Http.dll,System.Web.Extensions.dll,System.Security.dll,System.Xml.dll'
)
# Compile the production model and its actual dependencies. The sole entry point
# is the test harness, with no Host initialization or access to active profiles.
$sources = @('app\*.cs','pet\*.cs','updates\UpdateClient.cs','updates\Delivery.cs',
    'updates\AtlasBlock.cs','updates\PublisherKey.cs','updates\InAppUpdate.cs','tests\Gift851.cs')
Push-Location -LiteralPath $repo
try {
    $modelHash = (Get-FileHash -LiteralPath 'app\Model.cs').Hash
    $testHash = (Get-FileHash -LiteralPath 'tests\Gift851.cs').Hash
    @("Windows PowerShell $($PSVersionTable.PSVersion)", "Model.cs $modelHash", "Gift851.cs $testHash") |
        Set-Content -LiteralPath $log -Encoding UTF8
    & $compiler @opts @sources | ForEach-Object {
        Add-Content -LiteralPath $log -Value $_ -Encoding UTF8
        Write-Output $_
    }
    if ($LASTEXITCODE -ne 0) { throw 'Gift851 compile failed' }
    & $exe | ForEach-Object {
        Add-Content -LiteralPath $log -Value $_ -Encoding UTF8
        Write-Output $_
    }
    if ($LASTEXITCODE -ne 0) { throw 'Gift851 tests failed' }
    if ($modelHash -ne (Get-FileHash -LiteralPath 'app\Model.cs').Hash) {
        throw 'Model.cs changed during the run. Run Gift851.ps1 again.'
    }
}
finally { Pop-Location }
