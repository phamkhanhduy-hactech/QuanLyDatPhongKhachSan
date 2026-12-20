using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
            btnNhanVien.Click += (s, e) => Mo(new frmNhanVien());
            btnKhachHang.Click += (s, e) => Mo(new frmKhachHang());
            btnPhong.Click += (s, e) => Mo(new frmPhong());
            btnLoaiPhong.Click += (s, e) => Mo(new frmLoaiPhong());
            btnDichVu.Click += (s, e) => Mo(new frmDichVu());
            btnThoat.Click += (s, e) => Close();
        }

        void Mo(Form f)
        {
            using (f)
            {
                f.StartPosition = FormStartPosition.CenterParent;
                f.ShowDialog(this);
            }
        }

        private void btnNhanVien_Click(object sender, System.EventArgs e)
        {

        }
    }
}
