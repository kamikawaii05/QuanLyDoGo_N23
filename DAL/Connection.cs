using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;


namespace furnitureManagement
{
    public class Connection
    {
        private static string connectionString;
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
        public DataTable excuteQuery(string q)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(q, connection);
                    SqlDataAdapter adap = new SqlDataAdapter(cmd);
                    adap.Fill(data);
                    connection.Close();
                }
                catch(Exception ex)
                {
                    throw new Exception($"Lỗi thực thi query: {ex.Message}");
                }
            }
            return data;
        }
        public int excuteNonQuery(string q)
        {
            int data = 0;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(q, connection);
                    data = cmd.ExecuteNonQuery();
                    connection.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception($"Lỗi thực thi command: {ex.Message}");
                }
            }
            return data;
        }
        public object excuteScalar(string q)
        {
            object data = 0;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand(q, connection);
                    data = cmd.ExecuteScalar();
                    connection.Close();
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
            if( excuteNonQuery(q) > 0)
            {
                return true;
            }
            return false;
        }
    }
}
