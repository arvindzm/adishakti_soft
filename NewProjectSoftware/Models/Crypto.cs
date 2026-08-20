using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RealEstateRegalSpace
{
    public class Crypto
    {
        private static readonly byte[] Key;
        private static readonly byte[] IV;

        static Crypto()
        {
            try
            {
                string EncryptionKey = "ABCDEHJKLMNHBJKOAAAA";
                byte[] salt = new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 };
                using (Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, salt))
                {
                    Key = pdb.GetBytes(32);
                    IV = pdb.GetBytes(16);
                }
            }
            catch
            {
                Key = new byte[32];
                IV = new byte[16];
            }
        }

        public static string Encrypt(string clearText)
        {
            try
            {
                byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
                using (Aes encryptor = Aes.Create())
                {
                    encryptor.Key = Key;
                    encryptor.IV = IV;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(clearBytes, 0, clearBytes.Length);
                            cs.Close();
                        }
                        clearText = Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            catch { clearText = ""; }
            return clearText;
        }

        public static string Decrypt(string cipherText)
        {
            try
            {
                cipherText = cipherText.Replace(" ", "+");
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                using (Aes encryptor = Aes.Create())
                {
                    encryptor.Key = Key;
                    encryptor.IV = IV;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        cipherText = Encoding.Unicode.GetString(ms.ToArray());
                    }
                }
            }
            catch { cipherText = ""; }
            return cipherText;
        }

        public static object Decrypt(object p)
        {
            throw new NotImplementedException();
        }
    }
}
