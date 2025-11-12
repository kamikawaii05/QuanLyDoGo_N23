using System;
using System.Security.Cryptography;
using System.Text;

namespace FurnitureManagement.BLL
{
    /// <summary>
    /// Lớp này dùng để BĂM (Hash) và XÁC THỰC (Verify) mật khẩu.
    /// Rất quan trọng: Không bao giờ lưu mật khẩu gốc.
    /// </summary>
    public class PasswordHasher
    {
        public static byte[] HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                return sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        public static bool VerifyPassword(string plainTextPassword, byte[] hashedPasswordFromDB)
        {
            byte[] hashedInputPassword = HashPassword(plainTextPassword);

            if (hashedInputPassword.Length != hashedPasswordFromDB.Length)
            {
                return false;
            }

            for (int i = 0; i < hashedInputPassword.Length; i++)
            {
                if (hashedInputPassword[i] != hashedPasswordFromDB[i])
                {
                    return false; 
                }
            }

            return true; 
        }
    }
}