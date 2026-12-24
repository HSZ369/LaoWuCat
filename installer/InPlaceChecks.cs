#if INAPP && HARNESS
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

internal sealed class UpdateSandbox : InstallHost
{
    internal Dictionary<string, object> Values;
    internal bool FailAfterWrite;
    internal int Writes;
    internal UpdateSandbox(string root) : base(Path.Combine(root, "Desktop"), Path.Combine(root, "Menu"),
        Path.Combine(root, "自选位置 含空格", "猫咪"), @"Local\LaoWuCat.Test." + Path.GetFileName(root)) {}
    internal override Dictionary<string, object> Read()
    {
        return Values == null ? null : new Dictionary<string, object>(Values);
    }
    internal override void Write(Dictionary<string, object> values)
    {
        Writes++;
        Values = new Dictionary<string, object>(values);
        if (FailAfterWrite) { FailAfterWrite = false; throw new IOException("模拟登记写入错误"); }
    }
    internal override string ReadStartup() { throw new InvalidOperationException("Update queried startup settings."); }
    internal override void ChangeStartup(string expected, string replacement) { throw new InvalidOperationException("Update changed startup settings."); }
}

internal static class InPlaceChecks
{
    static int passed, launches;
    static UpdateSandbox host;
    static Installation before;
    static byte[] package;
    static string oldVersion, newVersion, expectedApp, expectedRemoval, save, desk, menu, scenario;
    static string profileMode, dataDir, runFile, hashesFile;
    static bool ProfileChecks { get { return profileMode != "classic"; } }
    static bool AutoStart { get { return profileMode == "enabled"; } }
    static int payloadSize;

    static void Verify(bool ok, string message)
    {
        if (!ok) throw new InvalidOperationException("FAIL " + message);
        Console.WriteLine("PASS " + message);
        passed++;
    }

    static void Refused(Action check, string message)
    {
        try { check(); }
        catch (IOException error) { Console.WriteLine("   " + error.Message); Verify(true, message); return; }
        catch (BadImageFormatException) { Verify(true, message); return; }
        throw new InvalidOperationException("FAIL accepted " + message);
    }

    static string Constant(Assembly setup, string field)
    {
        return (string)setup.GetType("Package").GetField(field).GetRawConstantValue();
    }

    static void Extract(Assembly setup, string key, string path)
    {
        using (var input = setup.GetManifestResourceStream(key))
        using (var output = new FileStream(path, FileMode.CreateNew)) input.CopyTo(output);
    }

