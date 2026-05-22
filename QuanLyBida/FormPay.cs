using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public partial class FormPay : Form
    {
        private double tongTien;
        private DataGridView dgv;
        private Label lblInfo;
        private Label lblTotal;

        public FormPay()
        {
            InitializeComponent();
        }

        private void FormPay_Load(object sender, EventArgs e)
        {
            LocalDatabase.Load();
            BuildUI();
            LoadBill();
        }

        private void BuildUI()
        {
            UITheme.ApplyForm(this, "Thanh toán - Billiard Pro");
            Width = 920; Height = 640;
            Controls.Clear();
            Panel header = new Panel { Dock = DockStyle.Top, Height = 90, BackColor = Color.FromArgb(8, 12, 16) };
            Controls.Add(header);
            header.Controls.Add(UITheme.Label("HÓA ĐƠN THANH TOÁN", 35, 18, 420, 34, 22, UITheme.Accent, true));
            header.Controls.Add(UITheme.Label("Tính tiền bàn theo thời gian chơi và dịch vụ phát sinh.", 38, 55, 650, 24, 10, UITheme.Muted, false));

            Panel bill = UITheme.Card(35, 120, 825, 400);
            Controls.Add(bill);
            lblInfo = UITheme.Label("", 20, 18, 760, 46, 11, UITheme.Gold, true);
            bill.Controls.Add(lblInfo);
            dgv = new DataGridView { Left = 20, Top = 78, Width = 785, Height = 260 };
            UITheme.StyleGrid(dgv);
            dgv.Columns.Add("NoiDung", "Nội dung");
            dgv.Columns.Add("SoLuong", "Số lượng/Giờ");
            dgv.Columns.Add("DonGia", "Đơn giá");
            dgv.Columns.Add("ThanhTien", "Thành tiền");
            bill.Controls.Add(dgv);
            lblTotal = UITheme.Label("Tổng: 0 VND", 475, 346, 330, 35, 18, UITheme.Accent, true);
            bill.Controls.Add(lblTotal);

            Button btnPay = UITheme.Button("XÁC NHẬN THANH TOÁN", 525, 545, 250, 48, UITheme.Accent);
            btnPay.Click += button2_Click;
            Button btnClose = UITheme.Button("ĐÓNG", 35, 545, 150, 48, Color.FromArgb(54, 64, 72));
            btnClose.Click += (s, e) => Close();
            Controls.AddRange(new Control[] { btnPay, btnClose });
        }

        private void LoadBill()
        {
            dgv.Rows.Clear();
            int maBan = AppState.CurrentTableId;
            var ban = LocalDatabase.Data.BanBidas.First(x => x.MaBan == maBan);
            var dat = LocalDatabase.Data.DatBans.FirstOrDefault(x => x.MaBan == maBan);
            tongTien = 0;
            if (dat == null)
            {
                lblInfo.Text = ban.TenBan + " hiện chưa có khách.";
                lblTotal.Text = "Tổng: 0 VND";
                return;
            }
            DateTime gioRa = DateTime.Now;
            double soGio = Math.Max(0.25, (gioRa - dat.GioBatDau).TotalHours);
            double tienBan = Math.Ceiling(soGio * 4) / 4 * ban.GiaTheoGio;
            tongTien += tienBan;
            lblInfo.Text = ban.TenBan + " | Khách: " + dat.TenKhach + " | Giờ vào: " + dat.GioBatDau.ToString("dd/MM/yyyy HH:mm") + " | Giờ ra: " + gioRa.ToString("HH:mm");
            dgv.Rows.Add("Tiền bàn", soGio.ToString("0.00") + " giờ", ban.GiaTheoGio.ToString("N0"), tienBan.ToString("N0"));
            foreach (var m in LocalDatabase.Data.MonAnTams.Where(x => x.MaBan == maBan).ToList())
            {
                dgv.Rows.Add(m.TenMon, m.SoLuong, m.Gia.ToString("N0"), m.ThanhTien.ToString("N0"));
                tongTien += m.ThanhTien;
            }
            lblTotal.Text = "Tổng: " + tongTien.ToString("N0", CultureInfo.InvariantCulture) + " VND";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int maBan = AppState.CurrentTableId;
            var ban = LocalDatabase.Data.BanBidas.First(x => x.MaBan == maBan);
            var dat = LocalDatabase.Data.DatBans.FirstOrDefault(x => x.MaBan == maBan);
            if (dat == null) { MessageBox.Show("Bàn này chưa có khách để thanh toán."); return; }
            DateTime gioRa = DateTime.Now;
            double soGio = Math.Max(0.25, (gioRa - dat.GioBatDau).TotalHours);
            double tienBan = Math.Ceiling(soGio * 4) / 4 * ban.GiaTheoGio;
            double tienDv = LocalDatabase.Data.MonAnTams.Where(x => x.MaBan == maBan).Sum(x => x.ThanhTien);
            LocalDatabase.Data.HoaDons.Add(new HoaDon { MaHD = LocalDatabase.NextHoaDonId(), MaBan = maBan, TenKhach = dat.TenKhach, GioVao = dat.GioBatDau, GioRa = gioRa, TienBan = tienBan, TienDichVu = tienDv, TongTien = tienBan + tienDv });
            LocalDatabase.Data.DatBans.Remove(dat);
            LocalDatabase.Data.MonAnTams.RemoveAll(x => x.MaBan == maBan);
            ban.TrangThai = "Trống";
            LocalDatabase.Save();
            MessageBox.Show("Thanh toán thành công! Tổng tiền: " + (tienBan + tienDv).ToString("N0") + " VND");
            Close();
        }

        private void btnDong_Click(object sender, EventArgs e) { Close(); }
    }
}
