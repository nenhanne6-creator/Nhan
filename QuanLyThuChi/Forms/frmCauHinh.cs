using QuanLyThuChi.DAL;
using System.Configuration;

namespace QuanLyThuChi.Forms
{
    public partial class frmCauHinh : Form
    {
        private const string ConfigFile = "config.ini";

        public frmCauHinh()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Cấu hình kết nối";
        }

        private void frmCauHinh_Load(object sender, EventArgs e)
        {
            LoadFromFile();
        }

        public static void LoadFromFile()
        {
            try
            {
                if (File.Exists(ConfigFile))
                {
                    var connStr = File.ReadAllText(ConfigFile);
                    DatabaseHelper.SetConnectionString(connStr);
                }
            }
            catch { }
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            string server = txtServer.Text.Trim();
            string database = txtDatabase.Text.Trim();
            string userid = txtUserID.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(server) || string.IsNullOrEmpty(database))
            {
                MessageBox.Show("Vui lòng nhập Server và Database", "Thông báo");
                return;
            }

            string connStr = $"Server={server};Database={database};User Id={userid};Password={password};";
            DatabaseHelper.SetConnectionString(connStr);

            if (DatabaseHelper.TestConnection())
            {
                MessageBox.Show("Kết nối thành công!", "Thông báo");
                SaveConfig(connStr);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Kết nối thất bại! Vui lòng kiểm tra lại cấu hình.", "Lỗi");
            }
        }

        private void SaveConfig(string connStr)
        {
            try
            {
                File.WriteAllText(ConfigFile, connStr);
            }
            catch { }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
