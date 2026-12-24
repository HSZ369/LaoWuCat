#if INAPP
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;

// Compatibility for the shared installer types. The update helper contains no
// installer resources. InPlace compares the explicit installed and feed versions,
// never the helper's own assembly version or Installation.Comparison.
internal static class Package
{
    internal const string Version = "0.0.0", AppHash = "", RemoveHash = "";
}

internal static class InPlace
{
    static Version Number(string text)
    {
        Version value;
        if (text == null || !Regex.IsMatch(text, @"^[0-9]{1,5}\.[0-9]{1,5}\.[0-9]{1,5}(\.[0-9]{1,5})?\z") ||
            !Version.TryParse(text, out value) || value.Major > 65534 || value.Minor > 65534 ||
            value.Build > 65534 || value.Revision > 65534)
            throw new IOException("更新版本号无效。");
        return new Version(value.Major, value.Minor, value.Build, Math.Max(0, value.Revision));
    }

    static void Identity(AssemblyName identity, string name, Version version)
    {
        if (identity == null || identity.Name != name || identity.Version != version)
            throw new IOException("程序标识或版本与更新信息不一致。");
    }

    static void InspectFile(string path, string name, string title, Version version, string hash)
    {
        if (!Installation.OwnFile(path, hash))
            throw new IOException(name + " 缺失、已更改或校验失败。请使用完整安装包修复。");
        Identity(AssemblyName.GetAssemblyName(path), Path.GetFileNameWithoutExtension(name), version);
        var info = FileVersionInfo.GetVersionInfo(path);
        if (info.ProductName != Installation.Product || info.FileDescription != title ||
            info.OriginalFilename != name || Number(info.FileVersion) != version || Number(info.ProductVersion) != version)
            throw new IOException(name + " 的发布信息与更新版本不一致。");
    }

    static void InspectPair(string app, string remove, Version version, string appHash, string removeHash)
    {
        InspectFile(app, Installation.AppName, Installation.Product, version, appHash);
        InspectFile(remove, Installation.RemoveName, Installation.Product + "卸载程序", version, removeHash);
    }

    internal static Installation Validate(InstallHost host, string currentExe, string currentVersion, string targetVersion)
    {
        if (host == null) throw new ArgumentNullException("host");
        var old = Installation.Read(host);
        if (old == null || String.IsNullOrEmpty(currentExe) || !Installation.Same(old.App, currentExe) ||
            !Installation.Same(Path.GetFullPath(currentExe), old.App))
            throw new IOException("当前程序不在已登记的安装位置，请先用完整安装包安装。");
        var current = Number(currentVersion);
        if (Number(old.VersionText) != current) throw new IOException("客户端与安装记录的版本不一致。");
        if (Number(targetVersion) <= current) throw new IOException("仅可更新到更高版本。");
        InspectPair(old.App, old.Remove, current, old.AppHash, old.RemoveHash);
        return old;
    }

    static void SameRecord(Dictionary<string, object> expected, Dictionary<string, object> observed)
    {
        if (observed == null || observed.Count != expected.Count)
            throw new IOException("安装登记已改变，请重新检查更新。");
        foreach (var item in expected)
        {
            object value;
            if (!observed.TryGetValue(item.Key, out value) ||
                !String.Equals(Convert.ToString(item.Value, CultureInfo.InvariantCulture),
                    Convert.ToString(value, CultureInfo.InvariantCulture), StringComparison.Ordinal))
                throw new IOException("安装登记已改变，请重新检查更新。");
        }
    }