    static void Init(string root, string[] args)
    {
        profileMode = args.Length == 7 ? args[6] : "classic";
        if (ProfileChecks)
        {
            if (profileMode != "enabled" && profileMode != "disabled") throw new ArgumentException("Unknown profile fixture.");
            root = Path.Combine(root, profileMode);
            Directory.CreateDirectory(root);
            dataDir = Path.Combine(root, "LocalAppData", "LaoWuCat");
            runFile = Path.Combine(root, "simulated-HKCU-Run-LaoWuCat.txt");
            hashesFile = Path.Combine(root, "save-checksums.txt");
        }
        host = new UpdateSandbox(root);
        oldVersion = args[3];
        newVersion = args[4];
        package = File.ReadAllBytes(args[1]);
        var old = Assembly.ReflectionOnlyLoad(File.ReadAllBytes(args[0]));
        expectedApp = Installation.Hash(args[2]);
        payloadSize = checked((int)new FileInfo(args[2]).Length);
        scenario = args[5];
        Console.WriteLine("Case: " + profileMode + " / " + scenario + " (" + oldVersion + " -> " + newVersion + ")");
        string expected = Path.Combine(root, "expected-remover-hash.txt");
        if (scenario == "init")
        {
            var setup = Assembly.ReflectionOnlyLoad(package);
            expectedRemoval = Constant(setup, "RemoveHash");
            Verify(old.ReflectionOnly && setup.ReflectionOnly && Constant(old, "Version") == oldVersion &&
                Constant(setup, "Version") == newVersion && Constant(setup, "AppHash") == expectedApp, "package versions and current build agree");
            File.WriteAllText(expected, expectedRemoval);
        }
        else expectedRemoval = File.ReadAllText(expected);
        string folder = host.DefaultFolder;
        string app = Path.Combine(folder, Installation.AppName);
        string remove = Path.Combine(folder, Installation.RemoveName);
        Directory.CreateDirectory(folder);
        Directory.CreateDirectory(host.Desktop);
        Directory.CreateDirectory(host.Programs);
        if (scenario == "init")
        {
            Extract(old, "App.exe", app);
            Extract(old, "Remove.exe", remove);
        }
        Verify(Installation.Hash(app) == Constant(old, "AppHash") && Installation.Hash(remove) == Constant(old, "RemoveHash"),
            "authentic previous package files copied into isolated directory");
        host.Values = new Dictionary<string, object> {
            {"OwnerId", Installation.Owner}, {"DisplayName", Installation.Product}, {"InstallLocation", folder},
            {"DisplayVersion", oldVersion}, {"UninstallString", "\"" + remove + "\""}, {"DisplayIcon", "\"" + app + "\",0"},
            {"Publisher", "老吴"}, {"InstallDate", "20261222"}, {"EstimatedSize", 43210}, {"CreatedFolder", 1},
            {"AppHash", Constant(old, "AppHash")}, {"RemoverHash", Constant(old, "RemoveHash")},
            {"DesktopLink", "老吴的猫.lnk"}, {"MenuLink", "老吴的猫 (2).lnk"}, {"NoModify", 1}, {"NoRepair", 1}
        };
        desk = Path.Combine(host.Desktop, "老吴的猫.lnk");
        menu = Path.Combine(host.Programs, "老吴的猫 (2).lnk");
        save = Path.Combine(folder, "存档.txt");
        if (scenario == "init")
        {
            File.WriteAllText(desk, "existing desktop link");
            File.WriteAllText(menu, "existing menu link");
            File.WriteAllText(save, "keys=99999;outfit=19");
        }
        before = InPlace.Validate(host, app, oldVersion, newVersion);
        Verify(before.Folder == folder && before.VersionText == oldVersion, "registered location and old version accepted");
        if (ProfileChecks && scenario != "init") VerifySavedFiles();
    }

    // Profile checks call only the trusted client models in the two copies
    // extracted into the test directory. Startup status is a file-backed mock.
    // UpdateSandbox throws on any read or mutation of actual startup settings.
    static object Member(object target, string key)
    {
        var type = target.GetType();
        var field = type.GetField(key);
        if (field != null) return field.GetValue(target);
        var property = type.GetProperty(key);
        if (property == null) throw new MissingMemberException(type.FullName, key);
        return property.GetValue(target, null);
    }

    static void Set(object target, string key, object value)
    {
        var type = target.GetType();
        var field = type.GetField(key);
        if (field != null) field.SetValue(target, value);
        else type.GetProperty(key).SetValue(target, value, null);
    }

    static object Profile(Assembly build, string dir)
    {
        return Activator.CreateInstance(build.GetType("LaoWuCat.Profile", true), new object[] { dir });
    }

    static object Read(object profile)
    {
        return profile.GetType().GetMethod("Load").Invoke(profile, null);
    }

    static void Write(object profile, object state)
    {
        Verify((bool)profile.GetType().GetMethod("Save").Invoke(profile, new [] {state}),
            "client model wrote an isolated save");
    }

