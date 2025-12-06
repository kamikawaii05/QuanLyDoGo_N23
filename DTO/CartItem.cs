
namespace FurnitureManagement.DTO
{
    public class CartItem
    {
        public string ProductID { get; set; }
        public string ProductName { get; set; }
        public long Price { get; set; }
        public int Quantity { get; set; }
        public long LineTotal => Price * Quantity;
        public int Stock { get; set; }
    }
}
