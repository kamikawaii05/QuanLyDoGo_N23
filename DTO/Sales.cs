using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class Sales
    {
        public string SaleID { get; set; }

        public string CustomerID { get; set; }
        public string EmployeeID { get; set; }

        public DateTime SaleDate { get; set; } = DateTime.Now; // Mặc định là thời điểm hiện tại

        public string Status { get; set; } = "Paid"; // Mặc định là Paid

        public long TotalAmount { get; set; }

        public string Note { get; set; }

        public string CustomerName { get; set; }
        public string EmployeeName { get; set; }
    }
}
