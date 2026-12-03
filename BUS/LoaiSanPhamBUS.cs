using QLCuaHangSuaVinamilk.DAL;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.BUS
{
    public class LoaiSanPhamBUS
    {
        private readonly LoaiSanPhamDAL _dal = new LoaiSanPhamDAL();

        public List<LoaiSanPhamDTO> GetAll() => _dal.GetAll();
        public bool Them(LoaiSanPhamDTO item) => _dal.Insert(item);
        public bool Sua(LoaiSanPhamDTO item) => _dal.Update(item);
        public bool Xoa(string maLoai) => _dal.Delete(maLoai);
    }
}
