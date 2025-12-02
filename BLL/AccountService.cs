using FurnitureManagement.DAL;
using FurnitureManagement.DTO;
using System;
using System.Net.Mail;

namespace BLL
{
    public class AccountService
    {
        private UsersRepo userRepo = new UsersRepo();
        public enum LoginResult
        {
            Failed,
            Success,
            FirstLogin
        }
        public LoginResult Login(string email, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                    throw new ArgumentException("Email and password are required!");

                if (!IsValidEmail(email))
                    throw new ArgumentException("Email is not in correct format!");

                Users user = userRepo.GetByEmail(email);

                if (user == null)
                    return LoginResult.Failed;

                if (!PasswordHasher.VerifyHash(password, user.PasswordHash))
                {
                    return LoginResult.Failed;
                }

                if (user.LastLogin == null)
                {
                    return LoginResult.FirstLogin;
                }

                userRepo.UpdateLastLogin(email);
                return LoginResult.Success;
            }
            catch (Exception ex)
            {
                throw new Exception("Login failed: " + ex.Message, ex);
            }
        }

        public bool changePassword(string email, string oldPassword, string newPassword)
        {
            try
            {
                Users user = userRepo.GetByEmail(email);
                if (user == null)
                    throw new Exception("User does not exist!");

                if (!PasswordHasher.VerifyHash(oldPassword, user.PasswordHash))
                {
                    throw new Exception("Old password is incorrect!");
                }

                byte[] newHash = PasswordHasher.CreateHash(newPassword);

                bool update = userRepo.changePassword(email, newHash);
                if (!update)
                    throw new Exception("Failed to update password!");

                userRepo.UpdateLastLogin(email);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Change password failed: " + ex.Message, ex);
            }
        }
        public bool SetNewPassword(string email, string newPassword)
        {
            try
            {
                byte[] newHash = PasswordHasher.CreateHash(newPassword);

                bool update = userRepo.changePassword(email, newHash);
                if (!update)
                    throw new Exception("Failed to update password!");

                userRepo.UpdateLastLogin(email);
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Set password failed: " + ex.Message, ex);
            }
        }
        public bool RegisterUser(Users userData, string password)
        {
            try
            {
                if (userRepo.EmailExists(userData.Email))
                    throw new Exception($"Email '{userData.Email}' is already registered.");

                userData.PasswordHash = PasswordHasher.CreateHash(password);

                bool isCreated = userRepo.InsertUser(userData);
                return isCreated;
            }
            catch (Exception ex)
            {
                throw new Exception("Registration failed: " + ex.Message, ex);
            }
        }
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch { return false; }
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