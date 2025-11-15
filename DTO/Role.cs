using System;

namespace FurnitureManagement.DTO
{
    /// <summary>
    /// Lớp DTO này đại diện cho bảng 'Roles' 
    /// mà bảng 'Users' của bạn tham chiếu tới.
    /// </summary>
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