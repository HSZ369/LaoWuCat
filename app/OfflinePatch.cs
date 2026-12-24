using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace LaoWuCat
{
    public static partial class UpdateClient
    {
        // If only a mirror is offline, a previously signed feed is still
        // useful. Never fall back on a signature error, rollback or refusal.
        internal static async Task<UpdateInfo> RefreshRetryAsync(UpdateInfo previous,CancellationToken token)
        {
            try{return await CheckAsync(token).ConfigureAwait(false);}
            catch(TransferFailure failure){
                token.ThrowIfCancellationRequested();
                if(failure.Reason!=Fault.Network&&failure.Reason!=Fault.Timeout&&failure.Reason!=Fault.Service)throw;
                VerifiedPath(previous);
                return previous;
            }
        }

        // Only a cached, currently signed release can be imported. The file
        // picker supplies bytes, never command lines or executable code.
        internal static async Task<string> ImportUpdateAsync(UpdateInfo info,string selected,IProgress<int> progress,
            CancellationToken token)
        {
            await DownloadGate.WaitAsync(token).ConfigureAwait(false);
            try{
                string output=VerifiedPath(info);
                return await Task.Run(delegate{
                    token.ThrowIfCancellationRequested();
                    string name=Path.GetFullPath(selected);
                    string ext=Path.GetExtension(name);
                    bool small=String.Equals(ext,".lwdelta",StringComparison.OrdinalIgnoreCase);
                    if(!small&&!String.Equals(ext,".exe",StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("请选择新版安装包或增量文件。");
                    if((File.GetAttributes(name)&(FileAttributes.Directory|FileAttributes.ReparsePoint))!=0)
                        throw new InvalidDataException("请选择实际的更新文件，不能使用链接或文件夹。");
                    if(small&&(info.FeedUrl!=Protocol.PublicFeed||info.DeltaSize<=0||info.DeltaSize>Protocol.DeltaLimit))
                        throw new InvalidDataException("此版本没有可用的增量文件，请选完整安装包。");
                    string temp=output+"."+Guid.NewGuid().ToString("N")+".partial";
                    try{
                        using(var file=File.OpenRead(name)){
                            long size=small?info.DeltaSize:info.SizeBytes;
                            if(file.Length!=size)
                                throw new InvalidDataException("文件大小不符，请选择 v"+info.Version+" 的完整文件。");
                            Directory.CreateDirectory(Path.GetDirectoryName(output));
                            using(var target=new FileStream(temp,FileMode.CreateNew,FileAccess.ReadWrite,FileShare.None)){
                                if(small){
                                    if(Protocol.Hash(file)!=info.DeltaSha256)
                                        throw new InvalidDataException("增量文件校验失败，请重新获取。");
                                    file.Position=0;
                                    if(progress!=null)progress.Report(20);
                                    using(var source=File.OpenRead(typeof(UpdateClient).Assembly.Location)){
                                        var block=AtlasBlock.Find(source,token);
                                        if(block==null||block.Length!=info.AtlasSize||block.Digest(source,token)!=info.AtlasSha256)
                                            throw new InvalidDataException("本机素材不同，请选择完整安装包。");
                                        if(progress!=null)progress.Report(45);
                                        block.Expand(file,info,source,target,token);
                                    }
                                }else{
                                    byte[] chunk=new byte[131072];int last=0;
                                    while(target.Length<size){
                                        token.ThrowIfCancellationRequested();
                                        int n=file.Read(chunk,0,(int)Math.Min(chunk.Length,size-target.Length));
                                        if(n==0)throw new InvalidDataException("文件不完整，请重新获取。");
                                        target.Write(chunk,0,n);
                                        int pct=(int)(target.Length*85/size);
                                        if(progress!=null&&pct!=last){last=pct;progress.Report(pct);}
                                    }
                                }
                                token.ThrowIfCancellationRequested();
                                if(progress!=null)progress.Report(90);
                                VerifyTransfer(target,info);
                            }
                        }
                        lock(Gate){
                            token.ThrowIfCancellationRequested();
                            if(output!=VerifiedPath(info))throw new InvalidDataException("更新目录已更改，请重试。");
                            Protocol.Commit(temp,output);
                        }
                        if(progress!=null)progress.Report(100);
                        return output;
                    }finally{Protocol.TryRemove(temp);}
                },token).ConfigureAwait(false);
            }finally{DownloadGate.Release();}
        }
    }
}
