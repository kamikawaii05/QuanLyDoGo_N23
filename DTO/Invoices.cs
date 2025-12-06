using System;

namespace FurnitureManagement.DTO
{
    public class Invoices
    {
        // --- 1. THUỘC TÍNH GỐC (Database) ---
        public string InvoiceID { get; set; }
        public string SaleID { get; set; }
        public string CustomerID { get; set; }
        public string EmployeeID { get; set; }

        public long TotalAmount { get; set; }
        public long AmountPaid { get; set; }
        public long ChangeAmount { get; set; }

        public string Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Status { get; set; }


        // --- 2. THUỘC TÍNH HIỂN THỊ (JOIN từ bảng khác) ---
        public string CustomerName { get; set; }      
        public string EmployeeName { get; set; }       

        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerAddress { get; set; }


        // --- 3. Tiện ích ---
        public string AmountFormatted => string.Format("{0:N0}đ", TotalAmount);
    }
}
