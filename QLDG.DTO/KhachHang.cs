using System;

namespace QLDG.DTO
{
    public sealed class KhachHang
    {
        public int Id { get; set; }
        public string MaKH { get; set; } = string.Empty; 
        public string HoTen { get; set; } = string.Empty;
        public string Sdt { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
