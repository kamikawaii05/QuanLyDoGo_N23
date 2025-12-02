using furnitureManagement;
using FurnitureManagement.DTO;
using System;
using System.Data;
using System.Data.SqlClient;

namespace FurnitureManagement.DAL
{
    public class ProductRepo
    {
        private Connection data = Connection.Instance;

        public bool insert(Products p)
        {
            string q = @"INSERT INTO Products 
                         (CategoryID, ProductName, Description, ImagePath, CostPrice, SalePrice, StockQty, MinStockQty, CreatedAt) 
                         VALUES 
                         (@CategoryID, @ProductName, @Description, @ImagePath, @CostPrice, @SalePrice, @StockQty, @MinStockQty, @CreatedAt)";

            SqlParameter[] param = {
                new SqlParameter("@CategoryID", p.CategoryID),
                new SqlParameter("@ProductName", p.ProductName),

                new SqlParameter("@Description", p.Description ?? (object)DBNull.Value),
                new SqlParameter("@ImagePath", p.ImagePath ?? (object)DBNull.Value),
                new SqlParameter("@CostPrice", p.CostPrice),
                new SqlParameter("@SalePrice", p.SalePrice),
                new SqlParameter("@StockQty", p.StockQty),
                new SqlParameter("@MinStockQty", p.MinStockQty),
                new SqlParameter("@CreatedAt", p.CreatedAt)
            };

            try
            {
                int rowsAffected = data.executeNonQuery(q, param);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message, ex);
            }
        }
        public DataTable GetAllProducts()
        {
            string q = @"
        SELECT 
            p.ProductID AS ID, 
            p.ProductName, 
            p.CategoryID,    
            c.CategoryName AS Category, 
            p.CostPrice, 
            p.SalePrice, 
            p.StockQty, 
            p.MinStockQty,     
            p.Description,   
            p.ImagePath,
            'Active' AS Status 
        FROM Products p
        LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
        ORDER BY p.ID_An DESC";

            return data.executeQuery(q);
        }

        public DataTable SearchProducts(string keyword)
        {
            string q = @"
                SELECT 
                    p.ProductID AS ID, 
                    p.ProductName, 
                    c.CategoryName AS Category, 
                    p.CostPrice, 
                    p.SalePrice, 
                    p.StockQty, 
                    p.ImagePath,
                    'Active' AS Status
                FROM Products p
                LEFT JOIN Categories c ON p.CategoryID = c.CategoryID
                WHERE p.ProductName LIKE @Keyword OR p.ProductID LIKE @Keyword";

            SqlParameter[] p = { new SqlParameter("@Keyword", "%" + keyword + "%") };

            return data.executeQuery(q, p);
        }
        public bool update(Products p)
        {
            string q = @"UPDATE Products SET 
                            CategoryID = @CategoryID, 
                            ProductName = @ProductName, 
                            Description = @Description, 
                            ImagePath = @ImagePath, 
                            CostPrice = @CostPrice, 
                            SalePrice = @SalePrice, 
                            StockQty = @StockQty, 
                            MinStockQty = @MinStockQty
                         WHERE ProductID = @ProductID";

            SqlParameter[] param = {
                new SqlParameter("@ProductID", p.ProductID), 
                new SqlParameter("@CategoryID", p.CategoryID),
                new SqlParameter("@ProductName", p.ProductName),
                new SqlParameter("@Description", p.Description ?? (object)DBNull.Value),
                new SqlParameter("@ImagePath", p.ImagePath ?? (object)DBNull.Value),
                new SqlParameter("@CostPrice", p.CostPrice),
                new SqlParameter("@SalePrice", p.SalePrice),
                new SqlParameter("@StockQty", p.StockQty),
                new SqlParameter("@MinStockQty", p.MinStockQty)
            };

            try
            {
                return data.executeNonQuery(q, param) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi Update DAL: " + ex.Message, ex);
            }
        }

        public bool delete(string productID)
        {
            string q = "DELETE FROM Products WHERE ProductID = @ProductID";

            SqlParameter[] param = {
                new SqlParameter("@ProductID", productID)
            };

            try
            {
                return data.executeNonQuery(q, param) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error: " + ex.Message, ex);
            }
        }
    }

}
