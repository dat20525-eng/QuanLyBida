using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public class FormBangLuong : Form
    {
        private DataGridView dgv;
        private Label lblTong, lblCount;

        public FormBangLuong()
        {
            Load += (s, e) => { LocalDatabase.Load(); BuildUI(); LoadSalary(); };
        }

        private void BuildUI()
        {
            UITheme.ApplyForm(this, "Bảng lương nhân viên - Billiard Pro");
            Width = 1080; Height = 650;
            Controls.Clear();
            Panel header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(8, 12, 16) };
            Controls.Add(header);
            header.Controls.Add(UITheme.Label("BẢNG LƯƠNG NHÂN VIÊN", 35, 18, 560, 36, 22, UITheme.Accent, true));
            header.Controls.Add(UITheme.Label("Công thức: Lương cơ bản + Số ca x 120.000 + Thưởng - Phạt.", 38, 55, 760, 24, 10, UITheme.Muted, false));
            Button btnClose = UITheme.Button("ĐÓNG", 920, 25, 110, 42, Color.FromArgb(54, 64, 72)); btnClose.Click += (s, e) => Close();
            header.Controls.Add(btnClose);

            Panel summary = UITheme.Card(35, 120, 990, 90);
            Controls.Add(summary);
            lblTong = UITheme.Label("Tổng lương: 0 VND", 24, 18, 360, 35, 18, UITheme.Gold, true);
            lblCount = UITheme.Label("0 nhân viên", 28, 56, 260, 24, 10, UITheme.Muted, false);
            Button btnRefresh = UITheme.Button("CẬP NHẬT", 820, 24, 135, 42, UITheme.Accent); btnRefresh.Click += (s, e) => { LocalDatabase.Load(); LoadSalary(); };
            summary.Controls.Add(lblTong); summary.Controls.Add(lblCount); summary.Controls.Add(btnRefresh);

            Panel grid = UITheme.Card(35, 235, 990, 350);
            Controls.Add(grid);
            dgv = new DataGridView { Left = 18, Top = 18, Width = 954, Height = 312 };
            UITheme.StyleGrid(dgv);
            dgv.Columns.Add("MaNV", "Mã NV"); dgv.Columns.Add("HoTen", "Họ tên"); dgv.Columns.Add("ChucVu", "Chức vụ"); dgv.Columns.Add("LuongCB", "Lương cơ bản"); dgv.Columns.Add("SoCa", "Số ca"); dgv.Columns.Add("TienCa", "Tiền ca"); dgv.Columns.Add("Thuong", "Thưởng"); dgv.Columns.Add("Phat", "Phạt"); dgv.Columns.Add("Tong", "Thực lãnh");
            grid.Controls.Add(dgv);
        }

        private void LoadSalary()
        {
            dgv.Rows.Clear();
            double total = 0;
            foreach (var nv in LocalDatabase.Data.NhanViens.OrderBy(x => x.MaNV))
            {
                double tienCa = nv.SoCa * 120000;
                dgv.Rows.Add(nv.MaNV, nv.HoTen, nv.ChucVu, nv.LuongCoBan.ToString("N0"), nv.SoCa, tienCa.ToString("N0"), nv.Thuong.ToString("N0"), nv.Phat.ToString("N0"), nv.TongLuong.ToString("N0"));
                total += nv.TongLuong;
            }
            lblTong.Text = "Tổng lương: " + total.ToString("N0", CultureInfo.InvariantCulture) + " VND";
            lblCount.Text = LocalDatabase.Data.NhanViens.Count + " nhân viên";
        }
    }
}
