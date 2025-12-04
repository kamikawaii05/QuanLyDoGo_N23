using FurnitureManagement.DAL;
using FurnitureManagement.DTO;
using System;
using System.Data;
using System.Net.Mail;
using System.Threading.Tasks;

namespace BLL
{
    public class AccountService
    {
        private UsersRepo userRepo = new UsersRepo();
        private EmailService emailService = new EmailService();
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

                if (!IsValidEmail(email)) throw new ArgumentException("Email is not in correct format!");
                if (CheckIfLocked(email)) throw new Exception("Your account has been locked!");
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

        public string createPassword(string email, DateTime date)
        {
            string username = createUsernameByEmail(email);
            string d = date.ToString("ddMMyyyy");
            return $"{username}{d}";
        }

        public DataTable getUserList()
        {
            return userRepo.GetAllUsers();
        }


        public string CreateAccount(Users u)
        {
            try
            {
                if (userRepo.EmailExists(u.Email)) return "Email already exists!";

                string rawPassword = GenerateAutoPassword(u.Email);
                u.PasswordHash = PasswordHasher.CreateHash(rawPassword);

                u.CreatedAt = DateTime.Now;
                u.IsActive = true;
                u.IsLocked = false;
                if (userRepo.InsertUser(u))
                {
                    try
                    {
                        emailService.SendNewAccountEmail(u.Email, u.FullName, u.Email, rawPassword);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Error: " + ex.Message);
                    }

                    return rawPassword;
                }

                return "Failed to create account";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        private string GenerateAutoPassword(string email)
        {
            string username = email.Split('@')[0];
            string datePart = DateTime.Now.ToString("ddMMyyyy");
            return $"{username}{datePart}";
        }

        public string update(Users u)
        {
            try
            {
                bool isSuccess = userRepo.UpdateUser(u);
                if (isSuccess) return "Success";
                else return "Please try again";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
        public string delete(string id)
        {
            try
            {
                bool isSuccess = userRepo.deleteUser(id);
                if (isSuccess) return "Success";
                else return "Please try again";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }
        public string ToggleLock(string userID, bool currentLockStatus)
        {
            bool newStatus = !currentLockStatus;

            if (userRepo.UpdateLockStatus(userID, newStatus))
            {
                return newStatus ? "Locked" : "Unlocked"; 
            }
            return "Error";
        }

        public bool CheckIfLocked(string email)
        {
            return userRepo.IsUserLocked(email);
        }

        public Users getUserByEmail(string email)
        {
            return userRepo.GetByEmail(email);
        }




    }
}