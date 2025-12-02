using System;

namespace FurnitureManagement.DTO
{
    public  class Customers
    {
        public int ID_An {  get; set; }
        public string CustomerID { get; set; }
        public string FullName { get; set; }
        public string Phone {  get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Note { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
