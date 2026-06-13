using Microsoft.Data.SqlClient;
using QuanLyThuChi.DAL;
using QuanLyThuChi.Models;

namespace QuanLyThuChi.Forms
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập";
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();
            string password = txtMatKhau.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu", "Thông báo");
                return;
            }

            // Check login
            string query = "SELECT * FROM TaiKhoan WHERE TenDangNhap = @username AND MatKhau = @password AND TrangThai = 1";
            var parameters = new[]
            {
                new SqlParameter("@username", username),
                new SqlParameter("@password", password)
            };

            var dt = DatabaseHelper.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                Session.CurrentUser = new TaiKhoan
                {
                    MaTaiKhoan = (int)row["MaTaiKhoan"],
                    TenDangNhap = row["TenDangNhap"].ToString() ?? "",
                    HoTen = row["HoTen"].ToString() ?? "",
                    Email = row["Email"].ToString(),
                    VaiTro = row["VaiTro"].ToString() ?? "User",
                    TrangThai = (bool)row["TrangThai"]
                };

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập");
                txtMatKhau.Clear();
                txtTenDangNhap.Focus();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
