namespace QLCuaHangSuaVinamilk.DTO
{
    public class NhanVienDTO
    {
        public string MaNV { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string ChucVu { get; set; } = string.Empty;
        public string DienThoai { get; set; } = string.Empty;
        public string? Email { get; set; }
        public DateTime NgayVaoLam { get; set; } = DateTime.Today;
        public bool TrangThai { get; set; } = true;
    }
}
