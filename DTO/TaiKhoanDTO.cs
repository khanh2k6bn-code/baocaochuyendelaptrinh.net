namespace QLCuaHangSuaVinamilk.DTO
{
    public class TaiKhoanDTO
    {
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhauHash { get; set; } = string.Empty;
        public string Quyen { get; set; } = string.Empty; // Admin | BanHang | Kho
        public string MaNV { get; set; } = string.Empty;
        public string HoTenNV { get; set; } = string.Empty;
        public string ChucVuNV { get; set; } = string.Empty;
        public bool TrangThai { get; set; } = true;
    }
}
