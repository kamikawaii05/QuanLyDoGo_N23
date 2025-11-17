using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace furnitureManagement
{
    public class Connection
    {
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
            if (executeNonQuery(q) > 0)
            {
                return true;
            }
            return false;
        }
    }
}