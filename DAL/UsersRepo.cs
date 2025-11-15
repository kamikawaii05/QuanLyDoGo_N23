using furnitureManagement;
using System;
using System.Data;
using System.Data.SqlClient;

namespace FurnitureManagement.DAL
{
    public class UsersRepo
    {
        private Connection data = Connection.Instance;
        public bool checkLogin(string email, string password)
        {
            string q = "select count(*) from Users where Email = @Email and Password = @Password";
            SqlParameter[] sqlParameters =
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password)
            };
            try
            {
                int count = (int)data.executeScalar(q, sqlParameters);
                return count > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }
        public byte[] getPasswordHash(string email)
        {
            string q = "select PasswordHash from Users where Email = @Email";
            SqlParameter[] sqlParameters =
            {
                new SqlParameter("@Email", email)
            };
            try
            {
                object result = data.executeScalar(q, sqlParameters);

                if (result != null && result != DBNull.Value)
                {
                    return (byte[])result;
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }
        public string getUserByEmail(string email)
        {
            string q = "select UserId from Users where Email = @Email";
            SqlParameter[] sqlParameters =
            {
                new SqlParameter("@Email", email)
            };
            try
            {
                object result = data.executeScalar(q, sqlParameters);
                if (result != null && result != DBNull.Value)
                {
                    return (string)result;
                }
                else
                {
                    return "";
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }
        public DataTable getALLUsers()
        {
            string q = "select * from Users";
            try
            {
                return data.executeQuery(q);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }
        public bool changePassword(string email, string newPassword)
        {
            string q = "update Users set Password = @Password where Email = @Email";
            SqlParameter[] sqlParameters =
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", newPassword)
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
        public bool deleteUser(string userId)
        {
            string q = "delete from Users where UserID = @UserID";
            SqlParameter[] sqlParameters =
            {
                new SqlParameter("@UserID", userId)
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
        public bool UserRole(string role)
        {
            string q = "selecy RoleID from Roles where RoleName = @RoleName";
            SqlParameter[] sqlParameters =
            {
                new SqlParameter("@RoleName", role)
            };
            try
            {
                int roleId = (int)data.executeScalar(q, sqlParameters);
                return roleId > 0;
            }
            catch( Exception ex)
            {
                throw new Exception($"Error: {ex.Message}");
            }
        }

        //public string regenerateLoginToken(string UserID)
        //{
        //    string newToken = Guid.NewGuid().ToString();

        //}
    }
}