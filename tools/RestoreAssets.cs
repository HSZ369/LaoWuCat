// SPDX-License-Identifier: GPL-3.0-only
// Reads only the image resources of the pinned, verified LaoWuCat package.
// No code in a downloaded assembly is executed.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Web.Script.Serialization;
using LaoWuCat;

[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.8")]

internal static class RestoreAssets
{
    const string Expected="3F4F9AC9BCDEAB5C4D8717BC6AB63792041A597F6E93627AA9A95047F23003A4";
    sealed class Resource
    {
        public string name {get;set;}
        public string location {get;set;}
        public int size {get;set;}
        public string sha256 {get;set;}
    }
    static string Destination(string root, Resource entry)
    {
        if(entry.name==null||entry.size<1||entry.size>8388608||entry.name!=Path.GetFileName(entry.name))
            throw new InvalidDataException("Invalid artwork descriptor.");
        if(entry.name=="app.ico"&&entry.location=="assets/app.ico")return Path.Combine(root,"app.ico");
        if(!System.Text.RegularExpressions.Regex.IsMatch(entry.name,@"\A[a-z]+\.(?:png|lwskin)\z"))
            throw new InvalidDataException("Unexpected artwork filename.");
        var folder=entry.location=="assets/original/"+entry.name?"original":"breeds";
        if(entry.name.EndsWith(".lwskin")&&folder!="breeds")throw new InvalidDataException("Unexpected texture location.");
        if(entry.location!="assets/"+folder+"/"+entry.name)throw new InvalidDataException("Invalid artwork location.");
        return Path.Combine(root,folder,entry.name);
    }
    static void EnsureFolder(string target)
    {
        var dir=Directory.CreateDirectory(target);
        if((dir.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Refusing to write through a directory link.");
    }
    static void VerifyFile(string path, Resource item)
    {
        using(var input=File.OpenRead(path))
            if(input.Length!=item.size||Protocol.Hash(input)!=item.sha256)
                throw new InvalidDataException("Existing file differs, not overwritten: "+item.location);
    }
    static void Restore(string root,byte[] data)
    {
        var setup=Assembly.ReflectionOnlyLoad(data);
        Assembly app;
        using(var input=setup.GetManifestResourceStream("App.exe"))
        using(var buffer=new MemoryStream()){
            if(input==null||input.Length>data.Length)throw new InvalidDataException("Missing application image.");
            input.CopyTo(buffer);
            app=Assembly.ReflectionOnlyLoad(buffer.ToArray());
        }
        var items=new JavaScriptSerializer().Deserialize<Resource[]>(File.ReadAllText(Path.Combine(root,"resources.json")));
        var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var pending=new List<Resource>();
        EnsureFolder(root);
        EnsureFolder(Path.Combine(root,"original"));
        EnsureFolder(Path.Combine(root,"breeds"));
        foreach(var entry in items){
            if(entry.name=="frames.txt")continue; // Editable frame map is distributed with the source.
            var dest=Destination(root,entry);
            if(!names.Add(entry.name))throw new InvalidDataException("Duplicate artwork entry.");
            using(var input=app.GetManifestResourceStream(entry.name)){
                if(input==null||input.Length!=entry.size||Protocol.Hash(input)!=entry.sha256)
                    throw new InvalidDataException("Wrong image resource: "+entry.name);
            }
            if(File.Exists(dest))VerifyFile(dest,entry);else pending.Add(entry);
        }
        if(names.Count!=47||names.Count(n=>n.EndsWith(".png"))!=34||names.Count(n=>n.EndsWith(".lwskin"))!=12||!names.Contains("app.ico"))throw new InvalidDataException("Incomplete resource list.");
        foreach(var item in pending){
            var dest=Destination(root,item);
            using(var input=app.GetManifestResourceStream(item.name))
            using(var output=new FileStream(dest,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                input.CopyTo(output);
            VerifyFile(dest,item);
        }
        Console.WriteLine("Verified 34 PNG atlases, 12 packed skins and the application icon. Restored "+pending.Count+" files.");
    }
    public static int Main(string[] args)
    {
        string temporary=null;
        try{
            if(args.Length!=2)throw new ArgumentException("Run Restore-Assets.ps1 in the project root.");
            string root=Path.GetFullPath(args[0]),file=args[1];
            var signed=Protocol.Verify(Protocol.ReadSmall(Path.Combine(root,"release-8.1.0.json"),Protocol.ManifestLimit),
                Protocol.FeedKind,Protocol.PublicFeed);
            var info=new UpdateInfo(signed);
            if(info.Version!="8.1.0"||info.Sha256!=Expected)throw new InvalidDataException("Unexpected reference package.");
            if(file=="--download"){
                temporary=Path.Combine(Path.GetTempPath(),"LaoWuCat-assets-"+Guid.NewGuid().ToString("N")+".package");
                file=temporary;
                UpdateClient.FetchPackageAsync(info,file,null,CancellationToken.None,null,true).GetAwaiter().GetResult();
            }
            using(var input=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.Read)){
                UpdateClient.VerifyPackage(input,info);
                input.Position=0;
                using(var memory=new MemoryStream((int)input.Length)){
                    input.CopyTo(memory);
                    Restore(root,memory.ToArray());
                }
            }
            return 0;
        }catch(Exception ex){Console.Error.WriteLine(ex.Message);return 1;}
        finally{if(temporary!=null)Protocol.TryRemove(temporary);}
    }
}
