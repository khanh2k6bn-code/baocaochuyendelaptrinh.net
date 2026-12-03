using QLCuaHangSuaVinamilk.DTO;

namespace QLCuaHangSuaVinamilk.GUI
{
    public static class SessionManager
    {
        public static TaiKhoanDTO? CurrentUser { get; set; }

        public static bool IsAdmin => CurrentUser?.Quyen.Equals("Admin", StringComparison.OrdinalIgnoreCase) == true;
        public static bool IsBanHang => CurrentUser?.Quyen.Equals("BanHang", StringComparison.OrdinalIgnoreCase) == true;
        public static bool IsKho => CurrentUser?.Quyen.Equals("Kho", StringComparison.OrdinalIgnoreCase) == true;

        public static void Clear() => CurrentUser = null;
    }
}
