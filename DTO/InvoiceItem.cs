using System;

namespace FurnitureManagement.DTO
{
    public class InvoiceItem
    {
        public int RowNumber { get; set; } 
        public string ProductName { get; set; }

        public int Quantity { get; set; }
        public long UnitPrice { get; set; } 

        public long TotalPrice { get; set; } 
    }
}