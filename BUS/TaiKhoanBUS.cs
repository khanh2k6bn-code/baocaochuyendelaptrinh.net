using System.Security.Cryptography;
using System.Text;
using QLCuaHangSuaVinamilk.DAL;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL _dal = new TaiKhoanDAL();

        public static string ComputeSha256(string raw)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public TaiKhoanDTO? DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
                return null;
            return _dal.Login(tenDangNhap.Trim(), ComputeSha256(matKhau));
        }

        public List<TaiKhoanDTO> GetAll() => _dal.GetAll();

        public (bool Ok, string Message) TaoTaiKhoan(string tenDangNhap, string matKhau, string quyen, string maNV)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(matKhau))
                return (false, "Tên đăng nhập và mật khẩu không được để trống!");
            if (matKhau.Length < 6)
                return (false, "Mật khẩu tối thiểu 6 ký tự!");
            var tk = new TaiKhoanDTO
            {
                TenDangNhap = tenDangNhap.Trim(),
                MatKhauHash = ComputeSha256(matKhau),
                Quyen = quyen,
                MaNV = maNV,
                TrangThai = true
            };
            bool ok = _dal.Insert(tk);
            return ok ? (true, "Tạo tài khoản thành công!") : (false, "Không thể tạo tài khoản.");
        }

        public (bool Ok, string Message) DoiMatKhau(string tenDangNhap, string matKhauCu, string matKhauMoi)
        {
            if (matKhauMoi.Length < 6)
                return (false, "Mật khẩu mới tối thiểu 6 ký tự!");
            var user = _dal.Login(tenDangNhap, ComputeSha256(matKhauCu));
            if (user == null)
                return (false, "Mật khẩu hiện tại không chính xác!");
            bool ok = _dal.UpdatePassword(tenDangNhap, ComputeSha256(matKhauMoi));
            return ok ? (true, "Đổi mật khẩu thành công!") : (false, "Không thể cập nhật mật khẩu.");
        }

        public bool KhoaHoacMo(string tenDangNhap, bool active) => _dal.SetStatus(tenDangNhap, active);
    }
}
