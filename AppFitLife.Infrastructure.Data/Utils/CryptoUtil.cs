using System.Security.Cryptography;
using System.Text;
using System.IO;

namespace AppFitLife.Infrastructure.Data.Utils
{
    public static class CryptoUtil
    {
        private static readonly byte[] SaltBytes = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };

        public static byte[] EncryptPassword(string password, string secret)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] secretBytes = SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(secret));
            return AES_Encrypt(passwordBytes, secretBytes);
        }

        public static bool VerifyPassword(string password, byte[] encryptedPassword, string secret)
        {
            var encryptedInput = EncryptPassword(password, secret);
            return encryptedInput.SequenceEqual(encryptedPassword);
        }

        private static byte[] AES_Encrypt(byte[] bytesToBeEncrypted, byte[] passwordBytes)
        {
            using var ms = new MemoryStream();
            using var AES = Aes.Create();
            AES.KeySize = 256;
            AES.BlockSize = 128;
            // Specify the hash algorithm and iteration count explicitly to avoid SYSLIB0041
            var key = new Rfc2898DeriveBytes(
                passwordBytes,
                SaltBytes,
                1000,
                HashAlgorithmName.SHA256
            );
            AES.Key = key.GetBytes(AES.KeySize / 8);
            AES.IV = key.GetBytes(AES.BlockSize / 8);
            AES.Mode = CipherMode.CBC;
            using (var cs = new CryptoStream(ms, AES.CreateEncryptor(), CryptoStreamMode.Write))
            {
                cs.Write(bytesToBeEncrypted, 0, bytesToBeEncrypted.Length);
                cs.Close();
            }
            return ms.ToArray();
        }
    }
}