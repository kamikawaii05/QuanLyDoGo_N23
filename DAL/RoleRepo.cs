using furnitureManagement;
using System.Data;

namespace FurnitureManagement.DAL
{
    public class RoleRepo
    {
        private Connection data = Connection.Instance;

        public DataTable getRole()
        {
            string q = "SELECT RoleID, RoleName FROM Roles";
            return data.executeQuery(q);
        }
    }
}