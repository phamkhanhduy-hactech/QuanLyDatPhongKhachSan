using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class frmNhanVien : Form
    {
        public frmNhanVien()
        {
            InitializeComponent();
            Load += (s, e) => new Crud("NHANVIEN", "MaNV", "HoTen", grpThongTin, dgv, txtTim,
                                       btnThem, btnSua, btnXoa, btnLamMoi);
        }
    }
}
