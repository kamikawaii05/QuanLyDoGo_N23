using FurnitureManagement.DAL;
using FurnitureManagement.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace FurnitureManagement.BLL
{
    public class ReportService
    {
        private ReportRepo _repo = new ReportRepo();

        public List<ReportItem> GetReportData(DateTime from, DateTime to, out DashboardStats stats)
        {
            DateTime actualTo = new DateTime(to.Year, to.Month, to.Day, 23, 59, 59);
            DateTime actualFrom = new DateTime(from.Year, from.Month, from.Day, 0, 0, 0);

            DataTable dt = _repo.GetSalesReport(actualFrom, actualTo);
            List<ReportItem> list = new List<ReportItem>();

            stats = new DashboardStats();

            foreach (DataRow row in dt.Rows)
            {
                ReportItem item = new ReportItem();
                item.InvoiceID = row["InvoiceID"].ToString();
                item.Date = row["Date"] == DBNull.Value ? DateTime.MinValue : (DateTime)row["Date"];
                item.CustomerName = row["CustomerName"].ToString();
                item.StaffName = row["StaffName"].ToString();
                item.Amount = row["Amount"] == DBNull.Value ? 0 : Convert.ToInt64(row["Amount"]);
                item.Profit = row["Profit"] == DBNull.Value ? 0 : Convert.ToInt64(row["Profit"]);

                list.Add(item);

                stats.TotalSales += item.Amount;
                stats.TotalProfit += item.Profit;
            }

            stats.TotalOrders = list.Count;
            stats.TotalItemsSold = _repo.GetTotalItemsSold(actualFrom, actualTo);

            return list;
        }

        public void GetDateRange(string period, out DateTime from, out DateTime to)
        {
            to = DateTime.Now;
            from = DateTime.Now;

            switch (period)
            {
                case "Today":
                    from = DateTime.Today;
                    break;
                case "Last 7 Days":
                    from = DateTime.Today.AddDays(-6);
                    break;
                case "This Month":
                    from = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    break;
                case "This Year":
                    from = new DateTime(DateTime.Now.Year, 1, 1);
                    break;
                default:
                    break;
            }
        }
    }
}