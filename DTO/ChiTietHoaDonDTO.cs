namespace QLCuaHangSuaVinamilk.DTO
{
    public class ChiTietHoaDonDTO
    {
        public string MaHD { get; set; } = string.Empty;
        public string MaLo { get; set; } = string.Empty;
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public string SoLoNSX { get; set; } = string.Empty;
        public DateTime HanSuDung { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaBan { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public class GioHangItemDTO
    {
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public string DonViTinh { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public decimal DonGiaBan { get; set; }
        public decimal ThanhTien => SoLuong * DonGiaBan;
    }

    public class DoanhThuNhomDTO
    {
        public string TenLoai { get; set; } = string.Empty;
        public decimal DoanhThu { get; set; }
    }

    public class TopSanPhamDTO
    {
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public int SoLuongBan { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class DashboardKpiDTO
    {
        public decimal DoanhThuHomNay { get; set; }
        public int SoHoaDonHomNay { get; set; }
        public int TongSanPhamDangBan { get; set; }
        public int SoLoCanHan { get; set; }
    }
}
