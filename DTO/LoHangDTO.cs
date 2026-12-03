namespace QLCuaHangSuaVinamilk.DTO
{
    public class LoHangDTO
    {
        public string MaLo { get; set; } = string.Empty;
        public string MaSP { get; set; } = string.Empty;
        public string TenSP { get; set; } = string.Empty;
        public string SoLoNSX { get; set; } = string.Empty;
        public DateTime NgaySanXuat { get; set; }
        public DateTime HanSuDung { get; set; }
        public int SoLuongTon { get; set; }
        public int SoNgayConLai => (HanSuDung.Date - DateTime.Today).Days;
    }
}
