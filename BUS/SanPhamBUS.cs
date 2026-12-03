using QLCuaHangSuaVinamilk.DAL;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.BUS
{
    public class SanPhamBUS
    {
        private readonly SanPhamDAL _dal = new SanPhamDAL();

        public List<SanPhamDTO> GetAll(string? keyword = null, string? maLoai = null, bool onlyActive = false)
            => _dal.GetAll(keyword, maLoai, onlyActive);

        public (bool Ok, string Message) Them(SanPhamDTO sp)
        {
            var err = Validate(sp);
            if (err != null) return (false, err);
            if (_dal.Exists(sp.MaSP.Trim()))
                return (false, $"Mã sản phẩm '{sp.MaSP}' đã tồn tại!");
            sp.MaSP = sp.MaSP.Trim().ToUpperInvariant();
            return _dal.Insert(sp) ? (true, "Thêm sản phẩm sữa thành công!") : (false, "Thêm sản phẩm thất bại.");
        }

        public (bool Ok, string Message) Sua(SanPhamDTO sp)
        {
            var err = Validate(sp);
            if (err != null) return (false, err);
            return _dal.Update(sp) ? (true, "Cập nhật sản phẩm thành công!") : (false, "Cập nhật thất bại.");
        }

        public bool DoiTrangThai(string maSP, bool trangThai) => _dal.ToggleStatus(maSP, trangThai);

        private static string? Validate(SanPhamDTO sp)
        {
            if (string.IsNullOrWhiteSpace(sp.MaSP)) return "Vui lòng nhập mã sản phẩm!";
            if (string.IsNullOrWhiteSpace(sp.TenSP)) return "Vui lòng nhập tên sản phẩm sữa!";
            if (string.IsNullOrWhiteSpace(sp.MaLoai)) return "Vui lòng chọn nhóm sản phẩm!";
            if (string.IsNullOrWhiteSpace(sp.DungTich_KL)) return "Vui lòng nhập dung tích/khối lượng!";
            if (string.IsNullOrWhiteSpace(sp.DonViTinh)) return "Vui lòng nhập đơn vị tính!";
            if (sp.GiaBan <= 0) return "Giá bán niêm yết phải lớn hơn 0 VNĐ!";
            return null;
        }
    }
}
