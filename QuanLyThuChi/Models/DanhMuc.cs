namespace QuanLyThuChi.Models
{
    public class DanhMuc
    {
        public int MaDanhMuc { get; set; }
        public string TenDanhMuc { get; set; } = string.Empty;
        public string LoaiDanhMuc { get; set; } = string.Empty; // "Thu" or "Chi"
    }
}
