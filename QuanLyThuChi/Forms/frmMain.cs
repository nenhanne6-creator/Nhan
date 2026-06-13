using QuanLyThuChi.Forms;

namespace QuanLyThuChi.Forms
{
    public partial class frmMain : Form
    {
        private Panel? pnlContent;

        public frmMain()
        {
            InitializeComponent();
            this.Text = "Ứng dụng Quản lý Thu Chi";
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.WindowState = FormWindowState.Maximized;
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Create menu bar
            var menuStrip = new MenuStrip();
            menuStrip.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            menuStrip.ForeColor = System.Drawing.Color.White;

            // Quản lý menu
            var quanLyMenu = new ToolStripMenuItem("Quản lý");
            quanLyMenu.ForeColor = System.Drawing.Color.White;
            quanLyMenu.DropDownItems.Add("Tài khoản", null, (s, e) => OpenForm(new frmTaiKhoan()));
            quanLyMenu.DropDownItems.Add("Ví tiền", null, (s, e) => OpenForm(new frmViTien()));
            quanLyMenu.DropDownItems.Add("Giao dịch", null, (s, e) => OpenForm(new frmGiaoDich()));
            quanLyMenu.DropDownItems.Add("Ngân sách", null, (s, e) => OpenForm(new frmNganSach()));
            quanLyMenu.DropDownItems.Add("-");
            quanLyMenu.DropDownItems.Add("Thoát", null, (s, e) => this.Close());

            // Báo cáo menu
            var baoCaoMenu = new ToolStripMenuItem("Báo cáo");
            baoCaoMenu.ForeColor = System.Drawing.Color.White;
            baoCaoMenu.DropDownItems.Add("Thống kê", null, (s, e) => OpenForm(new frmBaoCao()));

            // Trợ giúp menu
            var troGiupMenu = new ToolStripMenuItem("Trợ giúp");
            troGiupMenu.ForeColor = System.Drawing.Color.White;
            troGiupMenu.DropDownItems.Add("Về ứng dụng", null, (s, e) => ShowAbout());

            menuStrip.Items.Add(quanLyMenu);
            menuStrip.Items.Add(baoCaoMenu);
            menuStrip.Items.Add(troGiupMenu);

            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // Create content panel
            pnlContent = new Panel();
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new System.Drawing.Point(0, 24);
            this.Controls.Add(pnlContent);

            // Show dashboard
            ShowDashboard();
        }

        private void ShowDashboard()
        {
            pnlContent?.Controls.Clear();

            var lbl = new Label()
            {
                Text = $"Chào mừng {Session.CurrentUser?.HoTen}",
                Font = new System.Drawing.Font("Segoe UI", 24, System.Drawing.FontStyle.Bold),
                Dock = DockStyle.Top,
                Height = 100,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                ForeColor = System.Drawing.Color.FromArgb(52, 73, 94)
            };
            pnlContent?.Controls.Add(lbl);
        }

        private void OpenForm(Form form)
        {
            form.ShowDialog();
        }

        private void ShowAbout()
        {
            MessageBox.Show(
                "Ứng dụng Quản lý Thu Chi v1.0\n\nPhát triển bởi: nenhanne6-creator",
                "Về ứng dụng");
        }
    }
}
