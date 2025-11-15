using System;
using System.Security.Cryptography;
using System.Text;

namespace LocalAppDb.Services
{
    /// <summary>
    /// خدمة التشفير والفك - لتأمين البيانات الحساسة
    /// </summary>
    public class EncryptionService
    {
        private static readonly string EncryptionKey = "SuperSecret123KeyFor2025!@#$%^&*()"; // يجب تغييره

        /// <summary>
        /// تشفير نص
        /// </summary>
        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return plainText;

            try
            {
                using (var aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(EncryptionKey.PadRight(32).Substring(0, 32));
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                    {
                        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                        byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                        byte[] result = new byte[aes.IV.Length + encryptedBytes.Length];
                        Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
                        Buffer.BlockCopy(encryptedBytes, 0, result, aes.IV.Length, encryptedBytes.Length);

                        return Convert.ToBase64String(result);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في التشفير: {ex.Message}");
                return plainText;
            }
        }

        /// <summary>
        /// فك التشفير
        /// </summary>
        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return cipherText;

            try
            {
                byte[] buffer = Convert.FromBase64String(cipherText);

                using (var aes = Aes.Create())
                {
                    aes.Key = Encoding.UTF8.GetBytes(EncryptionKey.PadRight(32).Substring(0, 32));
                    aes.Mode = CipherMode.CBC;
                    aes.Padding = PaddingMode.PKCS7;

                    byte[] iv = new byte[aes.IV.Length];
                    Buffer.BlockCopy(buffer, 0, iv, 0, iv.Length);
                    aes.IV = iv;

                    using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                    {
                        byte[] encryptedBytes = new byte[buffer.Length - iv.Length];
                        Buffer.BlockCopy(buffer, iv.Length, encryptedBytes, 0, encryptedBytes.Length);

                        byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                        return Encoding.UTF8.GetString(decryptedBytes);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في فك التشفير: {ex.Message}");
                return cipherText;
            }
        }

        /// <summary>
        /// تجزئة كلمة المرور (One-way)
        /// </summary>
        public static string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(passwordBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }

        /// <summary>
        /// التحقق من كلمة المرور
        /// </summary>
        public static bool VerifyPassword(string password, string hash)
        {
            string computedHash = HashPassword(password);
            return computedHash == hash;
        }
    }
}
