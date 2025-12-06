using System;

namespace FurnitureManagement.DTO
{
    public class ReportItem
    {
        public string InvoiceID { get; set; }
        public DateTime Date { get; set; }
        public string CustomerName { get; set; }
        public string StaffName { get; set; }
        public long Amount { get; set; } // Tổng tiền hóa đơn
        public long Profit { get; set; } // Lợi nhuận tính toán
    }

    public class DashboardStats
    {
        public long TotalSales { get; set; }
        public int TotalOrders { get; set; }
        public int TotalItemsSold { get; set; }
        public long TotalProfit { get; set; }
    }
}