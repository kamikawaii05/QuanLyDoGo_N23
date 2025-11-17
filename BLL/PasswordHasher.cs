using System;
using System.Security.Cryptography;
using System.Text;

namespace BLL
{
    public static class PasswordHasher
    {
        private static byte[] ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = Encoding.Unicode.GetBytes(rawData);
                return sha256Hash.ComputeHash(bytes);
            }
        }
        private static bool CompareByteArrays(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;

            bool result = true;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) result = false;
            }
            return result;
        }
        public static byte[] CreateHash(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentNullException(nameof(password));

            return ComputeSha256Hash(password);
        }
        public static bool VerifyHash(string password, byte[] storedHash)
        {
            if (string.IsNullOrEmpty(password) || storedHash == null)
                return false;
            byte[] newHash = ComputeSha256Hash(password);
            return CompareByteArrays(storedHash, newHash);
        }
    }
}