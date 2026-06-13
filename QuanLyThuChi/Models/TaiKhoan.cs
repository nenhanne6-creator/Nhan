namespace QuanLyThuChi.Models
{
    public class TaiKhoan
    {
        public int MaTaiKhoan { get; set; }
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string VaiTro { get; set; } = "User";
        public bool TrangThai { get; set; } = true;
    }
}
