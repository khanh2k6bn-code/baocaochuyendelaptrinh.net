using System.Data;
using Microsoft.Data.SqlClient;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class ThongKeDAL
    {
        private readonly DataProvider _db = new DataProvider();

        public DashboardKpiDTO GetDashboardKpi()
        {
            const string sql = @"
                SELECT
                    ISNULL((SELECT SUM(TongTien) FROM HoaDon WHERE CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE)), 0) AS DoanhThuHomNay,
                    (SELECT COUNT(1) FROM HoaDon WHERE CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE)) AS SoHoaDonHomNay,
                    (SELECT COUNT(1) FROM SanPham WHERE TrangThai = 1) AS TongSanPhamDangBan,
                    (SELECT COUNT(1) FROM LoHang WHERE SoLuongTon > 0 AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), HanSuDung) <= 30) AS SoLoCanHan";
            DataTable dt = _db.ExecuteQuery(sql);
            DataRow row = dt.Rows[0];
            return new DashboardKpiDTO
            {
                DoanhThuHomNay = Convert.ToDecimal(row["DoanhThuHomNay"]),
                SoHoaDonHomNay = Convert.ToInt32(row["SoHoaDonHomNay"]),
                TongSanPhamDangBan = Convert.ToInt32(row["TongSanPhamDangBan"]),
                SoLoCanHan = Convert.ToInt32(row["SoLoCanHan"])
            };
        }

        public (decimal TongDoanhThu, int SoHoaDon) GetSummaryByRange(DateTime tuNgay, DateTime denNgay)
        {
            const string sql = @"
                SELECT ISNULL(SUM(TongTien), 0) AS TongDoanhThu, COUNT(1) AS SoHoaDon
                FROM HoaDon
                WHERE NgayLap >= @TuNgay AND NgayLap < @DenNgay";
            DataTable dt = _db.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1))
            });
            DataRow row = dt.Rows[0];
            return (Convert.ToDecimal(row["TongDoanhThu"]), Convert.ToInt32(row["SoHoaDon"]));
        }

        public List<DoanhThuNhomDTO> GetDoanhThuTheoNhom(DateTime tuNgay, DateTime denNgay)
        {
            const string sql = @"
                SELECT lsp.TenLoai, ISNULL(SUM(ct.ThanhTien), 0) AS DoanhThu
                FROM LoaiSanPham lsp
                LEFT JOIN SanPham sp ON sp.MaLoai = lsp.MaLoai
                LEFT JOIN LoHang l ON l.MaSP = sp.MaSP
                LEFT JOIN ChiTietHoaDon ct ON ct.MaLo = l.MaLo
                LEFT JOIN HoaDon hd ON hd.MaHD = ct.MaHD AND hd.NgayLap >= @TuNgay AND hd.NgayLap < @DenNgay
                GROUP BY lsp.TenLoai
                ORDER BY DoanhThu DESC";
            DataTable dt = _db.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1))
            });
            var list = new List<DoanhThuNhomDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DoanhThuNhomDTO
                {
                    TenLoai = row["TenLoai"].ToString() ?? string.Empty,
                    DoanhThu = Convert.ToDecimal(row["DoanhThu"])
                });
            }
            return list;
        }

        public List<TopSanPhamDTO> GetTopSanPham(DateTime tuNgay, DateTime denNgay, int top = 5)
        {
            string sql = $@"
                SELECT TOP ({top}) sp.MaSP, sp.TenSP,
                       SUM(ct.SoLuong) AS SoLuongBan,
                       SUM(ct.ThanhTien) AS DoanhThu
                FROM ChiTietHoaDon ct
                INNER JOIN HoaDon hd ON ct.MaHD = hd.MaHD
                INNER JOIN LoHang l ON ct.MaLo = l.MaLo
                INNER JOIN SanPham sp ON l.MaSP = sp.MaSP
                WHERE hd.NgayLap >= @TuNgay AND hd.NgayLap < @DenNgay
                GROUP BY sp.MaSP, sp.TenSP
                ORDER BY DoanhThu DESC";
            DataTable dt = _db.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@TuNgay", tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date.AddDays(1))
            });
            var list = new List<TopSanPhamDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new TopSanPhamDTO
                {
                    MaSP = row["MaSP"].ToString() ?? string.Empty,
                    TenSP = row["TenSP"].ToString() ?? string.Empty,
                    SoLuongBan = Convert.ToInt32(row["SoLuongBan"]),
                    DoanhThu = Convert.ToDecimal(row["DoanhThu"])
                });
            }
            return list;
        }
    }
}
