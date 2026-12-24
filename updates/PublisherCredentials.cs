// Author-only. Do not compile this file into the desktop pet.
using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace LaoWuCat
{
    internal static class PublisherCredentials
    {
        internal static readonly string KeyPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "LaoWuCat.Author", "Publisher.dpapi");

        private static readonly byte[] Purpose = Encoding.UTF8.GetBytes("LaoWuCat.Author.v1");

        internal static RSACryptoServiceProvider NewRsa()
        {
            var options = new CspParameters(24) { Flags = CspProviderFlags.CreateEphemeralKey };
            return new RSACryptoServiceProvider(3072, options) { PersistKeyInCsp = false };
        }

        internal static void WriteNew(string path, byte[] bytes)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
            using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                file.Write(bytes, 0, bytes.Length);
                file.Flush(true);
            }
        }

        internal static void Store(string path, RSACryptoServiceProvider key)
        {
            byte[] blob = key.ExportCspBlob(true);
            try { WriteNew(path, ProtectedData.Protect(blob, Purpose, DataProtectionScope.CurrentUser)); }
            finally { Array.Clear(blob, 0, blob.Length); }
        }

        private static byte[] ReadBlob(string path)
        {
            if (!File.Exists(path))
                throw new InvalidOperationException("当前账户没有作者密钥，请先从加密备份恢复。");
            try
            {
                return ProtectedData.Unprotect(File.ReadAllBytes(path), Purpose, DataProtectionScope.CurrentUser);
            }
            catch (CryptographicException)
            {
                throw new InvalidOperationException("无法用当前 Windows 账户打开密钥，请检查账户或恢复备份。");
            }
        }

        internal static RSA Open(string path, string expectedPublicKey)
        {
            byte[] blob = ReadBlob(path);
            RSA key = null;
            try
            {
                // Generated keys use the original CAPI format. Migrated private keys remain
                // in PKCS #12, so they never need a plaintext private export from CNG.
                if (blob.Length > 48 && Encoding.ASCII.GetString(blob, 0, 4) == "LWPK")
                {
                    using (var cert = OpenLocalCertificate(blob, expectedPublicKey))
                        key = cert.GetRSAPrivateKey();
                }
                else
                {
                    var csp = NewRsa();
                    key = csp;
                    csp.ImportCspBlob(blob);
                    if (csp.PublicOnly) throw new InvalidOperationException("请恢复包含私钥的加密备份。");
                }
                if (key == null || (expectedPublicKey != null && key.ToXmlString(false) != expectedPublicKey))
                    throw new InvalidOperationException("本地密钥与客户端公钥不匹配。已停止操作并保留原文件。");
                return key;
            }
            catch { if (key != null) key.Dispose(); throw; }
            finally { Array.Clear(blob, 0, blob.Length); }
        }

        private static X509Certificate2 OpenLocalCertificate(byte[] blob, string publicKey)
        {
            byte[] backup = new byte[blob.Length - 48];
            Buffer.BlockCopy(blob, 48, backup, 0, backup.Length);
            try { return Unpack(backup, Encoding.ASCII.GetString(blob, 4, 44), publicKey); }
            finally { Array.Clear(backup, 0, backup.Length); }
        }

        private static void Reprotect(string path, X509Certificate2 migrated)
        {
            byte[] secret = new byte[32];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(secret);
            string localPassword = Convert.ToBase64String(secret);
            Array.Clear(secret, 0, secret.Length);
            byte[] pfx = migrated.Export(X509ContentType.Pfx, localPassword);
            byte[] blob = new byte[pfx.Length + 48];
            try
            {
                Encoding.ASCII.GetBytes("LWPK" + localPassword, 0, 48, blob, 0);
                Buffer.BlockCopy(pfx, 0, blob, 48, pfx.Length);
                WriteNew(path, ProtectedData.Protect(blob, Purpose, DataProtectionScope.CurrentUser));
            }
            finally { Array.Clear(blob, 0, blob.Length); Array.Clear(pfx, 0, pfx.Length); }
        }

        // The PFX is a transport for the key. It does not confer trust on the installer.
        internal static void ExportBackup(string keyPath, string publicKey, string destination, string password)
        {
            if (String.IsNullOrWhiteSpace(password) || password.Length < 12 || password.Length > 128)
                throw new InvalidOperationException("请使用 12 至 128 位独立备份口令。");
            if (File.Exists(destination))
                throw new InvalidOperationException("备份文件已存在，请换一个新文件名。");
            byte[] backup;
            using (var key = Open(keyPath, publicKey))
            {
                if (key is RSACryptoServiceProvider)
                {
                    var request = new CertificateRequest("CN=LaoWuCat Author Backup", key,
                        HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                    using (var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1),
                        DateTimeOffset.UtcNow.AddYears(20)))
                        backup = certificate.Export(X509ContentType.Pfx, password);
                }
                else
                {
                    byte[] blob = ReadBlob(keyPath);
                    try
                    {
                        using (var certificate = OpenLocalCertificate(blob, publicKey))
                            backup = certificate.Export(X509ContentType.Pfx, password);
                    }
                    finally { Array.Clear(blob, 0, blob.Length); }
                }
            }
            try
            {
                using (var check = Unpack(backup, password, publicKey))
                    WriteNew(destination, backup);
            }
            finally { Array.Clear(backup, 0, backup.Length); }
        }

        private static X509Certificate2 Unpack(byte[] backup, string password, string publicKey)
        {
            try
            {
                var certificate = new X509Certificate2(backup, password,
                    X509KeyStorageFlags.Exportable | X509KeyStorageFlags.EphemeralKeySet);
                try
                {
                    using (var source = certificate.GetRSAPrivateKey())
                    {
                        if (source == null || (publicKey != null && source.ToXmlString(false) != publicKey))
                            throw new InvalidOperationException("备份与本客户端公钥不符，请选择对应的作者备份。");
                        byte[] proof = source.SignData(Purpose, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                        if (!source.VerifyData(Purpose, proof, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
                            throw new InvalidOperationException("备份密钥无法用于签名。");
                    }
                    return certificate;
                }
                catch { certificate.Dispose(); throw; }
            }
            catch (CryptographicException)
            {
                throw new InvalidOperationException("无法打开备份，请确认口令和备份文件。");
            }
        }

        internal static void RestoreBackup(string keyPath, string publicKey, string backupPath, string password)
        {
            if (File.Exists(keyPath))
                throw new InvalidOperationException("当前账户已有密钥。为免丢失，恢复操作不会覆盖它。");
            var info = new FileInfo(backupPath);
            if (!info.Exists || info.Length == 0 || info.Length > 1024 * 1024)
                throw new InvalidOperationException("请选择本工具生成的 .pfx 密钥备份。");
            using (var recovered = Unpack(File.ReadAllBytes(backupPath), password, publicKey))
                Reprotect(keyPath, recovered);
        }
    }
}
