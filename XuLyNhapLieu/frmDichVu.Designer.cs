namespace QuanLyKhachSan
{
    partial class frmDichVu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaDV = new System.Windows.Forms.Label();
            this.txtMaDV = new System.Windows.Forms.TextBox();
            this.lblTenDV = new System.Windows.Forms.Label();
            this.txtTenDV = new System.Windows.Forms.TextBox();
            this.lblDonGia = new System.Windows.Forms.Label();
            this.txtDonGia = new System.Windows.Forms.TextBox();
            this.lblDonViTinh = new System.Windows.Forms.Label();
            this.txtDVT = new System.Windows.Forms.TextBox();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.lblTim = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.SuspendLayout();
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Location = new System.Drawing.Point(12, 12);
            this.grpThongTin.Size = new System.Drawing.Size(340, 184);
            this.grpThongTin.TabIndex = 1;
            this.grpThongTin.Text = "Thông tin";
            this.lblMaDV.Name = "lblMaDV";
            this.lblMaDV.Location = new System.Drawing.Point(12, 33);
            this.lblMaDV.Size = new System.Drawing.Size(110, 23);
            this.lblMaDV.TabIndex = 2;
            this.lblMaDV.Text = "Mã DV";
            this.txtMaDV.Name = "txtMaDV";
            this.txtMaDV.Location = new System.Drawing.Point(128, 30);
            this.txtMaDV.Size = new System.Drawing.Size(200, 25);
            this.txtMaDV.TabIndex = 3;
            this.txtMaDV.Tag = "MaDV";
            this.lblTenDV.Name = "lblTenDV";
            this.lblTenDV.Location = new System.Drawing.Point(12, 69);
            this.lblTenDV.Size = new System.Drawing.Size(110, 23);
            this.lblTenDV.TabIndex = 4;
            this.lblTenDV.Text = "Tên dịch vụ";
            this.txtTenDV.Name = "txtTenDV";
            this.txtTenDV.Location = new System.Drawing.Point(128, 66);
            this.txtTenDV.Size = new System.Drawing.Size(200, 25);
            this.txtTenDV.TabIndex = 5;
            this.txtTenDV.Tag = "TenDV";
            this.lblDonGia.Name = "lblDonGia";
            this.lblDonGia.Location = new System.Drawing.Point(12, 105);
            this.lblDonGia.Size = new System.Drawing.Size(110, 23);
            this.lblDonGia.TabIndex = 6;
            this.lblDonGia.Text = "Đơn giá";
            this.txtDonGia.Name = "txtDonGia";
            this.txtDonGia.Location = new System.Drawing.Point(128, 102);
            this.txtDonGia.Size = new System.Drawing.Size(200, 25);
            this.txtDonGia.TabIndex = 7;
            this.txtDonGia.Tag = "DonGia";
            this.lblDonViTinh.Name = "lblDonViTinh";
            this.lblDonViTinh.Location = new System.Drawing.Point(12, 141);
            this.lblDonViTinh.Size = new System.Drawing.Size(110, 23);
            this.lblDonViTinh.TabIndex = 8;
            this.lblDonViTinh.Text = "Đơn vị tính";
            this.txtDVT.Name = "txtDVT";
            this.txtDVT.Location = new System.Drawing.Point(128, 138);
            this.txtDVT.Size = new System.Drawing.Size(200, 25);
            this.txtDVT.TabIndex = 9;
            this.txtDVT.Tag = "DonViTinh";
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(12, 208);
            this.btnThem.Size = new System.Drawing.Size(82, 34);
            this.btnThem.TabIndex = 10;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnSua.Name = "btnSua";
            this.btnSua.Location = new System.Drawing.Point(98, 208);
            this.btnSua.Size = new System.Drawing.Size(82, 34);
            this.btnSua.TabIndex = 11;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Location = new System.Drawing.Point(184, 208);
            this.btnXoa.Size = new System.Drawing.Size(82, 34);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Location = new System.Drawing.Point(270, 208);
            this.btnLamMoi.Size = new System.Drawing.Size(82, 34);
            this.btnLamMoi.TabIndex = 13;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.lblTim.Name = "lblTim";
            this.lblTim.Location = new System.Drawing.Point(364, 15);
            this.lblTim.Size = new System.Drawing.Size(150, 23);
            this.lblTim.TabIndex = 14;
            this.lblTim.Text = "Tìm theo tên dịch vụ:";
            this.txtTim.Name = "txtTim";
            this.txtTim.Location = new System.Drawing.Point(520, 12);
            this.txtTim.Size = new System.Drawing.Size(368, 25);
            this.txtTim.TabIndex = 15;
            this.txtTim.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.Name = "dgv";
            this.dgv.Location = new System.Drawing.Point(364, 46);
            this.dgv.Size = new System.Drawing.Size(524, 502);
            this.dgv.TabIndex = 16;
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.Controls.Add(this.grpThongTin);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.lblTim);
            this.Controls.Add(this.txtTim);
            this.Controls.Add(this.dgv);
            this.grpThongTin.Controls.Add(this.lblMaDV);
            this.grpThongTin.Controls.Add(this.txtMaDV);
            this.grpThongTin.Controls.Add(this.lblTenDV);
            this.grpThongTin.Controls.Add(this.txtTenDV);
            this.grpThongTin.Controls.Add(this.lblDonGia);
            this.grpThongTin.Controls.Add(this.txtDonGia);
            this.grpThongTin.Controls.Add(this.lblDonViTinh);
            this.grpThongTin.Controls.Add(this.txtDVT);
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "frmDichVu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý dịch vụ";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaDV;
        private System.Windows.Forms.TextBox txtMaDV;
        private System.Windows.Forms.Label lblTenDV;
        private System.Windows.Forms.TextBox txtTenDV;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.TextBox txtDonGia;
        private System.Windows.Forms.Label lblDonViTinh;
        private System.Windows.Forms.TextBox txtDVT;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.DataGridView dgv;
    }
}
