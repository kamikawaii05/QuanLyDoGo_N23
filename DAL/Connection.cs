using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace furnitureManagement
{
    public class Connection
    {
        // 1. Sửa: connectionString nên là 'private' (không static)
        //    Vì nó được gán trong hàm khởi tạo (non-static)
        private string connectionString;
        private static Connection instance;

        private Connection()
        {
            connectionString = ConfigurationManager.ConnectionStrings["furnitureManagement"].ConnectionString;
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

        // --- HÀM 1: ĐÃ NÂNG CẤP ---
        // Sửa lỗi chính tả: excute -> Execute
        // Thêm tham số: SqlParameter[] parameters = null
        public DataTable executeQuery(string q, SqlParameter[] parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(q, connection);

                    // THÊM ĐOẠN NÀY ĐỂ XỬ LÝ THAM SỐ
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    SqlDataAdapter adap = new SqlDataAdapter(cmd);
                    adap.Fill(data);

                    // Bỏ 'connection.Close()' vì 'using' đã tự đóng
                }
                catch (Exception ex)
                {
                    throw new Exception($"Lỗi thực thi query: {ex.Message}");
                }
            }
            return data;
        }

        // --- HÀM 2: ĐÃ NÂNG CẤP ---
        public int executeNonQuery(string q, SqlParameter[] parameters = null)
        {
            int data = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(q, connection);

                    // THÊM ĐOẠN NÀY ĐỂ XỬ LÝ THAM SỐ
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    data = cmd.ExecuteNonQuery();
                    // Bỏ 'connection.Close()'
                }
                catch (Exception ex)
                {
                    throw new Exception($"Lỗi thực thi command: {ex.Message}");
                }
            }
            return data;
        }

        // --- HÀM 3: ĐÃ NÂNG CẤP (QUAN TRỌNG NHẤT CHO BẠN) ---
        public object executeScalar(string q, SqlParameter[] parameters = null)
        {
            object data = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(q, connection);

                    // THÊM ĐOẠN NÀY ĐỂ XỬ LÝ THAM SỐ
                    // (Đây chính là đoạn sửa lỗi "@Email" của bạn)
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }

                    data = cmd.ExecuteScalar();
                    // Bỏ 'connection.Close()'
                }
                catch (Exception ex)
                {
                    // Lỗi "Must declare @Email" đã bị ném ra từ đây
                    throw new Exception($"Lỗi thực thi scalar: {ex.Message}"); ;
                }
            }
            return data;
        }

        public bool testConnection(string q)
        {
            // Dùng hàm đã sửa lỗi
            if (executeNonQuery(q) > 0)
            {
                return true;
            }
            return false;
        }
    }
}