using furnitureManagement;
using System;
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
                throw new Exception($"Lỗi khi kiểm tra đăng nhập: {ex.Message}");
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
                throw new Exception($"Lỗi khi lấy PasswordHash: {ex.Message}");
            }
        }
    }
}