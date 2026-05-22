using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public class FormQuanLyNhanVien : Form
    {
        private DataGridView dgv;
        private TextBox txtHoTen, txtSDT, txtLuong, txtSoCa, txtThuong, txtPhat;
        private ComboBox cboChucVu;
        private int selectedId = -1;

        public FormQuanLyNhanVien()
        {
            Load += (s, e) => { LocalDatabase.Load(); BuildUI(); LoadGrid(); };
        }

        private void BuildUI()
        {
            UITheme.ApplyForm(this, "Quản lý nhân viên - Billiard Pro");
            Width = 1120; Height = 720;
            Controls.Clear();

            Panel header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(8, 12, 16) };
            Controls.Add(header);
            header.Controls.Add(UITheme.Label("QUẢN LÝ NHÂN VIÊN", 35, 18, 520, 36, 22, UITheme.Accent, true));
            header.Controls.Add(UITheme.Label("Thêm, sửa, xóa nhân viên và cập nhật thông tin tính lương.", 38, 55, 760, 24, 10, UITheme.Muted, false));
            Button btnClose = UITheme.Button("ĐÓNG", 955, 25, 110, 42, Color.FromArgb(54, 64, 72)); btnClose.Click += (s, e) => Close();
            header.Controls.Add(btnClose);

            Panel form = UITheme.Card(35, 120, 330, 520);
            Controls.Add(form);
            form.Controls.Add(UITheme.Label("THÔNG TIN NHÂN VIÊN", 18, 16, 260, 28, 14, UITheme.Gold, true));
            AddLabel(form, "Họ tên", 58); txtHoTen = UITheme.TextBox(18, 82, 280); form.Controls.Add(txtHoTen);
            AddLabel(form, "Số điện thoại", 124); txtSDT = UITheme.TextBox(18, 148, 280); form.Controls.Add(txtSDT);
            AddLabel(form, "Chức vụ", 190); cboChucVu = new ComboBox { Left = 18, Top = 214, Width = 280, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(7,11,15), ForeColor = UITheme.Text, FlatStyle = FlatStyle.Flat };
            cboChucVu.Items.AddRange(new object[] { "Quản lý", "Nhân viên", "Thu ngân", "Phục vụ" }); cboChucVu.SelectedIndex = 1; form.Controls.Add(cboChucVu);
            AddLabel(form, "Lương cơ bản", 256); txtLuong = UITheme.TextBox(18, 280, 280); txtLuong.Text = "4200000"; form.Controls.Add(txtLuong);
            AddLabel(form, "Số ca", 322); txtSoCa = UITheme.TextBox(18, 346, 80); txtSoCa.Text = "24"; form.Controls.Add(txtSoCa);
            form.Controls.Add(UITheme.Label("Thưởng", 116, 322, 80, 22, 10, UITheme.Muted, false)); txtThuong = UITheme.TextBox(116, 346, 82); txtThuong.Text = "0"; form.Controls.Add(txtThuong);
            form.Controls.Add(UITheme.Label("Phạt", 216, 322, 80, 22, 10, UITheme.Muted, false)); txtPhat = UITheme.TextBox(216, 346, 82); txtPhat.Text = "0"; form.Controls.Add(txtPhat);

            Button btnAdd = UITheme.Button("THÊM", 18, 410, 86, 42, UITheme.Accent); btnAdd.Click += (s, e) => AddEmployee();
            Button btnUpdate = UITheme.Button("SỬA", 116, 410, 86, 42, UITheme.Gold); btnUpdate.ForeColor = Color.FromArgb(18, 18, 18); btnUpdate.Click += (s, e) => UpdateEmployee();
            Button btnDelete = UITheme.Button("XÓA", 214, 410, 86, 42, UITheme.Danger); btnDelete.Click += (s, e) => DeleteEmployee();
            Button btnClear = UITheme.Button("LÀM MỚI", 18, 462, 282, 38, Color.FromArgb(54, 64, 72)); btnClear.Click += (s, e) => ClearInput();
            form.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            Panel grid = UITheme.Card(390, 120, 690, 520);
            Controls.Add(grid);
            grid.Controls.Add(UITheme.Label("DANH SÁCH NHÂN VIÊN", 18, 16, 320, 28, 14, UITheme.Text, true));
            dgv = new DataGridView { Left = 18, Top = 58, Width = 654, Height = 440 };
            UITheme.StyleGrid(dgv);
            dgv.Columns.Add("MaNV", "Mã"); dgv.Columns.Add("HoTen", "Họ tên"); dgv.Columns.Add("SDT", "SĐT"); dgv.Columns.Add("ChucVu", "Chức vụ"); dgv.Columns.Add("Luong", "Lương CB"); dgv.Columns.Add("SoCa", "Ca"); dgv.Columns.Add("Tong", "Tổng lương");
            dgv.CellClick += Dgv_CellClick;
            grid.Controls.Add(dgv);
        }

        private void AddLabel(Control parent, string text, int y) { parent.Controls.Add(UITheme.Label(text, 18, y, 240, 22, 10, UITheme.Muted, false)); }

        private void LoadGrid()
        {
            dgv.Rows.Clear();
            foreach (var nv in LocalDatabase.Data.NhanViens.OrderBy(x => x.MaNV))
                dgv.Rows.Add(nv.MaNV, nv.HoTen, nv.SDT, nv.ChucVu, nv.LuongCoBan.ToString("N0"), nv.SoCa, nv.TongLuong.ToString("N0"));
        }

        private double Money(TextBox t)
        {
            double v; return double.TryParse(t.Text.Replace(",", ""), NumberStyles.Any, CultureInfo.InvariantCulture, out v) ? v : 0;
        }
        private int IntVal(TextBox t) { int v; return int.TryParse(t.Text, out v) ? v : 0; }

        private void AddEmployee()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text)) { MessageBox.Show("Nhập họ tên nhân viên."); return; }
            LocalDatabase.Data.NhanViens.Add(new NhanVien { MaNV = LocalDatabase.NextNhanVienId(), HoTen = txtHoTen.Text.Trim(), SDT = txtSDT.Text.Trim(), ChucVu = cboChucVu.Text, LuongCoBan = Money(txtLuong), SoCa = IntVal(txtSoCa), Thuong = Money(txtThuong), Phat = Money(txtPhat) });
            LocalDatabase.Save(); LoadGrid(); ClearInput();
        }

        private void UpdateEmployee()
        {
            var nv = LocalDatabase.Data.NhanViens.FirstOrDefault(x => x.MaNV == selectedId);
            if (nv == null) { MessageBox.Show("Chọn nhân viên cần sửa."); return; }
            nv.HoTen = txtHoTen.Text.Trim(); nv.SDT = txtSDT.Text.Trim(); nv.ChucVu = cboChucVu.Text; nv.LuongCoBan = Money(txtLuong); nv.SoCa = IntVal(txtSoCa); nv.Thuong = Money(txtThuong); nv.Phat = Money(txtPhat);
            LocalDatabase.Save(); LoadGrid();
        }

        private void DeleteEmployee()
        {
            var nv = LocalDatabase.Data.NhanViens.FirstOrDefault(x => x.MaNV == selectedId);
            if (nv == null) { MessageBox.Show("Chọn nhân viên cần xóa."); return; }
            if (MessageBox.Show("Xóa nhân viên " + nv.HoTen + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            { LocalDatabase.Data.NhanViens.Remove(nv); LocalDatabase.Save(); LoadGrid(); ClearInput(); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            selectedId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells[0].Value);
            var nv = LocalDatabase.Data.NhanViens.First(x => x.MaNV == selectedId);
            txtHoTen.Text = nv.HoTen; txtSDT.Text = nv.SDT; cboChucVu.Text = nv.ChucVu; txtLuong.Text = nv.LuongCoBan.ToString("0"); txtSoCa.Text = nv.SoCa.ToString(); txtThuong.Text = nv.Thuong.ToString("0"); txtPhat.Text = nv.Phat.ToString("0");
        }

        private void ClearInput()
        {
            selectedId = -1; txtHoTen.Clear(); txtSDT.Clear(); cboChucVu.SelectedIndex = 1; txtLuong.Text = "4200000"; txtSoCa.Text = "24"; txtThuong.Text = "0"; txtPhat.Text = "0";
        }
    }
}
