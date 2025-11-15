using FurnitureManagement.DAL;
using System;
using System.Text; 
using System.Security.Cryptography;
using System.Net.Mail;

namespace BLL
{
    public class AccountService
    {
        private UsersRepo userRepo = new UsersRepo();

        public bool Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Please enter your email!");
            }
            if (!IsValidEmail(email))
            {
                throw new ArgumentException("Email is not in correct format!");
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Please enter your password!");
            }
           
            try
            {
                byte[] storedHash = userRepo.getPasswordHash(email);

                if (storedHash == null)
                {
                    return false; 
                }

                byte[] passwordHash = ComputeSha256Hash(password);

                return CompareByteArrays(storedHash, passwordHash);
            }
            catch (Exception ex)
            {
                throw new Exception("Login failed: " + ex.Message);
            }
        }
        private byte[] ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = Encoding.Unicode.GetBytes(rawData);
                return sha256Hash.ComputeHash(bytes);
            }
        }

        private bool CompareByteArrays(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }
            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        public string createUsernameByEmail(string email)
        {
            int atIndex = email.IndexOf('@');
            if (atIndex > 0)
            {
                return email.Substring(0, atIndex);
            }
            return email;
        }
        
    }
}