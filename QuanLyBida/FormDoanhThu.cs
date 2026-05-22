using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public partial class FormDoanhThu : Form
    {
        private DataGridView dgv;
        private Label lblTong;
        private Label lblCount;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;

        public FormDoanhThu()
        {
            InitializeComponent();
        }

        private void FormDoanhThu_Load(object sender, EventArgs e)
        {
            LocalDatabase.Load();
            BuildUI();
            LoadRevenue();
        }

        private void BuildUI()
        {
            UITheme.ApplyForm(this, "Thống kê doanh thu - Billiard Pro");
            Width = 1100; Height = 680;
            Controls.Clear();
            Panel header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(8,12,16) };
            Controls.Add(header);
            header.Controls.Add(UITheme.Label("THỐNG KÊ DOANH THU", 35, 18, 520, 36, 22, UITheme.Accent, true));
            header.Controls.Add(UITheme.Label("Lọc hóa đơn theo ngày, theo dõi tổng tiền bàn và dịch vụ.", 38, 55, 680, 24, 10, UITheme.Muted, false));
            Button btnClose = UITheme.Button("ĐÓNG", 940, 25, 110, 42, Color.FromArgb(54,64,72)); btnClose.Click += (s,e)=>Close();
            header.Controls.Add(btnClose);

            Panel filter = UITheme.Card(35, 120, 1010, 110);
            Controls.Add(filter);
            filter.Controls.Add(UITheme.Label("Từ ngày", 20, 20, 90, 24, 10, UITheme.Muted, false));
            dtpFrom = new DateTimePicker { Left = 20, Top = 48, Width = 150, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30), CalendarForeColor = UITheme.Text };
            filter.Controls.Add(dtpFrom);
            filter.Controls.Add(UITheme.Label("Đến ngày", 190, 20, 90, 24, 10, UITheme.Muted, false));
            dtpTo = new DateTimePicker { Left = 190, Top = 48, Width = 150, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            filter.Controls.Add(dtpTo);
            Button btnLoc = UITheme.Button("LỌC DỮ LIỆU", 365, 43, 145, 36, UITheme.Accent); btnLoc.Click += (s,e)=>LoadRevenue();
            filter.Controls.Add(btnLoc);
            lblTong = UITheme.Label("Tổng: 0 VND", 560, 24, 240, 35, 18, UITheme.Gold, true);
            lblCount = UITheme.Label("0 hóa đơn", 565, 62, 220, 24, 10, UITheme.Muted, false);
            filter.Controls.Add(lblTong); filter.Controls.Add(lblCount);

            Panel grid = UITheme.Card(35, 255, 1010, 360);
            Controls.Add(grid);
            dgv = new DataGridView { Left = 18, Top = 18, Width = 974, Height = 322 };
            UITheme.StyleGrid(dgv);
            dgv.Columns.Add("MaHD", "Mã HĐ");
            dgv.Columns.Add("Ban", "Bàn");
            dgv.Columns.Add("Khach", "Khách");
            dgv.Columns.Add("GioVao", "Giờ vào");
            dgv.Columns.Add("GioRa", "Giờ ra");
            dgv.Columns.Add("TienBan", "Tiền bàn");
            dgv.Columns.Add("TienDV", "Dịch vụ");
            dgv.Columns.Add("Tong", "Tổng tiền");
            grid.Controls.Add(dgv);
        }

        private void LoadRevenue()
        {
            dgv.Rows.Clear();
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date.AddDays(1).AddTicks(-1);
            var list = LocalDatabase.Data.HoaDons.Where(x => x.GioRa >= from && x.GioRa <= to).OrderByDescending(x => x.GioRa).ToList();
            double total = 0;
            foreach (var h in list)
            {
                dgv.Rows.Add(h.MaHD, "Bàn " + h.MaBan, h.TenKhach, h.GioVao.ToString("dd/MM/yyyy HH:mm"), h.GioRa.ToString("dd/MM/yyyy HH:mm"), h.TienBan.ToString("N0"), h.TienDichVu.ToString("N0"), h.TongTien.ToString("N0"));
                total += h.TongTien;
            }
            lblTong.Text = "Tổng: " + total.ToString("N0", CultureInfo.InvariantCulture) + " VND";
            lblCount.Text = list.Count + " hóa đơn trong khoảng đã chọn";
        }
    }
}
