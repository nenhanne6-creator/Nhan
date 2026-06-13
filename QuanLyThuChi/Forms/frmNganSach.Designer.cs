namespace QuanLyThuChi.Forms
{
    partial class frmNganSach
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
            this.dgvNganSach = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNganSach)).BeginInit();
            this.SuspendLayout();

            this.dgvNganSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNganSach.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNganSach.Location = new System.Drawing.Point(0, 0);
            this.dgvNganSach.Name = "dgvNganSach";
            this.dgvNganSach.Size = new System.Drawing.Size(800, 600);
            this.dgvNganSach.TabIndex = 0;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.dgvNganSach);
            this.Name = "frmNganSach";
            this.Text = "Quản lý Ngân sách";
            this.Load += new System.EventHandler(this.frmNganSach_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNganSach)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvNganSach;
    }
}
