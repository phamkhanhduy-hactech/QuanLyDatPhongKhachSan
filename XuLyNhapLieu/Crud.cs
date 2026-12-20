using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace QuanLyKhachSan
{
    public static class DB
    {
        // Sửa lại nếu tên server của máy khác
        const string KetNoi = @"Data Source=LAPTOP-SSAVM83A\MSSQLSERVER01;Initial Catalog=QuanLyKhachSan;Integrated Security=True";

        public static DataTable Query(string sql, params SqlParameter[] p)
        {
            using (var cn = new SqlConnection(KetNoi))
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddRange(p);
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);   // chạy được cả INSERT/UPDATE/DELETE
                return dt;
            }
        }

        public static void Chay(Action viec)
        {
            try { viec(); }
            catch (SqlException ex)
            {
                string loi = ex.Number == 547 ? "Dữ liệu đang liên kết với bảng khác hoặc không hợp lệ."
                           : ex.Number == 2627 ? "Mã hoặc giá trị này đã tồn tại." : "Lỗi CSDL.";
                MessageBox.Show(loi + "\n\n" + ex.Message);
            }
        }
    }

    // Thêm/sửa/xóa/tìm dùng chung. Ô nhập nào có Tag = tên cột thì được xử lý.
    public class Crud
    {
        readonly string bang, khoa, cotTim;
        readonly Control nhom;
        readonly DataGridView dgv;
        readonly TextBox txtTim;
        bool tuTang;
        object maChon;

        public Crud(string bang, string khoa, string cotTim, Control nhom, DataGridView dgv,
                    TextBox txtTim, Button them, Button sua, Button xoa, Button lamMoi)
        {
            this.bang = bang; this.khoa = khoa; this.cotTim = cotTim;
            this.nhom = nhom; this.dgv = dgv; this.txtTim = txtTim;

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.CellClick += ChonDong;
            txtTim.TextChanged += (s, e) => Loc();
            them.Click += (s, e) => DB.Chay(Them);
            sua.Click += (s, e) => DB.Chay(Sua);
            xoa.Click += (s, e) => DB.Chay(Xoa);
            lamMoi.Click += (s, e) => DB.Chay(LamMoi);

            DB.Chay(() =>
            {
                var kq = DB.Query("SELECT COLUMNPROPERTY(OBJECT_ID(@b), @k, 'IsIdentity')",
                                  new SqlParameter("@b", bang), new SqlParameter("@k", khoa));
                tuTang = Convert.ToString(kq.Rows[0][0]) == "1";
                LamMoi();
            });
        }

        IEnumerable<Control> ONhap => nhom.Controls.Cast<Control>().Where(c => c.Tag != null);
        static string Cot(Control c) => c.Tag.ToString();

        static SqlParameter ThamSo(Control c)
        {
            object v;
            if (c is DateTimePicker d) v = d.Value.Date;
            else if (c is ComboBox b && b.DataSource != null) v = b.SelectedValue;
            else v = c.Text.Trim() == "" ? null : c.Text.Trim();
            return new SqlParameter("@" + Cot(c), v ?? DBNull.Value);
        }

        void Them()
        {
            if (!tuTang && ONhap.Any(c => Cot(c) == khoa && c.Text.Trim() == ""))
            { MessageBox.Show("Vui lòng nhập mã."); return; }

            var ds = ONhap.Where(c => !(tuTang && Cot(c) == khoa)).ToList();
            DB.Query($"INSERT INTO {bang} ({string.Join(",", ds.Select(Cot))}) " +
                     $"VALUES ({string.Join(",", ds.Select(c => "@" + Cot(c)))})",
                     ds.Select(ThamSo).ToArray());
            LamMoi();
        }

        void Sua()
        {
            if (maChon == null) { MessageBox.Show("Hãy chọn dòng cần sửa."); return; }
            var ds = ONhap.Where(c => Cot(c) != khoa).ToList();
            var p = ds.Select(ThamSo).ToList();
            p.Add(new SqlParameter("@ma", maChon));
            DB.Query($"UPDATE {bang} SET {string.Join(",", ds.Select(c => Cot(c) + "=@" + Cot(c)))} WHERE {khoa}=@ma",
                     p.ToArray());
            LamMoi();
        }

        void Xoa()
        {
            if (maChon == null) { MessageBox.Show("Hãy chọn dòng cần xóa."); return; }
            if (MessageBox.Show("Xóa dòng đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            DB.Query($"DELETE FROM {bang} WHERE {khoa}=@ma", new SqlParameter("@ma", maChon));
            LamMoi();
        }

        void LamMoi()
        {
            maChon = null;
            foreach (var c in ONhap)
            {
                if (c is DateTimePicker d) d.Value = DateTime.Today;
                else if (c is ComboBox b) { b.SelectedIndex = -1; if (b.DataSource == null) b.Text = ""; }
                else c.Text = "";
                if (c is TextBox t && Cot(c) == khoa) t.ReadOnly = tuTang;
            }
            txtTim.Clear();
            dgv.DataSource = DB.Query($"SELECT * FROM {bang}");
        }

        void ChonDong(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dong = dgv.Rows[e.RowIndex];
            maChon = dong.Cells[khoa].Value;
            foreach (var c in ONhap)
            {
                object v = dong.Cells[Cot(c)].Value;
                if (c is DateTimePicker d) { if (v is DateTime ngay) d.Value = ngay; }
                else if (c is ComboBox b && b.DataSource != null)
                { if (v == DBNull.Value) b.SelectedIndex = -1; else b.SelectedValue = v; }
                else c.Text = Convert.ToString(v, CultureInfo.InvariantCulture);
            }
        }

        void Loc()
        {
            if (!(dgv.DataSource is DataTable dt)) return;
            string tu = Regex.Replace(txtTim.Text, @"[\[\]\*%]", "[$0]").Replace("'", "''");
            dt.DefaultView.RowFilter = $"CONVERT([{cotTim}], 'System.String') LIKE '%{tu}%'";
        }
    }
}
