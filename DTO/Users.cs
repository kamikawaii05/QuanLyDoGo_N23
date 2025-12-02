using System;

namespace FurnitureManagement.DTO
{
    public class Users
    {
        public int ID_An { get; set; }
        public string UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public byte[] PasswordHash { get; set; }
        public byte[] Salt { get; set; } 
        public string Phone { get; set; }
        public string Avatar { get; set; }
        public int RoleID { get; set; }
        public bool IsLocked { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLogin { get; set; } 
        public string RoleName { get; set; }
    }
}