using System;

namespace FurnitureManagement.DTO
{
    public class Invoices
    {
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


        public string CustomerName { get; set; }      
        public string EmployeeName { get; set; }       

        public string CustomerPhone { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerAddress { get; set; }


        public string AmountFormatted => string.Format("{0:N0}đ", TotalAmount);
    }
}
