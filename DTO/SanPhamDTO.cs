namespace QLCuaHangSuaVinamilk.DTO
{
    public class SanPhamDTO
    {
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public string MaLoai { get; set; } = string.Empty;
        public string TenLoai { get; set; } = string.Empty;
        public string DungTich_KL { get; set; } = string.Empty;
        public string DonViTinh { get; set; } = string.Empty;
        public decimal GiaBan { get; set; }
        public bool TrangThai { get; set; } = true;

        // Thuộc tính mở rộng dùng hiển thị tồn kho khả dụng & hạn dùng lô FEFO
        public int TongTonKho { get; set; }
        public DateTime? HanSuDungGanNhat { get; set; }
    }
}