    // Only inspect metadata and embedded manifest resources. Never construct
    // attributes, load the setup for execution, run its entry point, or resolve
    // an external resource. The caller has already authenticated the whole file.
    static string Constant(Assembly image, string name)
    {
        var type = image.GetType("Package", false, false);
        var field = type == null ? null : type.GetField(name,
            BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        string text = field == null || !field.IsLiteral ? null : field.GetRawConstantValue() as string;
        if (text == null) throw new IOException("安装包缺少版本或校验信息。");
        return text;
    }

    static string AttributeText(Assembly image, Type attribute)
    {
        foreach (var data in CustomAttributeData.GetCustomAttributes(image))
            if (data.Constructor.DeclaringType.FullName == attribute.FullName && data.ConstructorArguments.Count == 1)
                return data.ConstructorArguments[0].Value as string;
        return null;
    }

    static Assembly InspectPackage(byte[] data, bool remover, Version version)
    {
        var image = Assembly.ReflectionOnlyLoad(data);
        Identity(image.GetName(), remover ? "LaoWuCatUninstall" : "LaoWuCatSetup", version);
        if (!image.ReflectionOnly || image.EntryPoint == null || image.EntryPoint.DeclaringType.FullName != "Setup" ||
            image.EntryPoint.Name != "Main" || AttributeText(image, typeof(AssemblyProductAttribute)) != Installation.Product ||
            AttributeText(image, typeof(AssemblyTitleAttribute)) != Installation.Product + (remover ? "卸载程序" : "安装程序") ||
            Number(AttributeText(image, typeof(AssemblyFileVersionAttribute))) != version || Number(Constant(image, "Version")) != version)
            throw new IOException("这不是对应版本的老吴的猫正式安装包。");
        return image;
    }

    static Stream Embedded(Assembly image, string name)
    {
        var info = image.GetManifestResourceInfo(name);
        if (info == null || info.ResourceLocation != (ResourceLocation.Embedded | ResourceLocation.ContainedInManifestFile) ||
            info.FileName != null || info.ReferencedAssembly != null)
            throw new IOException("安装包缺少内嵌程序文件。");
        Stream input = image.GetManifestResourceStream(name);
        if (input == null || input.Length <= 0) throw new IOException("内嵌程序文件不可用。");
        return input;
    }

    static string Stage(FileBatch batch, string folder, Stream source)
    {
        string path = FileBatch.Scratch(folder, ".tmp");
        using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            batch.Track(path);
            source.CopyTo(file, 131072);
            if (file.Length != source.Length) throw new IOException("更新文件不完整。");
            file.Flush(true);
        }
        return path;
    }

    internal static void Apply(InstallHost host, Installation old, string targetVersion,
        byte[] verifiedSetup, Action<string> launch)
    {
        if (host == null) throw new ArgumentNullException("host");
        if (old == null) throw new ArgumentNullException("old");
        if (launch == null) throw new ArgumentNullException("launch");
        if (verifiedSetup == null || verifiedSetup.Length == 0) throw new IOException("更新包为空。");
        var target = Number(targetVersion);
        if (target <= Number(old.VersionText)) throw new IOException("仅可更新到更高版本。");
        SameRecord(old.Snapshot, host.Read());
        Installation.ValidatePath(old.Folder);
        var setup = InspectPackage(verifiedSetup, false, target);
        string expectedApp = Constant(setup, "AppHash"), expectedRemove = Constant(setup, "RemoveHash");
        if (!Regex.IsMatch(expectedApp, @"^[0-9A-F]{64}\z") || !Regex.IsMatch(expectedRemove, @"^[0-9A-F]{64}\z"))
            throw new IOException("安装包校验信息格式无效。");
        using (var appStream = Embedded(setup, "App.exe"))
        using (var removerStream = Embedded(setup, "Remove.exe"))
        using (var batch = new FileBatch())
        {
            long bytes = checked(appStream.Length + removerStream.Length);
            if (bytes > verifiedSetup.LongLength || removerStream.Length > 16 * 1024 * 1024)
                throw new IOException("安装包的内嵌文件大小异常。");
            if (new DriveInfo(Path.GetPathRoot(old.Folder)).AvailableFreeSpace < bytes + 1024 * 1024)
                throw new IOException("安装位置所在磁盘的可用空间不足。");
            string app = Stage(batch, old.Folder, appStream);
            string remove = Stage(batch, old.Folder, removerStream);
            InspectPair(app, remove, target, expectedApp, expectedRemove);
            var uninstaller = InspectPackage(File.ReadAllBytes(remove), true, target);
            if (Constant(uninstaller, "AppHash") != expectedApp || Constant(uninstaller, "RemoveHash") != "")
                throw new IOException("卸载组件与即将安装的客户端不匹配。");

            // Check again after staging and after the old client has exited.
            // In particular, never rename a replacement file supplied after Validate.
            var current = Validate(host, old.App, old.VersionText, targetVersion);
            SameRecord(old.Snapshot, current.Snapshot);
            var next = new Dictionary<string, object>(old.Snapshot);
            next["DisplayVersion"] = targetVersion;
            next["AppHash"] = expectedApp;
            next["RemoverHash"] = expectedRemove;
            next["InstallDate"] = DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
            next["EstimatedSize"] = checked((int)((bytes + 1023) / 1024));

            batch.Remove(old.App);
            batch.Remove(old.Remove);
            batch.Place(app, old.App);
            batch.Place(remove, old.Remove);
            InspectPair(old.App, old.Remove, target, expectedApp, expectedRemove);
            SameRecord(old.Snapshot, host.Read());
            try
            {
                host.Write(next);
                SameRecord(next, host.Read());
                launch(old.App);
                batch.Commit();
            }
            catch
            {
                // FileBatch restores both original executables on scope exit.
                host.Write(old.Snapshot);
                SameRecord(old.Snapshot, host.Read());
                throw;
            }
        }
    }
}
#endif
