using System.Data;
using Microsoft.Data.SqlClient;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.DAL
{
    public class HoaDonDAL
    {
        private readonly DataProvider _db = new DataProvider();

        public List<HoaDonDTO> GetRecent(int top = 15)
        {
            string sql = $@"
                SELECT TOP ({top}) hd.MaHD, hd.NgayLap, hd.MaNV, nv.HoTen AS TenNV,
                       hd.MaKH, ISNULL(kh.HoTen, N'Khách lẻ') AS TenKH, hd.GiamGia, hd.TongTien
                FROM HoaDon hd
                INNER JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                ORDER BY hd.NgayLap DESC";
            DataTable dt = _db.ExecuteQuery(sql);
            var list = new List<HoaDonDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new HoaDonDTO
                {
                    MaHD = row["MaHD"].ToString() ?? string.Empty,
                    NgayLap = Convert.ToDateTime(row["NgayLap"]),
                    MaNV = row["MaNV"].ToString() ?? string.Empty,
                    TenNV = row["TenNV"].ToString() ?? string.Empty,
                    MaKH = row["MaKH"] == DBNull.Value ? null : row["MaKH"].ToString(),
                    TenKH = row["TenKH"].ToString() ?? "Khách lẻ",
                    GiamGia = Convert.ToDecimal(row["GiamGia"]),
                    TongTien = Convert.ToDecimal(row["TongTien"])
                });
            }
            return list;
        }

        public List<ChiTietHoaDonDTO> GetDetails(string maHD)
        {
            const string sql = @"
                SELECT ct.MaHD, ct.MaLo, l.MaSP, sp.TenSP, l.SoLoNSX, l.HanSuDung,
                       ct.SoLuong, ct.DonGiaBan, ct.ThanhTien
                FROM ChiTietHoaDon ct
                INNER JOIN LoHang l ON ct.MaLo = l.MaLo
                INNER JOIN SanPham sp ON l.MaSP = sp.MaSP
                WHERE ct.MaHD = @MaHD";
            DataTable dt = _db.ExecuteQuery(sql, new[] { new SqlParameter("@MaHD", maHD) });
            var list = new List<ChiTietHoaDonDTO>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ChiTietHoaDonDTO
                {
                    MaHD = row["MaHD"].ToString() ?? string.Empty,
                    MaLo = row["MaLo"].ToString() ?? string.Empty,
                    MaSP = row["MaSP"].ToString() ?? string.Empty,
                    TenSP = row["TenSP"].ToString() ?? string.Empty,
                    SoLoNSX = row["SoLoNSX"].ToString() ?? string.Empty,
                    HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                    SoLuong = Convert.ToInt32(row["SoLuong"]),
                    DonGiaBan = Convert.ToDecimal(row["DonGiaBan"]),
                    ThanhTien = Convert.ToDecimal(row["ThanhTien"])
                });
            }
            return list;
        }

        // Lưu hóa đơn trong Transaction; Trigger TRG_TruTonKho_KhiBanHang tự động kiểm tra và trừ tồn LoHang
        public void InsertTransaction(HoaDonDTO hoaDon, List<ChiTietHoaDonDTO> details, int diemSuDung, int diemCongThem)
        {
            using SqlConnection conn = _db.CreateConnection();
            conn.Open();
            using SqlTransaction tx = conn.BeginTransaction();
            try
            {
                using (SqlCommand cmdHd = new SqlCommand(@"
                    INSERT INTO HoaDon (MaHD, NgayLap, MaNV, MaKH, GiamGia, TongTien)
                    VALUES (@MaHD, @NgayLap, @MaNV, @MaKH, @GiamGia, @TongTien)", conn, tx))
                {
                    cmdHd.Parameters.AddWithValue("@MaHD", hoaDon.MaHD);
                    cmdHd.Parameters.AddWithValue("@NgayLap", hoaDon.NgayLap);
                    cmdHd.Parameters.AddWithValue("@MaNV", hoaDon.MaNV);
                    cmdHd.Parameters.AddWithValue("@MaKH", (object?)hoaDon.MaKH ?? DBNull.Value);
                    cmdHd.Parameters.AddWithValue("@GiamGia", hoaDon.GiamGia);
                    cmdHd.Parameters.AddWithValue("@TongTien", hoaDon.TongTien);
                    cmdHd.ExecuteNonQuery();
                }

                foreach (var item in details)
                {
                    using (SqlCommand cmdCt = new SqlCommand(@"
                        INSERT INTO ChiTietHoaDon (MaHD, MaLo, SoLuong, DonGiaBan, ThanhTien)
                        VALUES (@MaHD, @MaLo, @SoLuong, @DonGiaBan, @ThanhTien)", conn, tx))
                    {
                        cmdCt.Parameters.AddWithValue("@MaHD", hoaDon.MaHD);
                        cmdCt.Parameters.AddWithValue("@MaLo", item.MaLo);
                        cmdCt.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                        cmdCt.Parameters.AddWithValue("@DonGiaBan", item.DonGiaBan);
                        cmdCt.Parameters.AddWithValue("@ThanhTien", item.ThanhTien);
                        cmdCt.ExecuteNonQuery();
                    }
                }

                if (!string.IsNullOrEmpty(hoaDon.MaKH) && (diemSuDung > 0 || diemCongThem > 0))
                {
                    using (SqlCommand cmdKh = new SqlCommand(@"
                        UPDATE KhachHang
                        SET DiemTichLuy = DiemTichLuy - @DiemSuDung + @DiemCongThem
                        WHERE MaKH = @MaKH", conn, tx))
                    {
                        cmdKh.Parameters.AddWithValue("@DiemSuDung", diemSuDung);
                        cmdKh.Parameters.AddWithValue("@DiemCongThem", diemCongThem);
                        cmdKh.Parameters.AddWithValue("@MaKH", hoaDon.MaKH);
                        cmdKh.ExecuteNonQuery();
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