    static readonly string[] equipment = { "Skin", "Hat", "Neck", "Effect", "Prop" };
    static readonly string[][] outfits = {
        new [] { "rag", "h23", "n17", "e21", "p35" },
        new [] { "red", "h1", "n1", "e8", "p18" },
        new [] { "calico", "h23", "n17", "e21", "p0" }
    };
    static readonly Dictionary<string, int> collection = new Dictionary<string, int> {
        { "orange", 1 }, { "blue", 2 }, { "rag", 2 }, { "red", 1 }, { "calico", 1 },
        { "h23", 1 }, { "h1", 1 }, { "n17", 2 }, { "n1", 1 }, { "e21", 1 }, { "e8", 1 },
        { "p35", 1 }, { "p18", 2 }, { "p0", 1 }
    };

    static void SetOutfit(object look, int n)
    {
        for (int i = 0; i < equipment.Length; i++) Set(look, equipment[i], outfits[n][i]);
    }

    static bool Matches(object look, int n)
    {
        for (int i = 0; i < equipment.Length; i++)
            if (!Object.Equals(Member(look, equipment[i]), outfits[n][i])) return false;
        return true;
    }

    static void IncludeLatestItems()
    {
        if (new Version(oldVersion) < new Version("8.0.3")) return;
        collection["lihua"] = 3;
        collection["galaxy"] = 2;
        collection["h45"] = 1; collection["n39"] = 1;
        collection["e33"] = 1; collection["p59"] = 1;
        outfits[2] = new [] { "galaxy", "h45", "n39", "e33", "p59" };
    }

    static void ValidateState(object state, string step, bool dismissedRound = false, int roundCount = 1)
    {
        long expectedTickets = AutoStart ? 16L : 5L;
        if (state.GetType().GetProperty("PriorTicketGap") != null)
        {
            // Two builds shared 8.3.0. Determine the original rate from the
            // authentic pre-upgrade fixture, independently of its version.
            bool fromThousandRate = !File.ReadAllText(Path.Combine(dataDir, "home-v8.json")).Contains("\"PriorTicketGap\"");
            expectedTickets = fromThousandRate ? (AutoStart ? 22L : 9L) : (AutoStart ? 220L : 117L);
            Verify((long)Member(state, "PriorTicketGap") == (fromThousandRate ? (AutoStart ? 198L : 108L) : 0L),
                step + " settled past milestones exactly once");
        }
        Verify((long)Member(state, "Tickets") == expectedTickets &&
            (long)Member(state, "LegacyTicketCredit") == (AutoStart ? 18L : 0L) &&
            (long)Member(state, "Total") == (AutoStart ? 24678L : 12456L) &&
            (int)Member(state, "Draws") == (AutoStart ? 29 : 10) && (int)Member(state, "Pity") == 7,
            step + " tickets=" + expectedTickets + ", key total, legacy credits, draws and pity retained");
        var inventory = (Dictionary<string, int>)Member(state, "Inventory");
        bool haveAll = true;
        foreach (var item in collection)
        {
            int actual;
            haveAll &= inventory.TryGetValue(item.Key, out actual) && actual == item.Value;
        }
        Verify(haveAll, step + " all "+collection.Count+" original inventory entries and duplicate quantities retained");
        var source = new Version(oldVersion);
        var loaded = state.GetType().Assembly.GetName().Version;
        bool round = loaded >= new Version(8,3,1);
        bool liHua = source < new Version(8,0,3) && loaded >= new Version(8,0,3);
        var badges = (List<string>)Member(state,"NewItems");
        Verify(inventory.Count == collection.Count + (liHua ? 1 : 0) + (round ? 1 : 0) &&
            (!liHua || (inventory["lihua"] == 1 && badges.Contains("lihua"))) && badges.Contains("h23"),
            step + " only the expected free cats added, previous badge retained");
        Verify(round ? inventory["round"] == roundCount && badges.FindAll(id => id == "round").Count == (dismissedRound ? 0 : 1)
            : !inventory.ContainsKey("round") && !badges.Contains("round"),
            step + " round quantity and unread state match this version");
        if (source >= new Version(8,1,0))
            Verify((int)Member(state,"DuelWins") == 8 && (int)Member(state,"DuelLosses") == 5,
                step + " LAN win/loss history retained");
        Verify(Matches(state, 0), step + " equipped rag/h23/n17/e21/p35 retained");
        var looks = (IList)Member(state, "Looks");
        Verify(looks.Count == 2 && Matches(looks[0], 1) && Matches(looks[1], 2),
            step + " both saved outfits retained in order");
        var recent = (IList)Member(state, "Recent");
        Verify(recent.Count == 3 && (string)recent[0] == "p35" && (string)recent[1] == "rag" &&
            (string)recent[2] == "n17" && (int)Member(state, "Love") == 87 && (int)Member(state, "Gifts") == 11,
            step + " draw history, friendship and gifts retained");
    }

