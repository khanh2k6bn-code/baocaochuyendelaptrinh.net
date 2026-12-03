namespace QLCuaHangSuaVinamilk.DTO
{
    public class HoaDonDTO
    {
        public string MaHD { get; set; } = string.Empty;
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public string MaNV { get; set; } = string.Empty;
        public string TenNV { get; set; } = string.Empty;
        public string? MaKH { get; set; }
        public string TenKH { get; set; } = "Khách lẻ";
        public decimal GiamGia { get; set; }
        public decimal TongTien { get; set; }
    }
}
