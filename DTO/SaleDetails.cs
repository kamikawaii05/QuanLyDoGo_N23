
namespace DTO
{
    public class SaleDetails
    {
        public string SaleID { get; set; }

        public string ProductID { get; set; }

        public int Quantity { get; set; }

        public long UnitPrice { get; set; }
        private long _lineTotal;
        public long LineTotal
        {
            get { return Quantity * UnitPrice; }
            set { _lineTotal = value; }
        }

        public string ProductName { get; set; }
    }
}
