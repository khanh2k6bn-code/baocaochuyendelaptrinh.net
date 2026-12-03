using System.Data;
using Microsoft.Data.SqlClient;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class LoHangDAL
    {
        private readonly DataProvider _db = new DataProvider();

        public List<LoHangDTO> GetAll(string? maSP = null)
        {
            const string sql = @"
                SELECT l.MaLo, l.MaSP, sp.TenSP, l.SoLoNSX, l.NgaySanXuat, l.HanSuDung, l.SoLuongTon
                FROM LoHang l
                INNER JOIN SanPham sp ON l.MaSP = sp.MaSP
                WHERE (@MaSP IS NULL OR l.MaSP = @MaSP)
                ORDER BY l.HanSuDung ASC";
            DataTable dt = _db.ExecuteQuery(sql, new[]
            {
                new SqlParameter("@MaSP", string.IsNullOrWhiteSpace(maSP) ? DBNull.Value : maSP)
            });
            return MapList(dt);
        }

        // Gọi Stored Procedure SP_LayLoHangFEFO sắp xếp theo HanSuDung tăng dần
        public List<LoHangDTO> LayLoHangFEFO(string maSP)
        {
            DataTable dt = _db.ExecuteQuery(
                "SP_LayLoHangFEFO",
                new[] { new SqlParameter("@MaSP", maSP) },
                CommandType.StoredProcedure);

            var list = new List<LoHangDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LoHangDTO
                {
                    MaLo = row["MaLo"].ToString() ?? string.Empty,
                    MaSP = maSP,
                    SoLoNSX = row["SoLoNSX"].ToString() ?? string.Empty,
                    HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                    SoLuongTon = Convert.ToInt32(row["SoLuongTon"])
                });
            }
            return list;
        }

        // Gọi Stored Procedure SP_CanhBaoLoCanHan lấy các lô còn hạn <= soNgayCanhBao
        public List<LoHangDTO> CanhBaoLoCanHan(int soNgayCanhBao = 30)
        {
            DataTable dt = _db.ExecuteQuery(
                "SP_CanhBaoLoCanHan",
                new[] { new SqlParameter("@SoNgayCanhBao", soNgayCanhBao) },
                CommandType.StoredProcedure);

            var list = new List<LoHangDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LoHangDTO
                {
                    MaLo = row["MaLo"].ToString() ?? string.Empty,
                    TenSP = row["TenSP"].ToString() ?? string.Empty,
                    SoLoNSX = row["SoLoNSX"].ToString() ?? string.Empty,
                    HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                    SoLuongTon = Convert.ToInt32(row["SoLuongTon"])
                });
            }
            return list;
        }

        private static List<LoHangDTO> MapList(DataTable dt)
        {
            var list = new List<LoHangDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LoHangDTO
                {
                    MaLo = row["MaLo"].ToString() ?? string.Empty,
                    MaSP = row["MaSP"].ToString() ?? string.Empty,
                    TenSP = row["TenSP"].ToString() ?? string.Empty,
                    SoLoNSX = row["SoLoNSX"].ToString() ?? string.Empty,
                    NgaySanXuat = Convert.ToDateTime(row["NgaySanXuat"]),
                    HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                    SoLuongTon = Convert.ToInt32(row["SoLuongTon"])
                });
            }
            return list;
        }
    }
}
