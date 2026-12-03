namespace QLCuaHangSuaVinamilk.DTO
{
    public class ChiTietPhieuNhapDTO
    {
        public string MaPN { get; set; } = string.Empty;
        public string MaLo { get; set; } = string.Empty;
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public string SoLoNSX { get; set; } = string.Empty;
        public DateTime NgaySanXuat { get; set; }
        public DateTime HanSuDung { get; set; }
        public int SoLuongNhap { get; set; }
        public decimal DonGiaNhap { get; set; }
        public decimal ThanhTien => SoLuongNhap * DonGiaNhap;
    }
}
