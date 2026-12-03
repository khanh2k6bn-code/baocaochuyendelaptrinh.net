using QLCuaHangSuaVinamilk.DAL;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.BUS
{
    public class BanHangBUS
    {
        private readonly LoHangDAL _loHangDal = new LoHangDAL();
        private readonly HoaDonDAL _hoaDonDal = new HoaDonDAL();
        private readonly KhachHangDAL _khachHangDal = new KhachHangDAL();

        public const decimal GiaTriMotDiem = 1000m;     // 1 điểm = 1.000 VNĐ
        public const decimal MucTichMotDiem = 10000m;    // 10.000 VNĐ = 1 điểm

        public List<HoaDonDTO> GetRecentHoaDon(int top = 20) => _hoaDonDal.GetRecent(top);
        public List<ChiTietHoaDonDTO> GetChiTietHoaDon(string maHD) => _hoaDonDal.GetDetails(maHD);

        // Thanh toán & tự động phân bổ xuất kho theo nguyên tắc FEFO (First Expired, First Out)
        public (bool Ok, string Message, HoaDonDTO? HoaDon, List<ChiTietHoaDonDTO> ChiTiets) ThanhToanFEFO(
            string maNV,
            string tenNV,
            string? sdtKhachHang,
            int diemMuonDung,
            List<GioHangItemDTO> gioHang)
        {
            var chiTiets = new List<ChiTietHoaDonDTO>();
            if (gioHang == null || gioHang.Count == 0)
                return (false, "Giỏ hàng đang trống, vui lòng chọn sản phẩm sữa!", null, chiTiets);

            string maHD = $"HD{DateTime.Now:yyyyMMddHHmmss}";
            decimal tamTinh = 0;

            // Bước 1: Duyệt từng sản phẩm và phân bổ qua các lô còn hạn theo thứ tự HSD tăng dần (FEFO)
            foreach (var item in gioHang)
            {
                if (item.SoLuong <= 0)
                    return (false, $"Số lượng sản phẩm '{item.TenSP}' phải lớn hơn 0!", null, chiTiets);

                List<LoHangDTO> loFefo = _loHangDal.LayLoHangFEFO(item.MaSP);
                int tongTon = loFefo.Sum(x => x.SoLuongTon);
                if (tongTon < item.SoLuong)
                    return (false, $"Sản phẩm '{item.TenSP}' không đủ tồn kho còn hạn! (Cần: {item.SoLuong}, Hiện còn: {tongTon})", null, chiTiets);

                int conCanTru = item.SoLuong;
                foreach (var lo in loFefo)
                {
                    if (conCanTru <= 0) break;
                    int layTuLo = Math.Min(lo.SoLuongTon, conCanTru);
                    decimal thanhTien = layTuLo * item.DonGiaBan;

                    chiTiets.Add(new ChiTietHoaDonDTO
                    {
                        MaHD = maHD,
                        MaLo = lo.MaLo,
                        MaSP = item.MaSP,
                        TenSP = item.TenSP,
                        SoLoNSX = lo.SoLoNSX,
                        HanSuDung = lo.HanSuDung,
                        SoLuong = layTuLo,
                        DonGiaBan = item.DonGiaBan,
                        ThanhTien = thanhTien
                    });

                    tamTinh += thanhTien;
                    conCanTru -= layTuLo;
                }
            }

            // Bước 2: Xử lý khách hàng thành viên, quy đổi điểm giảm giá & điểm cộng mới
            KhachHangDTO? kh = null;
            int diemThucDung = 0;
            if (!string.IsNullOrWhiteSpace(sdtKhachHang))
            {
                kh = _khachHangDal.FindByPhone(sdtKhachHang.Trim());
                if (kh == null)
                    return (false, $"Không tìm thấy khách hàng thành viên có SĐT '{sdtKhachHang}'!", null, chiTiets);
                if (diemMuonDung < 0)
                    return (false, "Số điểm sử dụng không hợp lệ!", null, chiTiets);
                if (diemMuonDung > kh.DiemTichLuy)
                    return (false, $"Khách hàng chỉ có {kh.DiemTichLuy} điểm, không đủ để dùng {diemMuonDung} điểm!", null, chiTiets);
                diemThucDung = diemMuonDung;
            }

            decimal giamGia = Math.Min(diemThucDung * GiaTriMotDiem, tamTinh);
            diemThucDung = (int)(giamGia / GiaTriMotDiem);
            decimal tongThanhToan = tamTinh - giamGia;
            int diemCongThem = kh != null ? (int)Math.Floor(tongThanhToan / MucTichMotDiem) : 0;

            var hd = new HoaDonDTO
            {
                MaHD = maHD,
                NgayLap = DateTime.Now,
                MaNV = maNV,
                TenNV = tenNV,
                MaKH = kh?.MaKH,
                TenKH = kh?.HoTen ?? "Khách lẻ",
                GiamGia = giamGia,
                TongTien = tongThanhToan
            };

            // Bước 3: Lưu hóa đơn & chi tiết trong Transaction (Trigger SQL Server tự trừ tồn kho)
            _hoaDonDal.InsertTransaction(hd, chiTiets, diemThucDung, diemCongThem);

            string msg = $"Thanh toán thành công hóa đơn {maHD} — Tổng tiền: {tongThanhToan:N0} VNĐ.";
            if (kh != null)
                msg += $" (Đã cộng {diemCongThem} điểm cho KH {kh.HoTen})";

            return (true, msg, hd, chiTiets);
        }
    }
}
