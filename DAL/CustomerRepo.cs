using furnitureManagement;
using FurnitureManagement.DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace FurnitureManagement.DAL
{
    public class CustomerRepo
    {
        private Connection data = Connection.Instance;

        public bool insert(Customers cus)
        {
            string q = @"INSERT INTO Customers 
                         (FullName, Phone, Email, Address, Note) 
                         VALUES 
                         (@FullName, @Phone, @Email, @Address, @Note)";

            SqlParameter[] p =
            {
                new SqlParameter("@FullName", cus.FullName),
                new SqlParameter("@Email", cus.Email),
                new SqlParameter("@Phone", cus.Phone), 
                new SqlParameter("@Address", cus.Address),
                new SqlParameter("@Note", cus.Note)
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

        public bool update(Customers cus)
        {
            string q = @"UPDATE Customers SET 
                        FullName = @FullName, 
                        Email = @Email, 
                        Phone = @Phone, 
                        Address = @Address, 
                        Note = @Note 
                      WHERE CustomerID = @ID";

            SqlParameter[] p =
            {
                new SqlParameter("@ID", cus.CustomerID),
                new SqlParameter("@FullName", cus.FullName),
                new SqlParameter("@Email", cus.Email),
                new SqlParameter("@Phone", cus.Phone),
                new SqlParameter("@Address", cus.Address),
                new SqlParameter("@Note", cus.Note)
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

        public bool delete(string id)
        {
            string q = @"DELETE FROM Customers WHERE CustomerID = @CustomerID";

            SqlParameter[] sqlParameters = { new SqlParameter("@CustomerID", id) };

            try
            {
                int rowsAffected = data.executeNonQuery(q, sqlParameters);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in deleteCustomer: {ex.Message}");
            }
        }

        public DataTable getAllCus()
        {
            string q = @"SELECT CustomerID, FullName, Email, Phone, Address, Note, CreatedAt FROM Customers";
            return data.executeQuery(q);
        }

        public bool getCustomer(string id)
        {
            string q = "SELECT * FROM Customers WHERE CustomerID = @CustomerID";
            SqlParameter[] sqlParameters = { new SqlParameter("@CustomerID", id) };
            try
            {
                DataTable dt = data.executeQuery(q, sqlParameters);
                return dt != null && dt.Rows.Count > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error in getCustomer: {ex.Message}", ex);
            }
        }
    }
}