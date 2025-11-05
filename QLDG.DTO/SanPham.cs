using System;


namespace QLDG.DTO
{
    public sealed class SanPham
    {
        public int Id { get; set; }
        public string MaSP { get; set; } = string.Empty; 
        public string TenSP { get; set; } = string.Empty;
        public string MoTa { get; set; }
        public string HinhAnh { get; set; }
        public long GiaGoc { get; set; }
        public long GiaBan { get; set; }
        public int SoLuongTon { get; set; } = 0;
        public int SoLuongToiThieu { get; set; } = 5;
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
