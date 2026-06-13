using QuanLyThuChi.Models;

namespace QuanLyThuChi
{
    public static class Session
    {
        public static TaiKhoan? CurrentUser { get; set; }
        public static bool IsAdmin => CurrentUser?.VaiTro == "Admin";
        public static bool IsLoggedIn => CurrentUser != null;
    }
}
