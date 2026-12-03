using System.Data;
using Microsoft.Data.SqlClient;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class KhachHangDAL
    {
        private readonly DataProvider _db = new DataProvider();

        public List<KhachHangDTO> GetAll(string? keyword = null)
        {
            const string sql = @"
                SELECT MaKH, HoTen, DienThoai, DiaChi, DiemTichLuy
                FROM KhachHang
                WHERE (@Keyword IS NULL OR HoTen LIKE @Keyword OR DienThoai LIKE @Keyword OR MaKH LIKE @Keyword)
                ORDER BY DiemTichLuy DESC";
            DataTable dt = _db.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@Keyword", string.IsNullOrWhiteSpace(keyword) ? DBNull.Value : $"%{keyword.Trim()}%")
            });
            var list = new List<KhachHangDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapRow(row));
            }
            return list;
        }

        public KhachHangDTO? FindByPhone(string dienThoai)
        {
            const string sql = "SELECT MaKH, HoTen, DienThoai, DiaChi, DiemTichLuy FROM KhachHang WHERE DienThoai = @SDT";
            DataTable dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@SDT", dienThoai.Trim()) });
            return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
        }

        public bool Insert(KhachHangDTO kh)
        {
            const string sql = @"
                INSERT INTO KhachHang (MaKH, HoTen, DienThoai, DiaChi, DiemTichLuy)
                VALUES (@MaKH, @HoTen, @DienThoai, @DiaChi, @Diem)";
            return _db.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@MaKH", kh.MaKH),
                new SqlParameter("@HoTen", kh.HoTen),
                new SqlParameter("@DienThoai", kh.DienThoai),
                new SqlParameter("@DiaChi", (object?)kh.DiaChi ?? DBNull.Value),
                new SqlParameter("@Diem", kh.DiemTichLuy)
            }) > 0;
        }

        public bool Update(KhachHangDTO kh)
        {
            const string sql = @"
                UPDATE KhachHang
                SET HoTen = @HoTen, DienThoai = @DienThoai, DiaChi = @DiaChi, DiemTichLuy = @Diem
                WHERE MaKH = @MaKH";
            return _db.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@MaKH", kh.MaKH),
                new SqlParameter("@HoTen", kh.HoTen),
                new SqlParameter("@DienThoai", kh.DienThoai),
                new SqlParameter("@DiaChi", (object?)kh.DiaChi ?? DBNull.Value),
                new SqlParameter("@Diem", kh.DiemTichLuy)
            }) > 0;
        }

        private static KhachHangDTO MapRow(DataRow row) => new KhachHangDTO
        {
            MaKH = row["MaKH"].ToString() ?? string.Empty,
            HoTen = row["HoTen"].ToString() ?? string.Empty,
            DienThoai = row["DienThoai"].ToString() ?? string.Empty,
            DiaChi = row["DiaChi"] == DBNull.Value ? null : row["DiaChi"].ToString(),
            DiemTichLuy = Convert.ToInt32(row["DiemTichLuy"])
        };
    }
}
