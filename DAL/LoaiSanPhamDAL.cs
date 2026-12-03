using System.Data;
using Microsoft.Data.SqlClient;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class LoaiSanPhamDAL
    {
        private readonly DataProvider _db = new DataProvider();

        public List<LoaiSanPhamDTO> GetAll()
        {
            var list = new List<LoaiSanPhamDTO>();
            DataTable dt = _db.ExecuteQuery("SELECT MaLoai, TenLoai, MoTa FROM LoaiSanPham ORDER BY MaLoai");
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LoaiSanPhamDTO
                {
                    MaLoai = row["MaLoai"].ToString() ?? string.Empty,
                    TenLoai = row["TenLoai"].ToString() ?? string.Empty,
                    MoTa = row["MoTa"] == DBNull.Value ? null : row["MoTa"].ToString()
                });
            }
            return list;
        }

        public bool Insert(LoaiSanPhamDTO item)
        {
            const string sql = "INSERT INTO LoaiSanPham (MaLoai, TenLoai, MoTa) VALUES (@MaLoai, @TenLoai, @MoTa)";
            var prms = new[]
            {
                new SqlParameter("@MaLoai", item.MaLoai),
                new SqlParameter("@TenLoai", item.TenLoai),
                new SqlParameter("@MoTa", (object?)item.MoTa ?? DBNull.Value)
            };
            return _db.ExecuteNonQuery(sql, prms) > 0;
        }

        public bool Update(LoaiSanPhamDTO item)
        {
            const string sql = "UPDATE LoaiSanPham SET TenLoai = @TenLoai, MoTa = @MoTa WHERE MaLoai = @MaLoai";
            var prms = new[]
            {
                new SqlParameter("@MaLoai", item.MaLoai),
                new SqlParameter("@TenLoai", item.TenLoai),
                new SqlParameter("@MoTa", (object?)item.MoTa ?? DBNull.Value)
            };
            return _db.ExecuteNonQuery(sql, prms) > 0;
        }

        public bool Delete(string maLoai)
        {
            const string sql = "DELETE FROM LoaiSanPham WHERE MaLoai = @MaLoai";
            return _db.ExecuteNonQuery(sql, new[] { new SqlParameter("@MaLoai", maLoai) }) > 0;
        }
    }
}
