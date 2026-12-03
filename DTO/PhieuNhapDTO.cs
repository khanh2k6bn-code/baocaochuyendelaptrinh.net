namespace QLCuaHangSuaVinamilk.DTO
{
    public class PhieuNhapDTO
    {
        public string MaPN { get; set; } = string.Empty;
        public DateTime NgayNhap { get; set; } = DateTime.Now;
        public string MaNV { get; set; } = string.Empty;
        public string TenNV { get; set; } = string.Empty;
        public string MaNCC { get; set; } = string.Empty;
        public string TenNCC { get; set; } = string.Empty;
        public decimal TongTienNhap { get; set; }
    }
}
