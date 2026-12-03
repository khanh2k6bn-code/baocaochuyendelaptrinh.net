using System.Data;
using Microsoft.Data.SqlClient;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class TaiKhoanDAL
    {
        private readonly DataProvider _db = new DataProvider();

        public TaiKhoanDTO? Login(string tenDangNhap, string matKhauHash)
        {
            const string sql = @"
                SELECT tk.TenDangNhap, tk.MatKhauHash, tk.Quyen, tk.MaNV, tk.TrangThai,
                       nv.HoTen AS HoTenNV, nv.ChucVu AS ChucVuNV
                FROM TaiKhoan tk
                INNER JOIN NhanVien nv ON tk.MaNV = nv.MaNV
                WHERE tk.TenDangNhap = @User AND tk.MatKhauHash = @Hash
                  AND tk.TrangThai = 1 AND nv.TrangThai = 1";
            DataTable dt = _db.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@User", tenDangNhap),
                new SqlParameter("@Hash", matKhauHash)
            });
            if (dt.Rows.Count == 0) return null;
            DataRow row = dt.Rows[0];
            return new TaiKhoanDTO
            {
                TenDangNhap = row["TenDangNhap"].ToString() ?? string.Empty,
                MatKhauHash = row["MatKhauHash"].ToString() ?? string.Empty,
                Quyen = row["Quyen"].ToString() ?? string.Empty,
                MaNV = row["MaNV"].ToString() ?? string.Empty,
                HoTenNV = row["HoTenNV"].ToString() ?? string.Empty,
                ChucVuNV = row["ChucVuNV"].ToString() ?? string.Empty,
                TrangThai = Convert.ToBoolean(row["TrangThai"])
            };
        }

        public List<TaiKhoanDTO> GetAll()
        {
            const string sql = @"
                SELECT tk.TenDangNhap, tk.MatKhauHash, tk.Quyen, tk.MaNV, tk.TrangThai,
                       nv.HoTen AS HoTenNV, nv.ChucVu AS ChucVuNV
                FROM TaiKhoan tk
                INNER JOIN NhanVien nv ON tk.MaNV = nv.MaNV
                ORDER BY tk.TenDangNhap";
            DataTable dt = _db.ExecuteQuery(sql);
            var list = new List<TaiKhoanDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TaiKhoanDTO
                {
                    TenDangNhap = row["TenDangNhap"].ToString() ?? string.Empty,
                    MatKhauHash = row["MatKhauHash"].ToString() ?? string.Empty,
                    Quyen = row["Quyen"].ToString() ?? string.Empty,
                    MaNV = row["MaNV"].ToString() ?? string.Empty,
                    HoTenNV = row["HoTenNV"].ToString() ?? string.Empty,
                    ChucVuNV = row["ChucVuNV"].ToString() ?? string.Empty,
                    TrangThai = Convert.ToBoolean(row["TrangThai"])
                });
            }
            return list;
        }

        public bool Insert(TaiKhoanDTO tk)
        {
            const string sql = @"
                INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, Quyen, MaNV, TrangThai)
                VALUES (@User, @Hash, @Quyen, @MaNV, @TrangThai)";
            return _db.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@User", tk.TenDangNhap),
                new SqlParameter("@Hash", tk.MatKhauHash),
                new SqlParameter("@Quyen", tk.Quyen),
                new SqlParameter("@MaNV", tk.MaNV),
                new SqlParameter("@TrangThai", tk.TrangThai)
            }) > 0;
        }

        public bool UpdatePassword(string tenDangNhap, string newHash)
        {
            const string sql = "UPDATE TaiKhoan SET MatKhauHash = @Hash WHERE TenDangNhap = @User";
            return _db.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@User", tenDangNhap),
                new SqlParameter("@Hash", newHash)
            }) > 0;
        }

        public bool SetStatus(string tenDangNhap, bool active)
        {
            const string sql = "UPDATE TaiKhoan SET TrangThai = @TrangThai WHERE TenDangNhap = @User";
            return _db.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@User", tenDangNhap),
                new SqlParameter("@TrangThai", active)
            }) > 0;
        }
    }
}
