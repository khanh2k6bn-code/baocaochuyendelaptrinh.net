using System.Data;
using Microsoft.Data.SqlClient;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class NhanVienDAL
    {
        private readonly DataProvider _db = new DataProvider();

        public List<NhanVienDTO> GetAll()
        {
            var list = new List<NhanVienDTO>();
            DataTable dt = _db.ExecuteQuery("SELECT MaNV, HoTen, ChucVu, DienThoai, Email, NgayVaoLam, TrangThai FROM NhanVien ORDER BY MaNV");
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new NhanVienDTO
                {
                    MaNV = row["MaNV"].ToString() ?? string.Empty,
                    HoTen = row["HoTen"].ToString() ?? string.Empty,
                    ChucVu = row["ChucVu"].ToString() ?? string.Empty,
                    DienThoai = row["DienThoai"].ToString() ?? string.Empty,
                    Email = row["Email"] == DBNull.Value ? null : row["Email"].ToString(),
                    NgayVaoLam = Convert.ToDateTime(row["NgayVaoLam"]),
                    TrangThai = Convert.ToBoolean(row["TrangThai"])
                });
            }
            return list;
        }

        public bool Insert(NhanVienDTO nv)
        {
            const string sql = @"
                INSERT INTO NhanVien (MaNV, HoTen, ChucVu, DienThoai, Email, NgayVaoLam, TrangThai)
                VALUES (@MaNV, @HoTen, @ChucVu, @DienThoai, @Email, @NgayVaoLam, @TrangThai)";
            return _db.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@ChucVu", nv.ChucVu),
                new SqlParameter("@DienThoai", nv.DienThoai),
                new SqlParameter("@Email", (object?)nv.Email ?? DBNull.Value),
                new SqlParameter("@NgayVaoLam", nv.NgayVaoLam),
                new SqlParameter("@TrangThai", nv.TrangThai)
            }) > 0;
        }

        public bool Update(NhanVienDTO nv)
        {
            const string sql = @"
                UPDATE NhanVien
                SET HoTen = @HoTen, ChucVu = @ChucVu, DienThoai = @DienThoai,
                    Email = @Email, TrangThai = @TrangThai
                WHERE MaNV = @MaNV";
            return _db.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@ChucVu", nv.ChucVu),
                new SqlParameter("@DienThoai", nv.DienThoai),
                new SqlParameter("@Email", (object?)nv.Email ?? DBNull.Value),
                new SqlParameter("@TrangThai", nv.TrangThai)
            }) > 0;
        }
    }
}
