using System;


namespace QLDG.DTO
{
    public sealed class CTHD
    {
        public string MaHD { get; set; } = string.Empty;
        public string MaSP { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public long DonGia { get; set; }
        public long ThanhTien => SoLuong * DonGia; 
    }
}
