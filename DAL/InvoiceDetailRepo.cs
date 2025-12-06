using furnitureManagement;
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace FurnitureManagement.DAL
{
    public class InvoiceDetailRepo
    {
        private readonly string _connectionString = Connection.Instance.strCon;

        /// <summary>
        /// Lấy danh sách chi tiết hóa đơn (KHÔNG JOIN ProductName).
        /// </summary>
       
        /// <summary>
        /// Thêm danh sách chi tiết hóa đơn (TRONG transaction).
        /// </summary>
        
    }
}
