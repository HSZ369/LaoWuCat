[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (!(Test-Path -LiteralPath $framework)) { $framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$compiler = Join-Path $framework 'csc.exe'
$workspace = Join-Path $PSScriptRoot 'scratch'
$root = Join-Path $workspace ([guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force -Path $root | Out-Null
try {
    foreach ($patch in 0,1,2) {
        $folder = Join-Path $root $patch.ToString()
        New-Item -ItemType Directory -Force -Path $folder | Out-Null
        $code = Join-Path $folder 'Stub.cs'
        $out = Join-Path $folder 'LaoWuCatSetup.exe'
        [IO.File]::WriteAllText($code, @"
using System.Reflection;
[assembly: AssemblyProduct("\u8001\u5434\u7684\u732b")]
[assembly: AssemblyTitle("\u8001\u5434\u7684\u732b\u5b89\u88c5\u7a0b\u5e8f")]
[assembly: AssemblyVersion("8.0.$patch")]
[assembly: AssemblyFileVersion("8.0.$patch")]
class Stub { static void Main() {} }
"@)
        $payload = Join-Path $folder 'fixture.bin'
        [IO.File]::WriteAllBytes($payload, (New-Object byte[] (768 * 1024)))
        & $compiler /nologo /target:winexe "/resource:$payload,fixture.bin" "/out:$out" $code
        if ($LASTEXITCODE -ne 0) { throw 'Fixture compilation failed.' }
    }
    $sources = @('UpdateClient.cs','Delivery.cs','AtlasBlock.cs','PublisherCredentials.cs','Publisher.cs','Rehearsal.cs','tests\UpdateTests.cs','tests\DeliveryTests.cs') | ForEach-Object { Join-Path $PSScriptRoot $_ }
    $exe = Join-Path $root 'Tests.exe'
    $options = @('/nologo','/target:exe','/codepage:65001','/utf8output','/warnaserror+','/debug+',
        '/reference:System.Net.Http.dll','/reference:System.Web.Extensions.dll','/reference:System.Security.dll',"/out:$exe")
    & $compiler @options @sources
    if ($LASTEXITCODE -ne 0) { throw 'Test compilation failed.' }
    & $exe $root
    if ($LASTEXITCODE -ne 0) { throw 'Update workflow test failed.' }
    $subscription = (Get-ChildItem -LiteralPath $root -Recurse -Filter 'LaoWuCat.lwsource' | Select-Object -First 1).FullName
    if (!$subscription) { throw 'Subscription not found.' }
    # A recently exited Windows process can still have its file mapped.
    # Keep the two executables distinct so a pending close cannot block csc.
    $exe = Join-Path $root 'ChannelTests.exe'
    $options[-1] = "/out:$exe"
    & $compiler @options "/resource:$subscription,LaoWuCat.Default.lwsource" @sources
    if ($LASTEXITCODE -ne 0) { throw 'Embedded channel test compilation failed.' }
    & $exe $root 'embedded'
    if ($LASTEXITCODE -ne 0) { throw 'Embedded channel test failed.' }
}
finally {
    $expected = (Resolve-Path -LiteralPath $workspace).Path.TrimEnd('\')
    for ($attempt = 0; $attempt -lt 8 -and [IO.Directory]::Exists($root); $attempt++) {
        $actual = (Resolve-Path -LiteralPath $root).Path
        if ([IO.Path]::GetDirectoryName($actual) -ne $expected -or
            [IO.Path]::GetFileName($actual) -notmatch '^[0-9a-f]{32}$' -or
            ((Get-Item -LiteralPath $actual).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
            throw 'Unexpected test directory.'
        }
        try {
            Remove-Item -LiteralPath $actual -Recurse -Force -ErrorAction Stop
            break
        } catch {
            if ($attempt -eq 7 -or $_.Exception -isnot [IO.IOException] -and
                $_.Exception -isnot [UnauthorizedAccessException]) { throw }
            Start-Sleep -Milliseconds (80 * ($attempt + 1))
        }
    }
}
