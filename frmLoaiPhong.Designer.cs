namespace QuanLyKhachSan
{
    partial class frmLoaiPhong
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
            this.lblMaLoai = new System.Windows.Forms.Label();
            this.txtMaLoai = new System.Windows.Forms.TextBox();
            this.lblTenLoai = new System.Windows.Forms.Label();
            this.txtTenLoai = new System.Windows.Forms.TextBox();
            this.lblGiaPhong = new System.Windows.Forms.Label();
            this.txtGia = new System.Windows.Forms.TextBox();
            this.lblSoNguoiToiDa = new System.Windows.Forms.Label();
            this.txtSoNguoi = new System.Windows.Forms.TextBox();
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
            this.lblMaLoai.Name = "lblMaLoai";
            this.lblMaLoai.Location = new System.Drawing.Point(12, 33);
            this.lblMaLoai.Size = new System.Drawing.Size(110, 23);
            this.lblMaLoai.TabIndex = 2;
            this.lblMaLoai.Text = "Mã loại";
            this.txtMaLoai.Name = "txtMaLoai";
            this.txtMaLoai.Location = new System.Drawing.Point(128, 30);
            this.txtMaLoai.Size = new System.Drawing.Size(200, 25);
            this.txtMaLoai.TabIndex = 3;
            this.txtMaLoai.Tag = "MaLoai";
            this.lblTenLoai.Name = "lblTenLoai";
            this.lblTenLoai.Location = new System.Drawing.Point(12, 69);
            this.lblTenLoai.Size = new System.Drawing.Size(110, 23);
            this.lblTenLoai.TabIndex = 4;
            this.lblTenLoai.Text = "Tên loại";
            this.txtTenLoai.Name = "txtTenLoai";
            this.txtTenLoai.Location = new System.Drawing.Point(128, 66);
            this.txtTenLoai.Size = new System.Drawing.Size(200, 25);
            this.txtTenLoai.TabIndex = 5;
            this.txtTenLoai.Tag = "TenLoai";
            this.lblGiaPhong.Name = "lblGiaPhong";
            this.lblGiaPhong.Location = new System.Drawing.Point(12, 105);
            this.lblGiaPhong.Size = new System.Drawing.Size(110, 23);
            this.lblGiaPhong.TabIndex = 6;
            this.lblGiaPhong.Text = "Giá phòng";
            this.txtGia.Name = "txtGia";
            this.txtGia.Location = new System.Drawing.Point(128, 102);
            this.txtGia.Size = new System.Drawing.Size(200, 25);
            this.txtGia.TabIndex = 7;
            this.txtGia.Tag = "GiaPhong";
            this.lblSoNguoiToiDa.Name = "lblSoNguoiToiDa";
            this.lblSoNguoiToiDa.Location = new System.Drawing.Point(12, 141);
            this.lblSoNguoiToiDa.Size = new System.Drawing.Size(110, 23);
            this.lblSoNguoiToiDa.TabIndex = 8;
            this.lblSoNguoiToiDa.Text = "Số người tối đa";
            this.txtSoNguoi.Name = "txtSoNguoi";
            this.txtSoNguoi.Location = new System.Drawing.Point(128, 138);
            this.txtSoNguoi.Size = new System.Drawing.Size(200, 25);
            this.txtSoNguoi.TabIndex = 9;
            this.txtSoNguoi.Tag = "SoNguoiToiDa";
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
            this.lblTim.Text = "Tìm theo tên loại:";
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
            this.grpThongTin.Controls.Add(this.lblMaLoai);
            this.grpThongTin.Controls.Add(this.txtMaLoai);
            this.grpThongTin.Controls.Add(this.lblTenLoai);
            this.grpThongTin.Controls.Add(this.txtTenLoai);
            this.grpThongTin.Controls.Add(this.lblGiaPhong);
            this.grpThongTin.Controls.Add(this.txtGia);
            this.grpThongTin.Controls.Add(this.lblSoNguoiToiDa);
            this.grpThongTin.Controls.Add(this.txtSoNguoi);
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.Name = "frmLoaiPhong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý loại phòng";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaLoai;
        private System.Windows.Forms.TextBox txtMaLoai;
        private System.Windows.Forms.Label lblTenLoai;
        private System.Windows.Forms.TextBox txtTenLoai;
        private System.Windows.Forms.Label lblGiaPhong;
        private System.Windows.Forms.TextBox txtGia;
        private System.Windows.Forms.Label lblSoNguoiToiDa;
        private System.Windows.Forms.TextBox txtSoNguoi;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.DataGridView dgv;
    }
}
