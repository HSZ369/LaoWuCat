using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;

namespace LaoWuCat
{
    // The worker handles only the caller's registered app, never a path or URL
    // chosen by command line. It is extracted from the installed desktop client.
    internal static class UpdateWorker
    {
        [STAThread] public static int Main(string[] args)
        {
            int stage = 1;
            try
            {
                int pid;
                if (args.Length != 3 || !Int32.TryParse(args[0], out pid) || pid <= 0) return stage;
                string id = args[1];
                string self = Assembly.GetExecutingAssembly().Location;
#if INAPP_TEST
                UpdateClient.DataDirectory = Directory.GetParent(Path.GetDirectoryName(self)).FullName;
                InstallHost host = new InAppSmokeHost();
                string installerLock = host.AppMutex + ".Setup";
#else
                InstallHost host = new WindowsHost();
                const string installerLock = @"Local\LaoWuCat8.Setup";
#endif
                if (!UpdateHandoff.Same(self, UpdateHandoff.WorkerPath(id))) return stage;
                bool acquired;
                using (var gate = new Mutex(true, installerLock, out acquired))
                using (var parent = Process.GetProcessById(pid))
                using (var ready = EventWaitHandle.OpenExisting(UpdateHandoff.Event(id,"Ready")))
                using (var apply = EventWaitHandle.OpenExisting(UpdateHandoff.Event(id,"Commit")))
                using (var cancel = EventWaitHandle.OpenExisting(UpdateHandoff.Event(id,"Cancel")))
                using (var opened = new EventWaitHandle(false, EventResetMode.ManualReset, UpdateHandoff.Event(id,"Opened")))
                {
                    if (!acquired) return 2;
                    if (parent.HasExited || parent.SessionId != Process.GetCurrentProcess().SessionId) return 1;
                    var news = UpdateClient.ReadCached();
                    if (news == null || !news.HasUpdate || news.Sha256 != args[2]) return 1;
                    var path = UpdateClient.VerifiedPath(news);
                    byte[] verified = UpdateClient.ReadVerifiedUpdate(news, path);
                    stage = 3;
                    var old = InPlace.Validate(host, parent.MainModule.FileName, UpdateClient.CurrentVersion, news.Version);
                    if (parent.HasExited || cancel.WaitOne(0)) return 4;
                    ready.Set();
                    if (WaitHandle.WaitAny(new WaitHandle[]{cancel,apply},60000) != 1 || !parent.WaitForExit(30000)) return 4;
                    bool exclusive;
                    var instance = new Mutex(true, host.AppMutex, out exclusive);
                    if (!exclusive) { instance.Dispose(); return 4; }
                    try
                    {
                        InPlace.Apply(host, old, news.Version, verified, delegate(string app) {
                            instance.ReleaseMutex();
                            instance.Dispose();
                            instance = null;
                            Launch(app, "--updated", id, opened);
                        });
                    }
                    catch
                    {
                        if (instance != null) { instance.ReleaseMutex(); instance.Dispose(); instance = null; }
                        if (Installation.OwnFile(old.App, old.AppHash))
                            Launch(old.App, "--update-restored", id, opened);
                        return 5;
                    }
                    finally { if (instance != null) instance.Dispose(); }
                    Protocol.TryRemove(path);
                    FileBatch.IfEmpty(Path.GetDirectoryName(path));
                    return 0;
                }
            }
            catch (Exception) { return stage; }
        }

        private static void Launch(string app, string state, string token, EventWaitHandle opened)
        {
            opened.Reset();
            using (var child = Process.Start(new ProcessStartInfo(app, state + " " + token) {
                WorkingDirectory = Path.GetDirectoryName(app), UseShellExecute = false
            }))
            {
                if (child == null) throw new IOException("无法重新打开桌宠。");
                // Roll back only if the new application actually exited before
                // reporting readiness. Never replace a running process's files.
                var elapsed = Stopwatch.StartNew();
                try
                {
                    while (!opened.WaitOne(100) && elapsed.Elapsed.TotalSeconds < 30)
                    {
                        if (!child.HasExited) continue;
                        if (child.ExitCode != 0 && !opened.WaitOne(0))
                            throw new IOException("新版未能启动。");
                        break;
                    }
                }
                catch (InvalidOperationException) { /* process no longer observable */ }
            }
        }
    }
}
