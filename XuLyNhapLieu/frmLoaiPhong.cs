using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class frmLoaiPhong : Form
    {
        public frmLoaiPhong()
        {
            InitializeComponent();
            Load += (s, e) => new Crud("LOAIPHONG", "MaLoai", "TenLoai", grpThongTin, dgv, txtTim,
                                       btnThem, btnSua, btnXoa, btnLamMoi);
        }
    }
}
