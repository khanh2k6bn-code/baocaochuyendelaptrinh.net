using System.Data;
using Microsoft.Data.SqlClient;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class SanPhamDAL
    {
        private readonly DataProvider _db = new DataProvider();

        public List<SanPhamDTO> GetAll(string? keyword = null, string? maLoai = null, bool onlyActive = false)
        {
            const string sql = @"
                SELECT sp.MaSP, sp.TenSP, sp.MaLoai, lsp.TenLoai, sp.DungTich_KL, sp.DonViTinh, sp.GiaBan, sp.TrangThai,
                       ISNULL((SELECT SUM(l.SoLuongTon) FROM LoHang l
                               WHERE l.MaSP = sp.MaSP AND l.SoLuongTon > 0 AND l.HanSuDung > CAST(GETDATE() AS DATE)), 0) AS TongTonKho,
                       (SELECT MIN(l.HanSuDung) FROM LoHang l
                        WHERE l.MaSP = sp.MaSP AND l.SoLuongTon > 0 AND l.HanSuDung > CAST(GETDATE() AS DATE)) AS HanSuDungGanNhat
                FROM SanPham sp
                INNER JOIN LoaiSanPham lsp ON sp.MaLoai = lsp.MaLoai
                WHERE (@Keyword IS NULL OR sp.MaSP LIKE @Keyword OR sp.TenSP LIKE @Keyword)
                  AND (@MaLoai IS NULL OR sp.MaLoai = @MaLoai)
                  AND (@OnlyActive = 0 OR sp.TrangThai = 1)
                ORDER BY sp.MaSP";

            var prms = new[]
            {
                new SqlParameter("@Keyword", string.IsNullOrWhiteSpace(keyword) ? DBNull.Value : $"%{keyword.Trim()}%"),
                new SqlParameter("@MaLoai", string.IsNullOrWhiteSpace(maLoai) ? DBNull.Value : maLoai.Trim()),
                new SqlParameter("@OnlyActive", onlyActive ? 1 : 0)
            };

            DataTable dt = _db.ExecuteQuery(sql, prms);
            var list = new List<SanPhamDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SanPhamDTO
                {
                    MaSP = row["MaSP"].ToString() ?? string.Empty,
                    TenSP = row["TenSP"].ToString() ?? string.Empty,
                    MaLoai = row["MaLoai"].ToString() ?? string.Empty,
                    TenLoai = row["TenLoai"].ToString() ?? string.Empty,
                    DungTich_KL = row["DungTich_KL"].ToString() ?? string.Empty,
                    DonViTinh = row["DonViTinh"].ToString() ?? string.Empty,
                    GiaBan = Convert.ToDecimal(row["GiaBan"]),
                    TrangThai = Convert.ToBoolean(row["TrangThai"]),
                    TongTonKho = Convert.ToInt32(row["TongTonKho"]),
                    HanSuDungGanNhat = row["HanSuDungGanNhat"] == DBNull.Value ? null : Convert.ToDateTime(row["HanSuDungGanNhat"])
                });
            }
            return list;
        }

        public bool Exists(string maSP)
        {
            object? res = _db.ExecuteScalar("SELECT COUNT(1) FROM SanPham WHERE MaSP = @MaSP",
                new[] { new SqlParameter("@MaSP", maSP) });
            return Convert.ToInt32(res) > 0;
        }

        public bool Insert(SanPhamDTO sp)
        {
            const string sql = @"
                INSERT INTO SanPham (MaSP, TenSP, MaLoai, DungTich_KL, DonViTinh, GiaBan, TrangThai)
                VALUES (@MaSP, @TenSP, @MaLoai, @DungTich_KL, @DonViTinh, @GiaBan, @TrangThai)";
            var prms = new[]
            {
                new SqlParameter("@MaSP", sp.MaSP),
                new SqlParameter("@TenSP", sp.TenSP),
                new SqlParameter("@MaLoai", sp.MaLoai),
                new SqlParameter("@DungTich_KL", sp.DungTich_KL),
                new SqlParameter("@DonViTinh", sp.DonViTinh),
                new SqlParameter("@GiaBan", sp.GiaBan),
                new SqlParameter("@TrangThai", sp.TrangThai)
            };
            return _db.ExecuteNonQuery(sql, prms) > 0;
        }

        public bool Update(SanPhamDTO sp)
        {
            const string sql = @"
                UPDATE SanPham
                SET TenSP = @TenSP, MaLoai = @MaLoai, DungTich_KL = @DungTich_KL,
                    DonViTinh = @DonViTinh, GiaBan = @GiaBan, TrangThai = @TrangThai
                WHERE MaSP = @MaSP";
            var prms = new[]
            {
                new SqlParameter("@MaSP", sp.MaSP),
                new SqlParameter("@TenSP", sp.TenSP),
                new SqlParameter("@MaLoai", sp.MaLoai),
                new SqlParameter("@DungTich_KL", sp.DungTich_KL),
                new SqlParameter("@DonViTinh", sp.DonViTinh),
                new SqlParameter("@GiaBan", sp.GiaBan),
                new SqlParameter("@TrangThai", sp.TrangThai)
            };
            return _db.ExecuteNonQuery(sql, prms) > 0;
        }

        public bool ToggleStatus(string maSP, bool trangThai)
        {
            const string sql = "UPDATE SanPham SET TrangThai = @TrangThai WHERE MaSP = @MaSP";
            return _db.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@MaSP", maSP),
                new SqlParameter("@TrangThai", trangThai)
            }) > 0;
        }
    }
}
