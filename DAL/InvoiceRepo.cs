using furnitureManagement; 
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace FurnitureManagement.DAL
{
    public class InvoiceRepo
    {
        private Connection data = Connection.Instance;
        private string _connectionString = Connection.Instance.strCon;

        public List<Invoices> getInvoices()
        {
            string query = @"
                SELECT 
                    i.InvoiceID, 
                    i.CreatedAt, 
                    i.TotalAmount, 
                    i.Status, 
                    i.CustomerID,
                    i.EmployeeID,
                    c.FullName AS CustomerName,
                    u.FullName AS EmployeeName
                FROM Invoices i
                LEFT JOIN Customers c ON i.CustomerID = c.CustomerID
                LEFT JOIN Users u ON i.EmployeeID = u.UserID
                ORDER BY i.CreatedAt DESC";

            try
            {
                DataTable dt = data.executeQuery(query, null);
                return MapDataTableToList(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi tại InvoiceRepo.getInvoices(): " + ex.Message);
            }
        }

        public List<Invoices> searchInvoice(string keyword)
        {
            string query = @"
                SELECT 
                    i.InvoiceID, 
                    i.CreatedAt, 
                    i.TotalAmount, 
                    i.Status, 
                    i.CustomerID,
                    i.EmployeeID,
                    c.FullName AS CustomerName,
                    u.FullName AS EmployeeName
                FROM Invoices i
                LEFT JOIN Customers c ON i.CustomerID = c.CustomerID
                LEFT JOIN Users u ON i.EmployeeID = u.UserID
                WHERE i.InvoiceID LIKE @Keyword 
                   OR c.FullName LIKE @Keyword
                ORDER BY i.CreatedAt DESC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Keyword", "%" + keyword + "%")
            };

            try
            {
                DataTable dt = data.executeQuery(query, parameters);
                return MapDataTableToList(dt);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi tại searchInvoice(): " + ex.Message);
            }
        }

        public Invoices GetInvoiceByID(string invoiceID)
        {
            Invoices inv = null;

            string query = @"
                SELECT 
                    i.InvoiceID,
                    i.CreatedAt,
                    i.TotalAmount,
                    i.Status,
                    c.FullName AS CustomerName,
                    c.Phone AS CustomerPhone,
                    c.Email AS CustomerEmail,
                    c.Address AS CustomerAddress,
                    u.FullName AS EmployeeName,
                    i.Note
                FROM Invoices i
                LEFT JOIN Customers c ON i.CustomerID = c.CustomerID
                LEFT JOIN Users u ON i.EmployeeID = u.UserID
                WHERE i.InvoiceID = @ID
            ";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ID", invoiceID);

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        inv = new Invoices
                        {
                            InvoiceID = rd["InvoiceID"].ToString(),
                            CreatedAt = Convert.ToDateTime(rd["CreatedAt"]),
                            TotalAmount = Convert.ToInt64(rd["TotalAmount"]),
                            Status = rd["Status"].ToString(),
                            CustomerName = rd["CustomerName"].ToString(),
                            CustomerPhone = rd["CustomerPhone"].ToString(),
                            CustomerEmail = rd["CustomerEmail"].ToString(),
                            CustomerAddress = rd["CustomerAddress"].ToString(),
                            EmployeeName = rd["EmployeeName"].ToString(),
                            Note = rd["Note"].ToString()
                        };
                    }
                }
            }

            return inv;
        }

        private List<Invoices> MapDataTableToList(DataTable dt)
        {
            var list = new List<Invoices>();

            foreach (DataRow row in dt.Rows)
            {
                var inv = new Invoices
                {
                    InvoiceID = row["InvoiceID"].ToString(),
                    CustomerID = row["CustomerID"]?.ToString(),
                    EmployeeID = row["EmployeeID"]?.ToString(),
                    Status = row["Status"]?.ToString() ?? "Unknown",
                    CustomerName = row["CustomerName"]?.ToString() ?? "Khách lẻ",
                    EmployeeName = row["EmployeeName"]?.ToString() ?? "Unknown"
                };

                if (row["CreatedAt"] != DBNull.Value)
                    inv.CreatedAt = Convert.ToDateTime(row["CreatedAt"]);

                if (row["TotalAmount"] != DBNull.Value)
                    inv.TotalAmount = Convert.ToInt64(row["TotalAmount"]);

                list.Add(inv);
            }

            return list;
        }
        public List<InvoiceItem> GetDetailsByInvoiceID(string invoiceID)
        {
            var list = new List<InvoiceItem>();

            string query = @"
                SELECT 
                    p.ProductName,
                    id.UnitPrice,
                    id.Quantity
                FROM InvoiceDetails id
                INNER JOIN Products p ON id.ProductID = p.ProductID 
                WHERE id.InvoiceID = @InvoiceID
            ";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceID);

                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    int rowNum = 1;
                    while (rd.Read())
                    {
                        long unitPrice = rd["UnitPrice"] != DBNull.Value ? (long)Convert.ToDecimal(rd["UnitPrice"]) : 0;
                        int quantity = Convert.ToInt32(rd["Quantity"]);

                        list.Add(new InvoiceItem
                        {
                            RowNumber = rowNum++,
                            ProductName = rd["ProductName"]?.ToString() ?? "N/A",
                            UnitPrice = unitPrice,
                            Quantity = quantity,
                            TotalPrice = unitPrice * quantity 
                        });
                    }
                }
            }
            return list;
        }

    }
}
