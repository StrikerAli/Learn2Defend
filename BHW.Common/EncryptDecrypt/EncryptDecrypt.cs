using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.EncryptDecrypt
{
    public static class EncryptDecrypt
    {
        private static readonly byte[] Salt = new byte[] { 0x26, 0xdc, 0x41, 0x89, 0x15, 0x7a, 0xee, 0x3f, 0x3d, 0x11, 0xab, 0x29, 0x73, 0xc1, 0x75, 0x43 };
        private static readonly int Iterations = 2000;
        private static readonly int KeySize = 256;
        private static readonly string password = "bhw";
        public static string Encrypt(string stringToEncrypt)
        {

            try
            {
                byte[] plainTextBytes = Encoding.UTF8.GetBytes(stringToEncrypt);
                byte[] keyBytes = new Rfc2898DeriveBytes(password, Salt, Iterations).GetBytes(KeySize / 8);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = keyBytes;
                    aes.Mode = CipherMode.CBC;

                    byte[] iv = aes.IV;

                    using (var encryptor = aes.CreateEncryptor())
                    using (var memoryStream = new MemoryStream())
                    {
                        memoryStream.Write(iv, 0, iv.Length);

                        using (var cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                        {
                            cryptoStream.Write(plainTextBytes, 0, plainTextBytes.Length);
                            cryptoStream.FlushFinalBlock();
                        }

                        byte[] cipherTextBytes = memoryStream.ToArray();

                        return Convert.ToBase64String(cipherTextBytes);
                    }
                }
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }

        public static string Decrypt(string EncryptedText)
        {


            try
            {
                byte[] cipherTextBytes = Convert.FromBase64String(EncryptedText);
                byte[] keyBytes = new Rfc2898DeriveBytes(password, Salt, Iterations).GetBytes(KeySize / 8);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = keyBytes;
                    aes.Mode = CipherMode.CBC;

                    byte[] iv = new byte[16];
                    Array.Copy(cipherTextBytes, 0, iv, 0, iv.Length);

                    using (var decryptor = aes.CreateDecryptor(keyBytes, iv))
                    using (var memoryStream = new MemoryStream(cipherTextBytes, iv.Length, cipherTextBytes.Length - iv.Length))
                    using (var cryptoStream = new CryptoStream(memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        byte[] plainTextBytes = new byte[cipherTextBytes.Length - iv.Length];

                        int decryptedByteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);

                        return Encoding.UTF8.GetString(plainTextBytes, 0, decryptedByteCount);
                    }
                }
            }
            catch (Exception e)
            {
                return e.Message;
            }
        }
    }
}
