using furnitureManagement; 
using FurnitureManagement.DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace FurnitureManagement.DAL
{
    public class UsersRepo
    {
        private Connection data = Connection.Instance;

        public Users GetByEmail(string email)
        {
            string q = "SELECT * FROM Users WHERE Email = @Email";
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

                return user;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in GetByEmail: {ex.Message}", ex);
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

        

        public bool InsertUser(Users user)
        {
            string q = @"INSERT INTO Users 
                         (FullName, Email, PasswordHash, Phone, RoleID, IsFirstLogin) 
                         VALUES 
                         (@FullName, @Email, @PasswordHash, @Phone, @RoleID, @IsFirstLogin)";

            SqlParameter[] p =
            {
                new SqlParameter("@FullName", user.FullName),
                new SqlParameter("@Email", user.Email),
                new SqlParameter("@PasswordHash", user.PasswordHash), 
                new SqlParameter("@Phone", user.Phone),
                new SqlParameter("@RoleID", user.RoleID),
                new SqlParameter("@IsFirstLogin", 1)
            };

            try
            {
                int rowsAffected = data.executeNonQuery(q, p);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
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
        public DataTable getAllUsers()
        {
            string q = "select * from Users";
            try
            {
                return data.executeQuery(q);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in getAllUsers: {ex.Message}");
            }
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
                new SqlParameter("@Phone", user.Phone),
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


        
    }
}