using furnitureManagement; 
using FurnitureManagement.DTO;
using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace FurnitureManagement.DAL
{
    public class UsersRepo
    {
        private Connection data = Connection.Instance;

        public Users GetByEmail(string email)
        {
            string q = @"SELECT 
                    u.*, 
                    r.RoleName 
                 FROM Users u
                 LEFT JOIN Roles r ON u.RoleID = r.RoleID
                 WHERE u.Email = @Email";
            SqlParameter[] sqlParameters = { new SqlParameter("@Email", email) };

            try
            {
                DataTable dt = data.executeQuery(q, sqlParameters);
                if (dt == null || dt.Rows.Count == 0) return null;

                DataRow row = dt.Rows[0];
                Users user = new Users();

                user.UserID = row["UserID"].ToString();
                user.Email = row["Email"].ToString();
                user.FullName = row["FullName"].ToString();
                user.Phone = row["Phone"].ToString();
                user.RoleID = row["RoleID"] == DBNull.Value ? 0 : (int)row["RoleID"];
                user.PasswordHash = row["PasswordHash"] == DBNull.Value ? null : (byte[])row["PasswordHash"];
                user.LastLogin = row["LastLogin"] == DBNull.Value ? (DateTime?)null : (DateTime?)row["LastLogin"];
                user.RoleName = row["RoleName"] == DBNull.Value ? "" : row["RoleName"].ToString();

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in GetByEmail: {ex.Message}", ex);
            }
        }

        public bool createPassword(string email)
        {
            string q = "select Email, createAt from Users where Email = @Email";
            SqlParameter[] sqlParameters = { 
                new SqlParameter("@Email", email),
                new SqlParameter("@createAt", DateTime.Now)
            };
            try
            {
                int rowsAffected = data.executeNonQuery(q, sqlParameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        public bool changePassword(string email, byte[] newHash)
        {
            string q = "UPDATE Users SET PasswordHash = @PasswordHash WHERE Email = @Email";
            SqlParameter[] sqlParameters =
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@PasswordHash", newHash)
            };

            try
            {
                int rowsAffected = data.executeNonQuery(q, sqlParameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in changePassword: {ex.Message}");
            }
        }



        public bool InsertUser(Users u)
        {
            string q = @"INSERT INTO Users 
                 (FullName, Email, PasswordHash, Phone, Avatar, RoleID, IsActive, IsLocked, CreatedAt) 
                 VALUES 
                 (@FullName, @Email, @PasswordHash, @Phone, @Avatar, @RoleID, @IsActive, @IsLocked, @CreatedAt)";

            SqlParameter[] parameters = {
                new SqlParameter("@FullName", u.FullName),
                new SqlParameter("@Email", u.Email),
                new SqlParameter("@PasswordHash", u.PasswordHash),
                new SqlParameter("@Phone", string.IsNullOrEmpty(u.Phone) ? (object)DBNull.Value : u.Phone),
                new SqlParameter("@Avatar", string.IsNullOrEmpty(u.Avatar) ? (object)DBNull.Value : u.Avatar),
                new SqlParameter("@RoleID", u.RoleID),
                new SqlParameter("@IsActive", u.IsActive),
                new SqlParameter("@IsLocked", u.IsLocked),
                new SqlParameter("@CreatedAt", u.CreatedAt)
            };

            try
            {
                return data.executeNonQuery(q, parameters) > 0;
            }
            catch (System.Exception ex)
            {
                if (ex.Message.Contains("UNIQUE KEY constraint") && ex.Message.Contains("Email"))
                {
                    throw new System.Exception("Email này đã tồn tại trong hệ thống!");
                }
                if (ex.Message.Contains("UNIQUE KEY constraint") && ex.Message.Contains("Phone"))
                {
                    throw new System.Exception("Số điện thoại này đã tồn tại!");
                }
                throw new System.Exception("Error: " + ex.Message);
            }
        }
        public bool EmailExists(string email)
        {
            string q = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
            SqlParameter[] p = { new SqlParameter("@Email", email) };
            int count = (int)data.executeScalar(q, p);
            return count > 0;
        }

        public void UpdateLastLogin(string email)
        {
            string q = "UPDATE Users SET LastLogin = GETDATE() WHERE Email = @Email";
            SqlParameter[] p = { new SqlParameter("@Email", email) };
            data.executeNonQuery(q, p);
        }
        public DataTable GetAllUsers()
        {
            string q = @"SELECT 
                    u.UserID, 
                    u.FullName, 
                    u.Email, 
                    u.Phone, 
                    u.CreatedAt, 
                    u.RoleID,
                    r.RoleName,
                    u.IsActive, 
                    u.IsLocked,
                    CASE 
                        WHEN u.IsLocked = 1 THEN 'Locked'     
                        WHEN u.IsActive = 1 THEN 'Active'   
                        ELSE 'Inactive'                       
                    END AS Status

                 FROM Users u
                 LEFT JOIN Roles r ON u.RoleID = r.RoleID
                 ORDER BY u.CreatedAt DESC"; 

            return data.executeQuery(q);
        }

        public bool UpdateUser(Users user)
        {
            string q = @"UPDATE Users 
                         SET FullName = @FullName, 
                             Phone = @Phone, 
                             RoleID = @RoleID
                         WHERE UserID = @UserID";
            SqlParameter[] sqlParameters =
            {
                new SqlParameter("@FullName", user.FullName),
                new SqlParameter("@Phone", string.IsNullOrEmpty(user.Phone) ? (object)DBNull.Value : user.Phone),       
                new SqlParameter("@RoleID", user.RoleID),
                new SqlParameter("@UserID", user.UserID)
            };

            try
            {
                int rowsAffected = data.executeNonQuery(q, sqlParameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in UpdateUser: {ex.Message}", ex);
            }
        }

        public bool deleteUser(string userId)
        {
            string q = "delete from Users where UserID = @UserID";
            SqlParameter[] sqlParameters = { new SqlParameter("@UserID", userId) };
            try
            {
                int rowsAffected = data.executeNonQuery(q, sqlParameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in deleteUser: {ex.Message}");
            }
        }



        public bool UserRole(string role)
        {
            string q = "select RoleID from Roles where RoleName = @RoleName";
            SqlParameter[] sqlParameters = { new SqlParameter("@RoleName", role) };
            try
            {
                int roleId = (int)data.executeScalar(q, sqlParameters);
                return roleId > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in UserRole: {ex.Message}");
            }
        }

        public bool SetFirstLoginFlag(string email, bool isFirstLogin)
        {
            string q = "UPDATE Users SET IsFirstLogin = @Flag WHERE Email = @Email";
            SqlParameter[] p =
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@Flag", isFirstLogin ? 1 : 0)
            };
            int r = data.executeNonQuery(q, p);
            return r > 0;
        }
        public bool UpdateLockStatus(string userID, bool newStatus)
        {
            string q = "UPDATE Users SET IsLocked = @IsLocked WHERE UserID = @UserID";
            SqlParameter[] param = {
                new SqlParameter("@IsLocked", newStatus),
                new SqlParameter("@UserID", userID)
            };

            try
            {
                return data.executeNonQuery(q, param) > 0;
            }
            catch { return false; }
        }

        public bool IsUserLocked(string email)
        {
            string q = "SELECT IsLocked FROM Users WHERE Email = @Email";
            SqlParameter[] param = { new SqlParameter("@Email", email) };

            DataTable dt = data.executeQuery(q, param);
            if (dt.Rows.Count > 0)
            {
                return Convert.ToBoolean(dt.Rows[0]["IsLocked"]);
            }
            return false;
        }
    }
}