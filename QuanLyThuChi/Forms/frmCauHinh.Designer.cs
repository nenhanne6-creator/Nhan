namespace QuanLyThuChi.Forms
{
    partial class frmCauHinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblServer = new System.Windows.Forms.Label();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.lblDatabase = new System.Windows.Forms.Label();
            this.txtDatabase = new System.Windows.Forms.TextBox();
            this.lblUserID = new System.Windows.Forms.Label();
            this.txtUserID = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnKiemTra = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblServer.AutoSize = true;
            this.lblServer.Location = new System.Drawing.Point(20, 20);
            this.lblServer.Text = "Server:";

            this.txtServer.Location = new System.Drawing.Point(120, 20);
            this.txtServer.Width = 250;
            this.txtServer.Text = ".";

            this.lblDatabase.AutoSize = true;
            this.lblDatabase.Location = new System.Drawing.Point(20, 60);
            this.lblDatabase.Text = "Database:";

            this.txtDatabase.Location = new System.Drawing.Point(120, 60);
            this.txtDatabase.Width = 250;
            this.txtDatabase.Text = "QuanLyThuChi";

            this.lblUserID.AutoSize = true;
            this.lblUserID.Location = new System.Drawing.Point(20, 100);
            this.lblUserID.Text = "User ID:";

            this.txtUserID.Location = new System.Drawing.Point(120, 100);
            this.txtUserID.Width = 250;
            this.txtUserID.Text = "sa";

            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 140);
            this.lblPassword.Text = "Password:";

            this.txtPassword.Location = new System.Drawing.Point(120, 140);
            this.txtPassword.Width = 250;
            this.txtPassword.UseSystemPasswordChar = true;

            this.btnKiemTra.Location = new System.Drawing.Point(120, 180);
            this.btnKiemTra.Width = 100;
            this.btnKiemTra.Height = 35;
            this.btnKiemTra.Text = "Kiểm tra";
            this.btnKiemTra.Click += new System.EventHandler(this.btnKiemTra_Click);
            this.btnKiemTra.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnKiemTra.ForeColor = System.Drawing.Color.White;

            this.btnHuy.Location = new System.Drawing.Point(270, 180);
            this.btnHuy.Width = 100;
            this.btnHuy.Height = 35;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            this.btnHuy.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnHuy.ForeColor = System.Drawing.Color.White;

            this.ClientSize = new System.Drawing.Size(400, 240);
            this.Controls.Add(this.lblServer);
            this.Controls.Add(this.txtServer);
            this.Controls.Add(this.lblDatabase);
            this.Controls.Add(this.txtDatabase);
            this.Controls.Add(this.lblUserID);
            this.Controls.Add(this.txtUserID);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnKiemTra);
            this.Controls.Add(this.btnHuy);

            this.Text = "Cấu hình";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblServer;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.Label lblDatabase;
        private System.Windows.Forms.TextBox txtDatabase;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.TextBox txtUserID;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnKiemTra;
        private System.Windows.Forms.Button btnHuy;
    }
}
