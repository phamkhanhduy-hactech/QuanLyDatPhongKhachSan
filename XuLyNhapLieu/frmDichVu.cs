using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public partial class frmDichVu : Form
    {
        public frmDichVu()
        {
            InitializeComponent();
            Load += (s, e) => new Crud("DICHVU", "MaDV", "TenDV", grpThongTin, dgv, txtTim,
                                       btnThem, btnSua, btnXoa, btnLamMoi);
        }
    }
}
