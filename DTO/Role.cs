using System;

namespace FurnitureManagement.DTO
{
    public class Role
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
    }
    public enum RoleEnum
    {
        Admin = 1,
        Staff = 2
    }
}