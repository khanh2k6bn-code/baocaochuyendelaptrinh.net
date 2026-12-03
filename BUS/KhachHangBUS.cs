using QLCuaHangSuaVinamilk.DAL;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.BUS
{
    public class KhachHangBUS
    {
        private readonly KhachHangDAL _dal = new KhachHangDAL();

        public List<KhachHangDTO> GetAll(string? keyword = null) => _dal.GetAll(keyword);
        public KhachHangDTO? TimTheoSDT(string sdt) => string.IsNullOrWhiteSpace(sdt) ? null : _dal.FindByPhone(sdt);

        public (bool Ok, string Message) Them(KhachHangDTO kh)
        {
            if (string.IsNullOrWhiteSpace(kh.HoTen) || string.IsNullOrWhiteSpace(kh.DienThoai))
                return (false, "Họ tên và số điện thoại khách hàng không được để trống!");
            if (_dal.FindByPhone(kh.DienThoai) != null)
                return (false, "Số điện thoại này đã đăng ký thành viên!");
            if (string.IsNullOrWhiteSpace(kh.MaKH))
                kh.MaKH = "KH" + DateTime.Now.ToString("yyMMddHHmmss");
            return _dal.Insert(kh) ? (true, "Thêm khách hàng thành công!") : (false, "Không thể thêm khách hàng.");
        }

        public (bool Ok, string Message) Sua(KhachHangDTO kh)
        {
            if (string.IsNullOrWhiteSpace(kh.HoTen) || string.IsNullOrWhiteSpace(kh.DienThoai))
                return (false, "Họ tên và số điện thoại không được để trống!");
            return _dal.Update(kh) ? (true, "Cập nhật khách hàng thành công!") : (false, "Cập nhật thất bại.");
        }
    }
}
