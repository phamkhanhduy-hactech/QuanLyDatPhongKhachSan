using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class frmPhong : Form
    {
        public frmPhong()
        {
            InitializeComponent();
            Load += (s, e) =>
            {
                NapLoaiPhong();
                new Crud("PHONG", "MaPhong", "SoPhong", grpThongTin, dgv, txtTim,
                         btnThem, btnSua, btnXoa, btnLamMoi);
            };
            btnLoaiPhong.Click += (s, e) =>
            {
                new frmLoaiPhong().ShowDialog();
                NapLoaiPhong();
                btnLamMoi.PerformClick();
            };
        }

        void NapLoaiPhong() => DB.Chay(() =>
        {
            cboLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoai.DisplayMember = "TenLoai";
            cboLoai.ValueMember = "MaLoai";
            cboLoai.DataSource = DB.Query("SELECT MaLoai, TenLoai FROM LOAIPHONG");
        });
    }
}
