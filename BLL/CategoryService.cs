using System.Data;
using FurnitureManagement.DAL;

namespace BLL
{
    public class CategoryService
    {
        private CategoryRepo _repo = new CategoryRepo();

        public DataTable GetAllCategories()
        {
            return _repo.GetCategories();
        }
    }
}