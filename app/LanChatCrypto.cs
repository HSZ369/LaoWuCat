using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace LaoWuCat
{
    // A fresh, non-persisted Windows CNG key pair for this online session.
    // The discovery ID pins the public key. A nickname is not proof of identity.
    internal sealed class LanChatCrypto : IDisposable
    {
        internal const int Header=80, BodyHeader=25, MaxWire=Header+BodyHeader+900;
        const int Aad=52, Nonce=12, Tag=16;
        internal readonly string PublicKey,Id;
        readonly ECDiffieHellmanCng local;
        IntPtr algorithm;
        internal LanChatCrypto()
        {
            local=new ECDiffieHellmanCng(256);
            try{
                byte[] key;
                using(var pub=local.PublicKey)key=pub.ToByteArray();
                PublicKey=Convert.ToBase64String(key);
                Id=Identity(key);
                Check(BCryptOpenAlgorithmProvider(out algorithm,"AES",null,0));
                byte[] gcm=Encoding.Unicode.GetBytes("ChainingModeGCM\0");
                Check(BCryptSetProperty(algorithm,"ChainingMode",gcm,gcm.Length,0));
            }catch{Dispose();throw;}
        }
        static string Identity(byte[] key)
        {
            using(var hash=SHA256.Create())return Convert.ToBase64String(hash.ComputeHash(key),0,18);
        }
        internal static bool Matches(string id,string publicKey)
        {
            if(publicKey==null||publicKey.Length!=96)return false;
            try{
                var key=Convert.FromBase64String(publicKey);
                // BCRYPT_ECDH_PUBLIC_P256_MAGIC followed by a 32-byte coordinate size.
                return key.Length==72&&BitConverter.ToUInt32(key,0)==0x314b4345&&
                    BitConverter.ToUInt32(key,4)==32&&Identity(key)==id;
            }catch(FormatException){return false;}
        }
        byte[] Derive(string publicKey,string sender,string recipient)
        {
            using(var peer=ECDiffieHellmanCngPublicKey.FromByteArray(Convert.FromBase64String(publicKey),CngKeyBlobFormat.EccPublicBlob))
                return local.DeriveKeyFromHash(peer,HashAlgorithmName.SHA256,null,Encoding.ASCII.GetBytes("LWC3"+sender+recipient));
        }
        internal void Validate(string publicKey,string peerId)
        {
            byte[] secret=Derive(publicKey,peerId,Id);
            Array.Clear(secret,0,secret.Length);
        }
        internal byte[] Seal(string publicKey,string target,byte[] plain)
        {
            var packet=new byte[Header+plain.Length];
            Encoding.ASCII.GetBytes("LWC3"+Id+target).CopyTo(packet,0);
            var nonce=new byte[Nonce];
            using(var rng=RandomNumberGenerator.Create())rng.GetBytes(nonce);
            nonce.CopyTo(packet,Aad);
            byte[] encrypted=Transform(true,Derive(publicKey,Id,target),packet,plain);
            encrypted.CopyTo(packet,Header);
            return packet;
        }
        internal byte[] Open(string publicKey,string sender,byte[] packet)
        {
            var encrypted=new byte[packet.Length-Header];
            Buffer.BlockCopy(packet,Header,encrypted,0,encrypted.Length);
            return Transform(false,Derive(publicKey,sender,Id),packet,encrypted);
        }

        // .NET Framework 4.8 has no managed AesGcm type. Use bcrypt.dll in
        // single-shot GCM mode with the version and both IDs as authenticated data.
        byte[] Transform(bool encrypt,byte[] key,byte[] packet,byte[] input)
        {
            IntPtr handle=IntPtr.Zero;
            GCHandle pin=new GCHandle();
            try{
                Check(BCryptGenerateSymmetricKey(algorithm,out handle,IntPtr.Zero,0,key,key.Length,0));
                pin=GCHandle.Alloc(packet,GCHandleType.Pinned);
                IntPtr start=pin.AddrOfPinnedObject();
                var info=new AuthInfo{
                    Size=Marshal.SizeOf(typeof(AuthInfo)),Version=1,
                    Nonce=IntPtr.Add(start,Aad),NonceSize=Nonce,
                    Aad=start,AadSize=Aad,Tag=IntPtr.Add(start,Aad+Nonce),TagSize=Tag
                };
                var output=new byte[input.Length];int written;
                int status=encrypt?BCryptEncrypt(handle,input,input.Length,ref info,IntPtr.Zero,0,output,output.Length,out written,0):
                    BCryptDecrypt(handle,input,input.Length,ref info,IntPtr.Zero,0,output,output.Length,out written,0);
                if(status!=0||written!=input.Length){Array.Clear(output,0,output.Length);throw new CryptographicException();}
                return output;
            }finally{
                Array.Clear(key,0,key.Length);
                if(pin.IsAllocated)pin.Free();
                if(handle!=IntPtr.Zero)BCryptDestroyKey(handle);
            }
        }
        public void Dispose()
        {
            if(algorithm!=IntPtr.Zero){BCryptCloseAlgorithmProvider(algorithm,0);algorithm=IntPtr.Zero;}
            local.Dispose();
        }
        static void Check(int status){if(status!=0)throw new CryptographicException(status);}

        [StructLayout(LayoutKind.Sequential)]
        struct AuthInfo
        {
            internal int Size,Version;
            internal IntPtr Nonce;internal int NonceSize;
            internal IntPtr Aad;internal int AadSize;
            internal IntPtr Tag;internal int TagSize;
            internal IntPtr Mac;internal int MacSize,AadBytes;
            internal long DataBytes;
            internal int Flags;
        }
        const string BCrypt="bcrypt.dll";
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport(BCrypt,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int BCryptOpenAlgorithmProvider(out IntPtr algorithm,string id,string implementation,int flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport(BCrypt,ExactSpelling=true,CharSet=CharSet.Unicode)]
        static extern int BCryptSetProperty(IntPtr obj,string name,byte[] value,int size,int flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport(BCrypt)]static extern int BCryptCloseAlgorithmProvider(IntPtr algorithm,int flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport(BCrypt)]static extern int BCryptGenerateSymmetricKey(IntPtr algorithm,out IntPtr key,IntPtr obj,int size,byte[] secret,int length,int flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport(BCrypt)]static extern int BCryptDestroyKey(IntPtr key);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport(BCrypt)]static extern int BCryptEncrypt(IntPtr key,byte[] input,int size,ref AuthInfo info,IntPtr iv,int ivSize,[Out] byte[] output,int capacity,out int written,int flags);
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [DllImport(BCrypt)]static extern int BCryptDecrypt(IntPtr key,byte[] input,int size,ref AuthInfo info,IntPtr iv,int ivSize,[Out] byte[] output,int capacity,out int written,int flags);
    }
}
