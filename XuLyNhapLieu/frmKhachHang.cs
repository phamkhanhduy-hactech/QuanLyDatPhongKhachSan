using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
            Load += (s, e) => new Crud("KHACHHANG", "MaKH", "HoTen", grpThongTin, dgv, txtTim,
                                       btnThem, btnSua, btnXoa, btnLamMoi);
        }
    }
}
