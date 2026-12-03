using QLCuaHangSuaVinamilk.DAL;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _thongKeDal = new ThongKeDAL();
        private readonly LoHangDAL _loHangDal = new LoHangDAL();

        public DashboardKpiDTO GetDashboardKpi() => _thongKeDal.GetDashboardKpi();
        public (decimal TongDoanhThu, int SoHoaDon) GetSummary(DateTime tuNgay, DateTime denNgay)
            => _thongKeDal.GetSummaryByRange(tuNgay, denNgay);
        public List<DoanhThuNhomDTO> GetDoanhThuTheoNhom(DateTime tuNgay, DateTime denNgay)
            => _thongKeDal.GetDoanhThuTheoNhom(tuNgay, denNgay);
        public List<TopSanPhamDTO> GetTopSanPham(DateTime tuNgay, DateTime denNgay, int top = 5)
            => _thongKeDal.GetTopSanPham(tuNgay, denNgay, top);
        public List<LoHangDTO> GetLoCanHan(int soNgay = 30) => _loHangDal.CanhBaoLoCanHan(soNgay);
    }
}
