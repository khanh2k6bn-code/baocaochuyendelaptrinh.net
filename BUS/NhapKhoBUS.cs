using QLCuaHangSuaVinamilk.DAL;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.BUS
{
    public class NhapKhoBUS
    {
        private readonly PhieuNhapDAL _phieuNhapDal = new PhieuNhapDAL();
        private readonly LoHangDAL _loHangDal = new LoHangDAL();

        public const int SoNgayHanToiThieu = 30;

        public List<PhieuNhapDTO> GetAllPhieuNhap() => _phieuNhapDal.GetAll();
        public List<ChiTietPhieuNhapDTO> GetChiTiet(string maPN) => _phieuNhapDal.GetDetails(maPN);
        public List<LoHangDTO> GetAllLoHang(string? maSP = null) => _loHangDal.GetAll(maSP);

        public (bool Ok, string Message, string? MaPN) LapPhieuNhap(string maNV, string maNCC, List<ChiTietPhieuNhapDTO> items)
        {
            if (string.IsNullOrWhiteSpace(maNCC))
                return (false, "Vui lòng chọn nhà cung cấp / tổng kho Vinamilk!", null);
            if (items == null || items.Count == 0)
                return (false, "Phiếu nhập phải có ít nhất một mặt hàng!", null);

            DateTime today = DateTime.Today;
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (string.IsNullOrWhiteSpace(item.MaSP))
                    return (false, $"Dòng {i + 1}: Chưa chọn sản phẩm sữa.", null);
                if (string.IsNullOrWhiteSpace(item.SoLoNSX))
                    return (false, $"Dòng {i + 1}: Vui lòng nhập số lô nhà sản xuất (SoLoNSX).", null);
                if (item.HanSuDung.Date <= item.NgaySanXuat.Date)
                    return (false, $"Dòng {i + 1} ({item.MaSP}): Hạn sử dụng phải lớn hơn ngày sản xuất!", null);
                if ((item.HanSuDung.Date - today).Days < SoNgayHanToiThieu)
                    return (false, $"Dòng {i + 1} ({item.MaSP}): Vi phạm chính sách nhập kho — Lô hàng có hạn sử dụng còn dưới {SoNgayHanToiThieu} ngày (còn {(item.HanSuDung.Date - today).Days} ngày)!", null);
                if (item.SoLuongNhap <= 0)
                    return (false, $"Dòng {i + 1} ({item.MaSP}): Số lượng nhập phải lớn hơn 0!", null);
                if (item.DonGiaNhap <= 0)
                    return (false, $"Dòng {i + 1} ({item.MaSP}): Đơn giá nhập phải lớn hơn 0!", null);
            }

            string maPN = $"PN{DateTime.Now:yyyyMMddHHmmss}";
            decimal tongTien = 0;
            for (int i = 0; i < items.Count; i++)
            {
                items[i].MaPN = maPN;
                items[i].MaLo = $"LO-{DateTime.Now:yyMMddHHmmss}-{i + 1:00}";
                tongTien += items[i].ThanhTien;
            }

            var pn = new PhieuNhapDTO
            {
                MaPN = maPN,
                NgayNhap = DateTime.Now,
                MaNV = maNV,
                MaNCC = maNCC,
                TongTienNhap = tongTien
            };

            _phieuNhapDal.InsertTransaction(pn, items);
            return (true, $"Lưu phiếu nhập kho {maPN} thành công! Tổng giá trị: {tongTien:N0} VNĐ.", maPN);
        }
    }
}
