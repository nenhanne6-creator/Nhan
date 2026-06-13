namespace QuanLyThuChi.Models
{
    public class GiaoDich
    {
        public int MaGiaoDich { get; set; }
        public int MaVi { get; set; }
        public int MaDanhMuc { get; set; }
        public decimal SoTien { get; set; }
        public DateTime NgayGiaoDich { get; set; }
        public string? GhiChu { get; set; }
        public string? TenVi { get; set; }
        public string? TenDanhMuc { get; set; }
        public string? LoaiDanhMuc { get; set; }
    }
}
