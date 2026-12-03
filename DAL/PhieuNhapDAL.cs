using System.Data;
using Microsoft.Data.SqlClient;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class PhieuNhapDAL
    {
        private readonly DataProvider _db = new DataProvider();

        public List<PhieuNhapDTO> GetAll()
        {
            const string sql = @"
                SELECT pn.MaPN, pn.NgayNhap, pn.MaNV, nv.HoTen AS TenNV,
                       pn.MaNCC, ncc.TenNCC, pn.TongTienNhap
                FROM PhieuNhap pn
                INNER JOIN NhanVien nv ON pn.MaNV = nv.MaNV
                INNER JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
                ORDER BY pn.NgayNhap DESC";
            DataTable dt = _db.ExecuteQuery(sql);
            var list = new List<PhieuNhapDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new PhieuNhapDTO
                {
                    MaPN = row["MaPN"].ToString() ?? string.Empty,
                    NgayNhap = Convert.ToDateTime(row["NgayNhap"]),
                    MaNV = row["MaNV"].ToString() ?? string.Empty,
                    TenNV = row["TenNV"].ToString() ?? string.Empty,
                    MaNCC = row["MaNCC"].ToString() ?? string.Empty,
                    TenNCC = row["TenNCC"].ToString() ?? string.Empty,
                    TongTienNhap = Convert.ToDecimal(row["TongTienNhap"])
                });
            }
            return list;
        }

        public List<ChiTietPhieuNhapDTO> GetDetails(string maPN)
        {
            const string sql = @"
                SELECT ct.MaPN, ct.MaLo, l.MaSP, sp.TenSP, l.SoLoNSX,
                       l.NgaySanXuat, l.HanSuDung, ct.SoLuongNhap, ct.DonGiaNhap
                FROM ChiTietPhieuNhap ct
                INNER JOIN LoHang l ON ct.MaLo = l.MaLo
                INNER JOIN SanPham sp ON l.MaSP = sp.MaSP
                WHERE ct.MaPN = @MaPN";
            DataTable dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@MaPN", maPN) });
            var list = new List<ChiTietPhieuNhapDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ChiTietPhieuNhapDTO
                {
                    MaPN = row["MaPN"].ToString() ?? string.Empty,
                    MaLo = row["MaLo"].ToString() ?? string.Empty,
                    MaSP = row["MaSP"].ToString() ?? string.Empty,
                    TenSP = row["TenSP"].ToString() ?? string.Empty,
                    SoLoNSX = row["SoLoNSX"].ToString() ?? string.Empty,
                    NgaySanXuat = Convert.ToDateTime(row["NgaySanXuat"]),
                    HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                    SoLuongNhap = Convert.ToInt32(row["SoLuongNhap"]),
                    DonGiaNhap = Convert.ToDecimal(row["DonGiaNhap"])
                });
            }
            return list;
        }

        public void InsertTransaction(PhieuNhapDTO phieuNhap, List<ChiTietPhieuNhapDTO> details)
        {
            using SqlConnection conn = _db.CreateConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                using (SqlCommand cmdPn = new SqlCommand(@"
                    INSERT INTO PhieuNhap (MaPN, NgayNhap, MaNV, MaNCC, TongTienNhap)
                    VALUES (@MaPN, @NgayNhap, @MaNV, @MaNCC, @TongTienNhap)", conn, tx))
                {
                    cmdPn.Parameters.AddWithValue("@MaPN", phieuNhap.MaPN);
                    cmdPn.Parameters.AddWithValue("@NgayNhap", phieuNhap.NgayNhap);
                    cmdPn.Parameters.AddWithValue("@MaNV", phieuNhap.MaNV);
                    cmdPn.Parameters.AddWithValue("@MaNCC", phieuNhap.MaNCC);
                    cmdPn.Parameters.AddWithValue("@TongTienNhap", phieuNhap.TongTienNhap);
                    cmdPn.ExecuteNonQuery();
                }

                foreach (var item in details)
                {
                    using (SqlCommand cmdLo = new SqlCommand(@"
                        INSERT INTO LoHang (MaLo, MaSP, SoLoNSX, NgaySanXuat, HanSuDung, SoLuongTon)
                        VALUES (@MaLo, @MaSP, @SoLoNSX, @NgaySanXuat, @HanSuDung, @SoLuongTon)", conn, tx))
                    {
                        cmdLo.Parameters.AddWithValue("@MaLo", item.MaLo);
                        cmdLo.Parameters.AddWithValue("@MaSP", item.MaSP);
                        cmdLo.Parameters.AddWithValue("@SoLoNSX", item.SoLoNSX);
                        cmdLo.Parameters.AddWithValue("@NgaySanXuat", item.NgaySanXuat.Date);
                        cmdLo.Parameters.AddWithValue("@HanSuDung", item.HanSuDung.Date);
                        cmdLo.Parameters.AddWithValue("@SoLuongTon", item.SoLuongNhap);
                        cmdLo.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdCt = new SqlCommand(@"
                        INSERT INTO ChiTietPhieuNhap (MaPN, MaLo, SoLuongNhap, DonGiaNhap)
                        VALUES (@MaPN, @MaLo, @SoLuongNhap, @DonGiaNhap)", conn, tx))
                    {
                        cmdCt.Parameters.AddWithValue("@MaPN", phieuNhap.MaPN);
                        cmdCt.Parameters.AddWithValue("@MaLo", item.MaLo);
                        cmdCt.Parameters.AddWithValue("@SoLuongNhap", item.SoLuongNhap);
                        cmdCt.Parameters.AddWithValue("@DonGiaNhap", item.DonGiaNhap);
                        cmdCt.ExecuteNonQuery();
                    }
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
