using System.Data;
using Microsoft.Data.SqlClient;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class NhaCungCapDAL
    {
        private readonly DataProvider _db = new DataProvider();

        public List<NhaCungCapDTO> GetAll()
        {
            var list = new List<NhaCungCapDTO>();
            DataTable dt = _db.ExecuteQuery("SELECT MaNCC, TenNCC, DienThoai, DiaChi FROM NhaCungCap ORDER BY MaNCC");
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new NhaCungCapDTO
                {
                    MaNCC = row["MaNCC"].ToString() ?? string.Empty,
                    TenNCC = row["TenNCC"].ToString() ?? string.Empty,
                    DienThoai = row["DienThoai"].ToString() ?? string.Empty,
                    DiaChi = row["DiaChi"] == DBNull.Value ? null : row["DiaChi"].ToString()
                });
            }
            return list;
        }

        public bool Insert(NhaCungCapDTO ncc)
        {
            const string sql = "INSERT INTO NhaCungCap (MaNCC, TenNCC, DienThoai, DiaChi) VALUES (@MaNCC, @TenNCC, @DienThoai, @DiaChi)";
            return _db.ExecuteNonQuery(sql, new[]
            {
                new SqlParameter("@MaNCC", ncc.MaNCC),
                new SqlParameter("@TenNCC", ncc.TenNCC),
                new SqlParameter("@DienThoai", ncc.DienThoai),
                new SqlParameter("@DiaChi", (object?)ncc.DiaChi ?? DBNull.Value)
            }) > 0;
        }
    }
}
