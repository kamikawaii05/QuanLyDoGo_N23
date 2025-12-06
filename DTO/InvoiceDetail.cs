using System;
using System.Collections.Generic;

namespace FurnitureManagement.DTO
{
    public class InvoiceDetail
    {
        public string InvoiceID { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalAmount { get; set; }
        public string Note { get; set; }

    }
}
