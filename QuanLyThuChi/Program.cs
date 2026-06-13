using QuanLyThuChi.DAL;
using QuanLyThuChi.Forms;

namespace QuanLyThuChi
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Test connection
            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show(
                    "Không thể kết nối đến cơ sở dữ liệu!\n\nVui lòng kiểm tra lại cấu hình.",
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
                var cfg = new frmCauHinh();
                if (cfg.ShowDialog() != DialogResult.OK)
                {
                    Application.Exit();
                    return;
                }
            }

            // Show login
            var login = new frmDangNhap();
            if (login.ShowDialog() != DialogResult.OK)
                return;

            Application.Run(new frmMain());
        }
    }
}