    static Assembly ModelAssembly(string version)
    {
        // Assembly.LoadFile runs no Main. Use the on-disk test copy so the
        // client's read-only Logon.Command property resolves the correct path.
        var build = Assembly.LoadFile(before.App);
        Verify(build.GetName().Version.ToString(3) == new Version(version).ToString(3) &&
            Installation.Same(build.Location, before.App), "profile model from installed client " + version);
        Type logon = build.GetType("LaoWuCat.Logon", true);
        string command = (string)logon.GetProperty("Command").GetValue(null, null);
        Verify(command == InstallHost.StartupCommand(before.App) &&
            (string)logon.GetField("Name").GetRawConstantValue() == "LaoWuCat",
            version + " still uses the original quoted program path, --startup switch and Run value name");
        return build;
    }

    static void MakeOldSave()
    {
        var old = ModelAssembly(oldVersion);
        var profile = Profile(old, dataDir);
        IncludeLatestItems();
        var state = Activator.CreateInstance(old.GetType("LaoWuCat.PetState", true));
        Set(state, "LegacyTicketCredit", AutoStart ? 18L : 0L);
        Set(state, "Total", AutoStart ? 24678L : 12456L);
        Set(state, "Draws", AutoStart ? 29 : 10);
        Set(state, "Pity", 7);
        Set(state, "Love", 87);
        Set(state, "Gifts", 11);
        Set(state, "Inventory", new Dictionary<string, int>(collection));
        Set(state, "NewItems", new List<string> { "h23" });
        if (new Version(oldVersion) >= new Version(8,1,0))
        {
            Set(state, "DuelWins", 8);
            Set(state, "DuelLosses", 5);
        }
        Set(state, "Recent", new List<string> { "p35", "rag", "n17" });
        SetOutfit(state, 0);
        for (int i = 1; i <= 2; i++)
        {
            var look = Activator.CreateInstance(old.GetType("LaoWuCat.Outfit", true));
            SetOutfit(look, i);
            ((IList)Member(state, "Looks")).Add(look);
        }
        Write(profile, state);
        var reloaded = Read(profile);
        ValidateState(reloaded, "old client");
        Write(profile, reloaded); // makes the authentic home-v8.json.bak file
        string file = Path.Combine(dataDir, "home-v8.json");
        File.WriteAllLines(hashesFile, new [] { Installation.Hash(file), Installation.Hash(file + ".bak") });
        if (AutoStart) File.WriteAllText(runFile, InstallHost.StartupCommand(before.App));
        VerifySavedFiles();
    }

    static void VerifySavedFiles()
    {
        string file = Path.Combine(dataDir, "home-v8.json");
        string[] baseline = File.ReadAllLines(hashesFile);
        Verify(Installation.Hash(file) == baseline[0] && Installation.Hash(file + ".bak") == baseline[1],
            "main JSON and recovery copy byte-for-byte unchanged");
        Verify(AutoStart ? File.ReadAllText(runFile) == "\"" + before.App + "\" --startup" : !File.Exists(runFile),
            "simulated current-user startup remained " + profileMode);
    }

