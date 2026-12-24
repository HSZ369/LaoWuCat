using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace LaoWuCat
{
    // The client controls the handoff. No downloaded code runs while the update is
    // being checked. Only a private copy of the locally embedded worker is started.
    internal static class UpdateHandoff
    {
        internal static string Event(string id, string name)
        {
            return @"Local\LaoWuCat8.Update." + id + "." + name;
        }
        internal static string WorkerPath(string id)
        {
            Guid key;
            if (!Guid.TryParseExact(id, "N", out key)) throw new InvalidDataException("更新会话不正确。");
            return Path.GetFullPath(Path.Combine(UpdateClient.DataDirectory, "Workers", "LaoWuCat.Update-" + key.ToString("N") + ".exe"));
        }
        internal static bool Same(string a, string b)
        {
            return String.Equals(Path.GetFullPath(a), Path.GetFullPath(b), StringComparison.OrdinalIgnoreCase);
        }
    }

#if !INAPP
    internal sealed class InAppUpdate : IDisposable
    {
        private readonly string id = Guid.NewGuid().ToString("N");
        private EventWaitHandle ready, commit, cancel;
        private Process process;
        private bool committed;

        private InAppUpdate() {}

        internal static Task<InAppUpdate> PrepareAsync(UpdateInfo info, string downloaded, CancellationToken stop)
        {
            return Task.Run(delegate {
                var pending = new InAppUpdate();
                try { pending.Start(info, downloaded, stop); return pending; }
                catch { pending.Dispose(); throw; }
            }, stop);
        }

        private void Start(UpdateInfo info, string downloaded, CancellationToken stop)
        {
            stop.ThrowIfCancellationRequested();
            string data = UpdateClient.VerifiedPath(info);
            if (!UpdateHandoff.Same(downloaded, data)) throw new InvalidDataException("更新文件路径异常。");
            using (var file = File.OpenRead(data)) UpdateClient.VerifyPackage(file, info);
            string worker = UpdateHandoff.WorkerPath(id);
            string directory = Path.GetDirectoryName(worker);
            Directory.CreateDirectory(directory);
            if ((File.GetAttributes(directory) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("更新目录不能是链接。");
            string expected;
            using (var image = typeof(InAppUpdate).Assembly.GetManifestResourceStream("LaoWuCat.Update.exe"))
            {
                if (image == null) throw new IOException("更新组件缺失，请检查当前版本。");
                expected = Protocol.Hash(image);
                image.Position = 0;
                using (var file = new FileStream(worker, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    image.CopyTo(file);
                    file.Flush(true);
                }
            }
            ready = new EventWaitHandle(false, EventResetMode.AutoReset, UpdateHandoff.Event(id, "Ready"));
            commit = new EventWaitHandle(false, EventResetMode.AutoReset, UpdateHandoff.Event(id, "Commit"));
            cancel = new EventWaitHandle(false, EventResetMode.ManualReset, UpdateHandoff.Event(id, "Cancel"));
            stop.ThrowIfCancellationRequested();
            using (var me = Process.GetCurrentProcess())
            using (var file = new FileStream(worker, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (Protocol.Hash(file) != expected) throw new InvalidDataException("更新组件校验失败。");
                process = Process.Start(new ProcessStartInfo(worker, me.Id + " " + id + " " + info.Sha256) {
                    WorkingDirectory = directory, UseShellExecute = false, CreateNoWindow = true
                });
            }
            if (process == null) throw new IOException("无法启动更新组件。");
            var elapsed = Stopwatch.StartNew();
            while (!ready.WaitOne(80))
            {
                stop.ThrowIfCancellationRequested();
                if (process.HasExited)
                {
                    if (process.ExitCode == 2) throw new IOException("已有安装、卸载或更新正在进行。请稍后重试。");
                    if (process.ExitCode == 3) throw new IOException("当前程序与安装记录不一致，已保留原版本。");
                    throw new IOException("未能验证更新文件，请重新检查更新。");
                }
                if (elapsed.Elapsed.TotalSeconds > 45) throw new IOException("准备更新超时，请稍后重试。");
            }
            stop.ThrowIfCancellationRequested();
        }

        internal void Commit()
        {
            if (committed || process == null || process.HasExited || !commit.Set())
                throw new IOException("本次更新已结束，请重试。");
            committed = true;
        }

        public void Dispose()
        {
            if (!committed && cancel != null) cancel.Set();
            if (process != null) process.Dispose();
            if (ready != null) ready.Dispose();
            if (cancel != null) cancel.Dispose();
            if (commit != null) commit.Dispose();
            if (!committed) CleanWorker(id);
        }

        private static void CleanWorker(string token)
        {
            string path = UpdateHandoff.WorkerPath(token);
            ThreadPool.QueueUserWorkItem(delegate {
                for (int i=0; i<40 && File.Exists(path); ++i)
                {
                    Protocol.TryRemove(path);
                    if (File.Exists(path)) Thread.Sleep(250);
                }
            });
        }

        internal static void ReportRestart(string[] args, Action<string> toast)
        {
            Guid token;
            if (args.Length != 2 || !Guid.TryParseExact(args[1], "N", out token) ||
                (args[0] != "--updated" && args[0] != "--update-restored")) return;
            EventWaitHandle opened;
            if (!EventWaitHandle.TryOpenExisting(UpdateHandoff.Event(args[1], "Opened"), out opened)) return;
            using (opened) opened.Set();
            CleanWorker(args[1]);
            toast(args[0] == "--updated" ? "更新完成  ·  v" + UpdateClient.CurrentVersion : "更新未完成，已恢复原版本。请稍后重试。");
        }
    }
#endif
}
