using furnitureManagement;
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace FurnitureManagement.DAL
{
    public class ReportRepo
    {
        private Connection data = Connection.Instance;
        public DataTable GetSalesReport(DateTime fromDate, DateTime toDate)
        {
            string q = @"
            SELECT 
                i.InvoiceID,
                i.CreatedAt AS Date,
                c.FullName AS CustomerName,
                u.FullName AS StaffName,
                i.TotalAmount AS Amount,
                (
                    SELECT SUM((d.Quantity * d.UnitPrice) - (d.Quantity * p.CostPrice))
                    FROM InvoiceDetails d
                    JOIN Products p ON d.ProductID = p.ProductID
                    WHERE d.InvoiceID = i.InvoiceID
                ) AS Profit
            FROM Invoices i
            LEFT JOIN Customers c ON i.CustomerID = c.CustomerID
            LEFT JOIN Users u ON i.EmployeeID = u.UserID
            WHERE i.CreatedAt >= @FromDate AND i.CreatedAt <= @ToDate
            ORDER BY i.CreatedAt DESC";

            SqlParameter[] param = {
                new SqlParameter("@FromDate", fromDate),
                new SqlParameter("@ToDate", toDate)
            };

            try
            {
                return data.executeQuery(q, param);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi Update DAL: " + ex.Message, ex);
            }
        }
        public int GetTotalItemsSold(DateTime fromDate, DateTime toDate)
        {
            string q = @"
            SELECT ISNULL(SUM(d.Quantity), 0)
            FROM InvoiceDetails d
            JOIN Invoices i ON d.InvoiceID = i.InvoiceID
            WHERE i.CreatedAt >= @FromDate AND i.CreatedAt <= @ToDate";

            SqlParameter[] parameters = {
                new SqlParameter("@FromDate", fromDate),
                new SqlParameter("@ToDate", toDate)
            };

            try
            {
                return (int)data.executeScalar(q, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message, ex);
            }
        }
    }
}