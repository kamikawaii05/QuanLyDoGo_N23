using System;

namespace QLDG.DTO
{
    public sealed class NguoiDung
    {
        public int Id { get; set; } 
        public string MaND { get; set; } = string.Empty; 
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public byte[] MatKhau { get; set; } = Array.Empty<byte>(); 
        public string Sdt { get; set; }
        public string AnhDaiDien { get; set; }
        public int MaVaiTro { get; set; }
        public bool TrangThaiKhoa { get; set; } = false; // false: không khóa
        public bool TrangThaiHoatDong { get; set; } = false; // false: online
    }
}
