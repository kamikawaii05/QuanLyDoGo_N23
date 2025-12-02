using furnitureManagement;
using FurnitureManagement.DTO;
using System.Collections.Generic;
using System.Data;

namespace FurnitureManagement.DAL
{
    public class CategoryRepo
    {
        private Connection data = Connection.Instance;

        public DataTable GetCategories()
        {
            string q = "SELECT CategoryID, CategoryName FROM Categories";
            return data.executeQuery(q);
        }
    }
}