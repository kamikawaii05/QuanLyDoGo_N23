using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace furnitureManagement
{
    public class Connection
    {
        // Biến private dùng nội bộ trong class này
        private string connectionString;

        // --- SỬA TẠI ĐÂY: Thêm Property public để SaleRepo truy cập được ---
        public string strCon
        {
            get { return connectionString; }
        }

        private static Connection instance;

        private Connection()
        {
            // Lấy chuỗi kết nối từ file App.config
            // Đảm bảo bạn đã add Reference 'System.Configuration' và có file App.config
            if (ConfigurationManager.ConnectionStrings["furnitureManagement"] != null)
            {
                connectionString = ConfigurationManager.ConnectionStrings["furnitureManagement"].ConnectionString;
            }
            else
            {
                // Fallback nếu không tìm thấy trong config (Code cứng để test)
                connectionString = @"Data Source=YOUR_SERVER_NAME;Initial Catalog=FurnitureDB;Integrated Security=True";
            }
        }

        public static Connection Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Connection();
                }
                return instance;
            }
            private set
            {
                instance = value;
            }
        }

        public DataTable executeQuery(string q, SqlParameter[] parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(q, connection);

                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    SqlDataAdapter adap = new SqlDataAdapter(cmd);
                    adap.Fill(data);

                }
                catch (Exception ex)
                {
                    throw new Exception($"Lỗi thực thi query: {ex.Message}");
                }
            }
            return data;
        }

        public int executeNonQuery(string q, SqlParameter[] parameters = null)
        {
            int data = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(q, connection);

                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    data = cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Lỗi thực thi command: {ex.Message}");
                }
            }
            return data;
        }

        public object executeScalar(string q, SqlParameter[] parameters = null)
        {
            object data = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(q, connection);

                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    data = cmd.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Lỗi thực thi scalar: {ex.Message}"); ;
                }
            }
            return data;
        }

        public bool testConnection(string q)
        {
            try
            {
                // Sửa logic test connection một chút cho an toàn
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}