    static void ReloadUpdatedSave()
    {
        var updated = ModelAssembly(newVersion);
        IncludeLatestItems();
        var state = Read(Profile(updated, dataDir));
        ValidateState(state, "new client");
        // Keep the original fixture immutable even when checking a second save.
        string parent = Path.GetDirectoryName(dataDir);
        var roundTrip = Profile(updated, Path.Combine(parent, "RoundTrip"));
        Write(roundTrip, state);
        var reopened = Read(roundTrip);
        ValidateState(reopened, "new client after saving and reopening");
        if (updated.GetName().Version >= new Version(8,3,1))
        {
            ((List<string>)Member(reopened,"NewItems")).Remove("round");
            Write(roundTrip, reopened);
            var seen = Read(roundTrip);
            ValidateState(seen, "new client after dismissing round badge", true);
            // A pre-existing stack must not be reset to one or awarded again.
            ((Dictionary<string,int>)Member(seen,"Inventory"))["round"] = 4;
            Write(roundTrip, seen);
            ValidateState(Read(roundTrip), "new client with existing round copies", true, 4);
        }
        string recovery = Path.Combine(parent, "Recovery");
        Directory.CreateDirectory(recovery);
        File.WriteAllText(Path.Combine(recovery, "home-v8.json"), "{");
        File.Copy(Path.Combine(dataDir, "home-v8.json.bak"), Path.Combine(recovery, "home-v8.json.bak"));
        ValidateState(Read(Profile(updated, recovery)), "new client recovering old backup");
        VerifySavedFiles();
    }

    static void NoSideEffects()
    {
        Verify(File.ReadAllText(desk) == "existing desktop link" && File.ReadAllText(menu) == "existing menu link" &&
            File.ReadAllText(save) == "keys=99999;outfit=19" && Directory.GetFiles(before.Folder, ".lw-*").Length == 0,
            "shortcuts, settings and unrelated files preserved, no staging debris");
        if (ProfileChecks && scenario != "init") VerifySavedFiles();
    }

    static void Restored()
    {
        Verify(Installation.Hash(before.App) == before.AppHash && Installation.Hash(before.Remove) == before.RemoveHash,
            "old program and old uninstaller restored exactly");
        bool equal = before.Snapshot.Count == host.Values.Count;
        foreach (var f in before.Snapshot) equal &= Object.Equals(f.Value, host.Values[f.Key]);
        Verify(equal, "original registration preserved exactly");
        NoSideEffects();
    }

    static void Launch(string app)
    {
        launches++;
        var active = Installation.Read(host);
        Verify(app == before.App && active.Folder == before.Folder && active.VersionText == newVersion &&
            active.AppHash == expectedApp && active.RemoveHash == expectedRemoval, "launch sees new registration at original location");
        Verify(Installation.Hash(app) == expectedApp && Installation.Hash(active.Remove) == expectedRemoval,
            "launch sees correct verified application and remover");
        if (ProfileChecks) VerifySavedFiles();
    }

    static void InitialChecks()
    {
        Refused(delegate { InPlace.Validate(new UpdateSandbox(before.Folder), before.App, oldVersion, newVersion); }, "portable app rejected");
        Refused(delegate { InPlace.Validate(host, before.Remove, oldVersion, newVersion); }, "foreign path rejected");
        Refused(delegate { InPlace.Validate(host, before.App, "0.0.1", newVersion); }, "wrong client version rejected");
        Refused(delegate { InPlace.Validate(host, before.App, oldVersion, oldVersion); }, "same version rejected");
        Refused(delegate { InPlace.Validate(host, before.App, oldVersion, "0.0.1"); }, "downgrade rejected");
        Refused(delegate { InPlace.Apply(host, before, "0.0.1", package, Launch); }, "apply also refuses downgrade");
        Refused(delegate { InPlace.Apply(host, before, newVersion, new byte[2048], Launch); }, "non-assembly payload rejected");
        host.Values["MenuLink"] = "changed";
        Refused(delegate { InPlace.Apply(host, before, newVersion, package, Launch); }, "registration change after validation rejected");
        host.Values["MenuLink"] = before.MenuLink;
        foreach (string file in new [] { before.App, before.Remove })
        {
            long length = new FileInfo(file).Length;
            using (var f = new FileStream(file, FileMode.Append, FileAccess.Write)) f.WriteByte(1);
            Refused(delegate { InPlace.Validate(host, before.App, oldVersion, newVersion); }, "modified installed image rejected");
            using (var f = new FileStream(file, FileMode.Open, FileAccess.Write)) f.SetLength(length);
        }
        Restored();
    }

