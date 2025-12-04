using System.Data;
using FurnitureManagement.DAL;

namespace BLL
{
    public class RoleService
    {
        private RoleRepo _repo = new RoleRepo();

        public DataTable GetRole()
        {
            return _repo.getRole();
        }
    }
}