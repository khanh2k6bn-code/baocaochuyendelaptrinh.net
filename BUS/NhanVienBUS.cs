using QLCuaHangSuaVinamilk.DAL;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.BUS
{
    public class NhanVienBUS
    {
        private readonly NhanVienDAL _dal = new NhanVienDAL();

        public List<NhanVienDTO> GetAll() => _dal.GetAll();

        public (bool Ok, string Message) Them(NhanVienDTO nv)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNV) || string.IsNullOrWhiteSpace(nv.HoTen))
                return (false, "Mã nhân viên và họ tên không được để trống!");
            return _dal.Insert(nv) ? (true, "Thêm nhân viên thành công!") : (false, "Thêm thất bại.");
        }

        public (bool Ok, string Message) Sua(NhanVienDTO nv)
        {
            if (string.IsNullOrWhiteSpace(nv.HoTen))
                return (false, "Họ tên không được để trống!");
            return _dal.Update(nv) ? (true, "Cập nhật nhân viên thành công!") : (false, "Cập nhật thất bại.");
        }
    }
}
