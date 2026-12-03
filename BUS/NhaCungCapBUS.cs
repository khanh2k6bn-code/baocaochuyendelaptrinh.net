using QLCuaHangSuaVinamilk.DAL;
using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.BUS
{
    public class NhaCungCapBUS
    {
        private readonly NhaCungCapDAL _dal = new NhaCungCapDAL();

        public List<NhaCungCapDTO> GetAll() => _dal.GetAll();
        public bool Them(NhaCungCapDTO ncc) => _dal.Insert(ncc);
    }
}
