using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public partial class FormMenu : Form
    {
        private Label lblStatus;
        private Label lblBusyValue;
        private Label lblEmptyValue;
        private Label lblRevenueValue;
        private FlowLayoutPanel tablePreview;

        public FormMenu()
        {
            InitializeComponent();
            Load += FormMenu_Load;
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
            LocalDatabase.Load();
            BuildUI();
        }

        private void BuildUI()
        {
            UITheme.ApplyForm(this, "BILLIARD PRO - Trang điều khiển");
            Width = 1180; Height = 720;
            Controls.Clear();

            Panel left = new Panel { Dock = DockStyle.Left, Width = 250, BackColor = Color.FromArgb(8, 12, 16), Padding = new Padding(18), AutoScroll = true };
            Controls.Add(left);
            left.Controls.Add(UITheme.Label("BILLIARD", 20, 28, 190, 38, 22, UITheme.Accent, true));
            left.Controls.Add(UITheme.Label("PRO CONTROL", 22, 66, 190, 24, 10, UITheme.Gold, true));
            left.Controls.Add(UITheme.Label("Người dùng: " + AppState.CurrentUser + "\nQuyền: " + AppState.CurrentRole, 22, 118, 190, 60, 10, UITheme.Muted, false));

            Button b1 = UITheme.Button("🟢  ĐẶT BÀN", 22, 210, 198, 54, UITheme.Accent); b1.Click += (s, e) => { new frmDatban().ShowDialog(); RefreshPreview(); };
            Button b2 = UITheme.Button("🎱  QUẢN LÝ BÀN", 22, 278, 198, 54, Color.FromArgb(37, 102, 188)); b2.Click += (s, e) => { new FormQuanLyBanBida().ShowDialog(); RefreshPreview(); };
            Button b3 = UITheme.Button("💰  DOANH THU", 22, 346, 198, 50, UITheme.Gold); b3.ForeColor = Color.FromArgb(18,18,18); b3.Click += (s, e) => new FormDoanhThu().ShowDialog();
            Button b5 = UITheme.Button("👥  NHÂN VIÊN", 22, 408, 198, 48, Color.FromArgb(37, 102, 188)); b5.Click += (s, e) => OpenAdminForm(new FormQuanLyNhanVien());
            Button b6 = UITheme.Button("📋  BẢNG LƯƠNG", 22, 466, 198, 48, Color.FromArgb(98, 80, 180)); b6.Click += (s, e) => OpenAdminForm(new FormBangLuong());
            Button b7 = UITheme.Button("🧾  IN HÓA ĐƠN", 22, 524, 198, 48, Color.FromArgb(70, 120, 95)); b7.Click += (s, e) => new FormInHoaDon().ShowDialog();
            Button b4 = UITheme.Button("↩  ĐĂNG XUẤT", 22, 588, 198, 44, Color.FromArgb(55, 63, 70)); b4.Click += (s, e) => { AppState.CurrentUser=""; AppState.CurrentRole=""; new FormDangNhap().Show(); Hide(); };
            if (AppState.CurrentRole != "Admin")
            {
                b5.Enabled = false; b5.Text = "🔒  NHÂN VIÊN"; b5.BackColor = Color.FromArgb(45, 50, 55);
                b6.Enabled = false; b6.Text = "🔒  BẢNG LƯƠNG"; b6.BackColor = Color.FromArgb(45, 50, 55);
            }
            left.Controls.AddRange(new Control[] { b1, b2, b3, b5, b6, b7, b4 });

            Panel top = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = UITheme.Bg, Padding = new Padding(35, 22, 35, 10) };
            Controls.Add(top);
            top.Controls.Add(UITheme.Label("TRUNG TÂM QUẢN LÝ QUÁN BIDA", 35, 22, 620, 34, 20, UITheme.Text, true));
            top.Controls.Add(UITheme.Label("Giao diện dashboard cơ giới hóa: theo dõi bàn, đặt bàn, dịch vụ, thanh toán và doanh thu.", 38, 58, 760, 24, 10, UITheme.Muted, false));
            lblStatus = UITheme.Label("", 820, 30, 300, 52, 11, UITheme.Gold, true);
            top.Controls.Add(lblStatus);

            Panel card1 = UITheme.Card(285, 130, 250, 110);
            Panel card2 = UITheme.Card(555, 130, 250, 110);
            Panel card3 = UITheme.Card(825, 130, 250, 110);
            Controls.AddRange(new Control[] { card1, card2, card3 });
            lblBusyValue = AddMetric(card1, "Bàn đang chơi", "0/0", UITheme.Accent);
            lblEmptyValue = AddMetric(card2, "Bàn trống", "0", UITheme.Gold);
            lblRevenueValue = AddMetric(card3, "Doanh thu hôm nay", "0đ", Color.FromArgb(90, 170, 255));

            Panel tableCard = UITheme.Card(285, 265, 790, 360);
            Controls.Add(tableCard);
            tableCard.Controls.Add(UITheme.Label("SƠ ĐỒ BÀN NHANH", 18, 16, 420, 30, 15, UITheme.Text, true));
            tableCard.Controls.Add(UITheme.Label("Xanh: bàn trống | Đỏ: đang chơi", 20, 46, 420, 24, 10, UITheme.Muted, false));
            tablePreview = new FlowLayoutPanel { Left = 15, Top = 82, Width = 750, Height = 250, BackColor = UITheme.Panel, AutoScroll = true };
            tableCard.Controls.Add(tablePreview);
            RefreshPreview();
        }

        private void OpenAdminForm(Form f)
        {
            if (AppState.CurrentRole != "Admin")
            {
                MessageBox.Show("Chức năng này chỉ dành cho tài khoản Admin.", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            f.ShowDialog();
        }

        private Label AddMetric(Panel p, string title, string value, Color c)
        {
            p.Controls.Add(UITheme.Label(title, 18, 16, 210, 24, 10, UITheme.Muted, false));
            Label valueLabel = UITheme.Label(value, 18, 46, 210, 38, 22, c, true);
            p.Controls.Add(valueLabel);
            return valueLabel;
        }

        private void RefreshPreview()
        {
            if (tablePreview == null) return;
            LocalDatabase.Load();
            tablePreview.Controls.Clear();
            foreach (var ban in LocalDatabase.Data.BanBidas)
            {
                bool busy = ban.TrangThai == "Đang chơi";
                Button b = UITheme.TableButton(ban.TenBan + "\n" + (busy ? "● ĐANG CHƠI" : "● TRỐNG"), ban.MaBan, busy);
                b.Width = 135; b.Height = 75;
                b.Click += (s, e) => { AppState.CurrentTableId = (int)((Button)s).Tag; new FormQuanLyBanBida().ShowDialog(); RefreshPreview(); };
                tablePreview.Controls.Add(b);
            }
            int busyCount = LocalDatabase.Data.BanBidas.Count(x => x.TrangThai == "Đang chơi");
            int totalTable = LocalDatabase.Data.BanBidas.Count;
            double todayRevenue = LocalDatabase.Data.HoaDons.Where(x => x.GioRa.Date == DateTime.Today).Sum(x => x.TongTien);

            if (lblBusyValue != null) lblBusyValue.Text = busyCount + "/" + totalTable;
            if (lblEmptyValue != null) lblEmptyValue.Text = (totalTable - busyCount).ToString();
            if (lblRevenueValue != null) lblRevenueValue.Text = todayRevenue.ToString("N0") + "đ";
            if (lblStatus != null) lblStatus.Text = "ONLINE\n" + busyCount + " bàn hoạt động";
        }

        private void doanhToolStripMenuItem_Click(object sender, EventArgs e) { new FormDoanhThu().ShowDialog(); }
        private void hệThốngToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void btnDatban_Click(object sender, EventArgs e) { new frmDatban().ShowDialog(); RefreshPreview(); }
        private void đăngNhậpToolStripMenuItem_Click(object sender, EventArgs e) { AppState.CurrentUser = ""; AppState.CurrentRole = ""; new FormDangNhap().Show(); Hide(); }
        private void btnQLBan_Click(object sender, EventArgs e) { new FormQuanLyBanBida().ShowDialog(); RefreshPreview(); }
    }
}
