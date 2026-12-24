using System;
using System.IO;
using System.Reflection;
using System.Threading;

// A temporary older client used only for an opt-in test of the real delivery package.
// This program never launches the installer, contacts a public endpoint or imports a
// channel into the end user's actual settings.
[assembly: AssemblyVersion("7.99.99")]
namespace LaoWuCat
{
    internal static class PublisherKey {internal static string Xml;}
    internal static class ReleaseSmoke
    {
        internal static int Main(string[] args)
        {
            try
            {
                var request = new Publication { InstallerPath = args[0], NoticeTitle = "本机发布演练",
                    NoticeBody = "验证公告接收与完整安装包下载。", Notes = "回环验证" };
                string version = Publisher.ReadVersion(request.InstallerPath);
                using (var author = PublisherCredentials.NewRsa())
                {
                    PublisherKey.Xml=author.ToXmlString(false);
                    var result = Rehearsal.RunAsync(request, author, null, CancellationToken.None)
                        .GetAwaiter().GetResult();
                    using (var file = File.OpenRead(request.InstallerPath)) UpdateClient.VerifyPackage(file, result);
                    if (!result.HasUpdate || !result.HasNotice || result.Version != version ||
                        result.NoticeBody != request.NoticeBody) throw new InvalidDataException("Unexpected release information.");
                    Console.WriteLine("PASS ephemeral test key + loopback " + UpdateClient.CurrentVersion + " -> " + result.Version);
                    Console.WriteLine("PASS notice + package download, " + result.SizeBytes + " bytes");
                    Console.WriteLine("PASS SHA256 " + result.Sha256);
                }
                return 0;
            }
            catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
        }
    }
}
