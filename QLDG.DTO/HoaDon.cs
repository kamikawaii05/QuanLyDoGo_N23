using System;

namespace QLDG.DTO
{
    public sealed class HoaDon
    {
        public int Id { get; set; }
        public string MaHD { get; set; } = string.Empty;
        public string MaKH { get; set; } = string.Empty;
        public string MaNV { get; set; } = string.Empty;
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public long TongTien { get; set; } = 0;
        public long TienKhachDua { get; set; }
        public long TienThua { get; set; }
        public string GhiChu { get; set; }
    }
}
