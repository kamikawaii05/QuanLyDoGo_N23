using System;

namespace FurnitureManagement.DTO
{
    public class Products
    {
        public int ID_An { get; set; }
        public string ProductID { get; set; }
        public int CategoryID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; } 
        public long CostPrice { get; set; }   
        public long SalePrice { get; set; }   
        public int StockQty { get; set; }
        public int MinStockQty { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}