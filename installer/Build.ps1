[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)] [string] $AppPath,
    [Parameter(Mandatory = $true)] [string] $OutputPath,
    [ValidatePattern('^\d+\.\d+\.\d+(\.\d+)?$')] [string] $Version = '8.6.0',
    [switch] $TestBuild
)
$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$source = (Get-Item -LiteralPath $AppPath -ErrorAction Stop).FullName
$target = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputPath)
if ($source -eq $target) { throw 'The setup output must not overwrite the input executable.' }
if ([IO.Path]::GetExtension($target) -ine '.exe') { throw 'OutputPath must be an .exe file.' }
$productVersion = [version]$Version
if ([Math]::Max([Math]::Max($productVersion.Major, $productVersion.Minor), [Math]::Max($productVersion.Build, $productVersion.Revision)) -gt 65534) { throw 'Invalid file version.' }
$framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
if (-not (Test-Path -LiteralPath "$framework\csc.exe")) { $framework = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319' }
$compiler = Join-Path $framework 'csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) { throw '.NET Framework C# compiler was not found.' }
$buildRoot = Join-Path $PSScriptRoot '.build'
$work = Join-Path $buildRoot ([guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($work) | Out-Null
[IO.Directory]::CreateDirectory((Split-Path -Parent $target)) | Out-Null
$utf8 = [Text.UTF8Encoding]::new($true)
function Get-ExecutableHash([string] $Path) {
    $file = [IO.File]::OpenRead($Path)
    $hasher = [Security.Cryptography.SHA256]::Create()
    try { return [BitConverter]::ToString($hasher.ComputeHash($file)).Replace('-','') }
    finally { $file.Dispose(); $hasher.Dispose() }
}
function Invoke-SetupCompilation([bool] $Remove) {
    $assembly = if ($Remove) { 'LaoWuCatUninstall.exe' } else { 'LaoWuCatSetup.exe' }
    $programTitle = if ($Remove) { '\u8001\u5434\u7684\u732b\u5378\u8f7d\u7a0b\u5e8f' } else { '\u8001\u5434\u7684\u732b\u5b89\u88c5\u7a0b\u5e8f' }
    $applicationHash = Get-ExecutableHash (Join-Path $work 'App.exe')
    $uninstallerHash = if ($Remove) { '' } else { Get-ExecutableHash (Join-Path $work 'LaoWuCatUninstall.exe') }
    # Embed the original image only in the uninstaller. Locate its exact
    # byte range there, never assume a fixed compiler resource offset.
    $heroOffset = 0
    $heroLength = 0
    if (!$Remove) {
        $raw = [Text.Encoding]::GetEncoding(28591)
        $inner = $raw.GetString([IO.File]::ReadAllBytes((Join-Path $work 'LaoWuCatUninstall.exe')))
        $hero = $raw.GetString([IO.File]::ReadAllBytes((Join-Path $work 'Hero.png')))
        $heroOffset = $inner.IndexOf($hero, [StringComparison]::Ordinal)
        $heroLength = $hero.Length
        if ($heroLength -eq 0 -or $heroOffset -lt 0 -or $heroOffset -ne $inner.LastIndexOf($hero, [StringComparison]::Ordinal)) {
            throw 'Setup artwork is missing or ambiguous in the embedded uninstaller.'
        }
    }
    [IO.File]::WriteAllText((Join-Path $work 'Package.cs'), @"
using System.Reflection;
[assembly: AssemblyTitle("$programTitle")]
[assembly: AssemblyProduct("\u8001\u5434\u7684\u732b")]
[assembly: AssemblyCompany("\u8001\u5434")]
[assembly: AssemblyVersion("$Version")]
[assembly: AssemblyFileVersion("$Version")]
internal static class Package {
    public const string Version = "$Version";
    public const string AppHash = "$applicationHash";
    public const string RemoveHash = "$uninstallerHash";
#if !REMOVE
    public const int HeroOffset = $heroOffset;
    public const int HeroLength = $heroLength;
#endif
}
"@, $utf8)
    $arguments = @('/nologo','/platform:anycpu','/optimize+','/warnaserror+','/codepage:65001','/utf8output',
        "/out:$assembly", '/win32manifest:Setup.manifest', '/resource:Window.xaml,Window.xaml',
        '/r:System.Core.dll','/r:System.Windows.Forms.dll','/r:System.Drawing.dll',
        '/r:System.Xaml.dll','/r:Microsoft.CSharp.dll',"/r:$framework\WPF\WindowsBase.dll",
        "/r:$framework\WPF\PresentationCore.dll","/r:$framework\WPF\PresentationFramework.dll")
    if (Test-Path -LiteralPath (Join-Path $work 'App.ico')) { $arguments += '/win32icon:App.ico' }
    if ($Remove) { $arguments += @('/define:REMOVE','/resource:Hero.png,Hero.png') }
    else { $arguments += @('/resource:App.exe,App.exe', '/resource:LaoWuCatUninstall.exe,Remove.exe') }
    if ($TestBuild) { $arguments += @('/define:HARNESS', '/target:exe', '/main:PackageChecks') }
    else { $arguments += '/target:winexe' }
    $arguments += @('Package.cs','Engine.cs','Ui.cs','Shell.cs')
    if ($TestBuild) { $arguments += 'Checks.cs' }
    & $compiler @arguments
    if ($LASTEXITCODE -ne 0) { throw ("Failed to compile $assembly (exit code {0})." -f $LASTEXITCODE) }
}
try {
    Copy-Item -LiteralPath $source -Destination (Join-Path $work 'App.exe')
    foreach ($name in @('Window.xaml','Setup.manifest','Engine.cs','Ui.cs','Shell.cs')) {
        Copy-Item -LiteralPath (Join-Path $PSScriptRoot $name) -Destination $work
    }
    if ($TestBuild) { Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'Checks.cs') -Destination $work }
    $icon = Join-Path $project 'assets\app.ico'
    if (Test-Path -LiteralPath $icon) { Copy-Item -LiteralPath $icon -Destination (Join-Path $work 'App.ico') }
    # The hero is 280 DIPs in Window.xaml. Package its display-size rendition
    # once for both windows. Keep all full-resolution game textures intact.
    Add-Type -AssemblyName PresentationCore,WindowsBase
    $sheet = [IO.File]::OpenRead((Join-Path $project 'assets\original\gifts.png'))
    try {
        $frame = [Windows.Media.Imaging.BitmapFrame]::Create($sheet, [Windows.Media.Imaging.BitmapCreateOptions]::IgnoreColorProfile, [Windows.Media.Imaging.BitmapCacheOption]::OnLoad)
    } finally { $sheet.Dispose() }
    $edge = [int]($frame.PixelWidth / 3)
    $crop = [Windows.Media.Imaging.CroppedBitmap]::new($frame, [Windows.Int32Rect]::new($edge, 2*$edge, $edge, $edge))
    $scale = [Math]::Min(1.0, 280.0 / $edge)
    $display = [Windows.Media.Imaging.TransformedBitmap]::new($crop, [Windows.Media.ScaleTransform]::new($scale,$scale))
    $encoder = [Windows.Media.Imaging.PngBitmapEncoder]::new()
    $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($display))
    $png = [IO.File]::Create((Join-Path $work 'Hero.png'))
    try { $encoder.Save($png) } finally { $png.Dispose() }
    Push-Location -LiteralPath $work
    try {
        Invoke-SetupCompilation $true
        Invoke-SetupCompilation $false
    } finally { Pop-Location }
    if ([IO.File]::Exists($target) -and ([IO.File]::GetAttributes($target) -band [IO.FileAttributes]::ReparsePoint)) { throw 'Refusing to overwrite a linked setup target.' }
    Copy-Item -LiteralPath (Join-Path $work 'LaoWuCatSetup.exe') -Destination $target -Force
    if ($TestBuild) { Write-Host 'Sandbox build only. Do not distribute this test executable.' }
    Write-Host ("Built {0} v{1} ({2:N0} bytes)" -f $target,$Version,(Get-Item -LiteralPath $target).Length)
}
finally {
    $allowed = [IO.Path]::GetFullPath($buildRoot).TrimEnd('\') + '\'
    $actual = [IO.Path]::GetFullPath($work)
    if ($actual.StartsWith($allowed, [StringComparison]::OrdinalIgnoreCase) -and [IO.Directory]::Exists($actual)) {
        Remove-Item -LiteralPath $actual -Recurse -Force
    }
}
