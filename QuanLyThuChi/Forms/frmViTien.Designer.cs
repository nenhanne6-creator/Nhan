namespace QuanLyThuChi.Forms
{
    partial class frmViTien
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
            this.dgvViTien = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViTien)).BeginInit();
            this.SuspendLayout();

            this.dgvViTien.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViTien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvViTien.Location = new System.Drawing.Point(0, 0);
            this.dgvViTien.Name = "dgvViTien";
            this.dgvViTien.Size = new System.Drawing.Size(800, 600);
            this.dgvViTien.TabIndex = 0;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Controls.Add(this.dgvViTien);
            this.Name = "frmViTien";
            this.Text = "Quản lý Ví tiền";
            this.Load += new System.EventHandler(this.frmViTien_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvViTien)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvViTien;
    }
}