    static void Damage()
    {
        // An isolated copy with one corrupted payload byte models a failed download.
        byte[] damaged = (byte[])package.Clone();
        {
            int size = payloadSize;
            int offset = -1;
            for (int i = 0; i + size + 4 <= damaged.Length; i++)
                if (damaged[i + 4] == 77 && damaged[i + 5] == 90 && BitConverter.ToInt32(damaged, i) == size)
                { offset = i + 4; break; }
            Verify(offset >= 0, "test located embedded payload without executing it");
            damaged[offset + size / 2] ^= 1;
        }
        Refused(delegate { InPlace.Apply(host, before, newVersion, damaged, Launch); }, "embedded application hash mismatch rejected");
        Restored();
    }

    static void Run()
    {
        switch (scenario)
        {
            case "init": InitialChecks(); if (ProfileChecks) MakeOldSave(); return;
            case "damage": Damage(); return;
            case "wrong":
                Refused(delegate { InPlace.Apply(host, before, "64999.0.0", package, Launch); }, "manifest and actual setup version mismatch rejected");
                Restored();
                return;
            case "lock":
                using (File.Open(before.Remove, FileMode.Open, FileAccess.Read, FileShare.Read))
                    Refused(delegate { InPlace.Apply(host, before, newVersion, package, Launch); }, "locked second file stops swap");
                Restored();
                return;
            case "registry":
                host.FailAfterWrite = true;
                Refused(delegate { InPlace.Apply(host, before, newVersion, package, Launch); }, "failed registration commit rolls back");
                Verify(!host.FailAfterWrite && launches == 0, "failed commit never launches the client");
                Restored();
                return;
            case "launch":
                Refused(delegate { InPlace.Apply(host, before, newVersion, package, delegate(string app) {
                    Launch(app); throw new IOException("模拟新客户端启动失败");
                }); }, "failed launch rolls back files and registration");
                Verify(launches == 1, "failed launch happened once");
                Restored();
                return;
            case "success": break;
            default: throw new ArgumentException("Unknown scenario");
        }
        InPlace.Apply(host, before, newVersion, package, Launch);
        Verify(launches == 1 && host.Writes == 1, "one launch after commit, no installer invocation");
        var next = Installation.Read(host);
        Verify(next.DesktopLink == before.DesktopLink && next.MenuLink == before.MenuLink &&
            next.Snapshot["UninstallString"].Equals(before.Snapshot["UninstallString"]) &&
            next.Snapshot["DisplayIcon"].Equals(before.Snapshot["DisplayIcon"]), "existing shortcut and removal paths unchanged");
        NoSideEffects();
        if (ProfileChecks) ReloadUpdatedSave();
        Console.WriteLine("App SHA256 " + next.AppHash);
        Console.WriteLine("Remove SHA256 " + next.RemoveHash);
    }

    [STAThread]
    public static int Main(string[] args)
    {
        try
        {
            string root = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            Guid id;
            if ((args.Length != 6 && args.Length != 7) || !Guid.TryParseExact(Path.GetFileName(root), "N", out id) ||
                Path.GetFileName(Path.GetDirectoryName(root)) != ".tests" || !File.Exists(Path.Combine(root, "TEST-ONLY")))
                throw new IOException("Use installer/TestInPlace.ps1 to run isolated checks.");
            Init(root, args);
            Run();
            Console.WriteLine("Case " + scenario + " passed " + passed + " assertions.");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}
#endif
