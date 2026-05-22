using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public partial class frmDatban : Form
    {
        private TextBox txtTenKhach;
        private TextBox txtSDT;
        private Label lblSelected;
        private Label lblHint;
        private FlowLayoutPanel tablePanel;
        private int selectedTable = 1;

        public frmDatban()
        {
            InitializeComponent();
            Load += frmDatban_Load;
        }

        private void frmDatban_Load(object sender, EventArgs e)
        {
            LocalDatabase.Load();
            BuildUI();
            RefreshTableButtons();
        }

        private void BuildUI()
        {
            UITheme.ApplyForm(this, "Đặt bàn bida - Billiard Pro");
            Width = 1160; Height = 720;
            Controls.Clear();

            Panel header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(8, 12, 16) };
            Controls.Add(header);
            header.Controls.Add(UITheme.Label("ĐẶT BÀN BIDA", 35, 18, 420, 36, 22, UITheme.Accent, true));
            header.Controls.Add(UITheme.Label("Chọn bàn trên sơ đồ, nhập thông tin khách và bấm Đặt bàn. Giao diện ưu tiên dễ nhìn, thao tác nhanh.", 38, 55, 780, 24, 10, UITheme.Muted, false));
            Button btnBack = UITheme.Button("VỀ TRANG CHỦ", 930, 25, 170, 42, Color.FromArgb(54, 64, 72));
            btnBack.Click += (s, e) => Close();
            header.Controls.Add(btnBack);

            Panel map = UITheme.Card(28, 120, 720, 520);
            Controls.Add(map);
            map.Controls.Add(UITheme.Label("SƠ ĐỒ BÀN", 20, 16, 250, 30, 16, UITheme.Text, true));
            map.Controls.Add(UITheme.Label("Mỗi bàn là một module trạng thái. Xanh = trống, đỏ = đang chơi.", 22, 48, 560, 24, 10, UITheme.Muted, false));
            tablePanel = new FlowLayoutPanel { Left = 20, Top = 88, Width = 675, Height = 395, BackColor = UITheme.Panel, AutoScroll = true };
            map.Controls.Add(tablePanel);

            Panel booking = UITheme.Card(780, 120, 335, 520);
            Controls.Add(booking);
            booking.Controls.Add(UITheme.Label("BẢNG ĐIỀU KHIỂN", 20, 16, 260, 30, 15, UITheme.Gold, true));
            lblSelected = UITheme.Label("Đang chọn: Bàn 1", 20, 62, 280, 30, 12, UITheme.Accent, true);
            booking.Controls.Add(lblSelected);
            booking.Controls.Add(UITheme.Label("Tên khách", 20, 115, 260, 22, 10, UITheme.Muted, false));
            txtTenKhach = UITheme.TextBox(20, 140, 285);
            booking.Controls.Add(txtTenKhach);
            booking.Controls.Add(UITheme.Label("Số điện thoại", 20, 190, 260, 22, 10, UITheme.Muted, false));
            txtSDT = UITheme.TextBox(20, 215, 285);
            booking.Controls.Add(txtSDT);
            booking.Controls.Add(UITheme.Label("Giá mặc định", 20, 268, 260, 22, 10, UITheme.Muted, false));
            booking.Controls.Add(UITheme.Label("50.000đ / giờ", 20, 292, 260, 34, 18, UITheme.Gold, true));
            lblHint = UITheme.Label("Sẵn sàng nhận bàn.", 20, 345, 285, 50, 10, UITheme.Muted, false);
            booking.Controls.Add(lblHint);
            Button btnBook = UITheme.Button("XÁC NHẬN ĐẶT BÀN", 20, 420, 285, 52, UITheme.Accent);
            btnBook.Click += btnDatBanNow_Click;
            booking.Controls.Add(btnBook);
        }

        private void TableButton_Click(object sender, EventArgs e)
        {
            selectedTable = (int)((Button)sender).Tag;
            var ban = LocalDatabase.Data.BanBidas.First(x => x.MaBan == selectedTable);
            lblSelected.Text = "Đang chọn: " + ban.TenBan;
            lblHint.Text = ban.TrangThai == "Đang chơi" ? "Bàn này đang có khách. Hãy chọn bàn trống hoặc qua Quản lý bàn để thanh toán." : "Bàn trống, có thể đặt ngay.";
            RefreshTableButtons();
        }

        private void btnDatBanNow_Click(object sender, EventArgs e)
        {
            string tenKhach = txtTenKhach.Text.Trim();
            if (tenKhach == "") { MessageBox.Show("Vui lòng nhập tên khách."); return; }
            var ban = LocalDatabase.Data.BanBidas.First(x => x.MaBan == selectedTable);
            if (ban.TrangThai == "Đang chơi") { MessageBox.Show("Bàn này đang có khách, hãy chọn bàn khác."); return; }
            LocalDatabase.Data.DatBans.Add(new DatBan { Id = LocalDatabase.NextDatBanId(), MaBan = selectedTable, TenKhach = tenKhach, SDT = txtSDT.Text.Trim(), GioBatDau = DateTime.Now });
            ban.TrangThai = "Đang chơi";
            LocalDatabase.Save();
            MessageBox.Show("Đặt " + ban.TenBan + " thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtTenKhach.Clear(); txtSDT.Clear();
            RefreshTableButtons();
        }

        private void RefreshTableButtons()
        {
            if (tablePanel == null) return;
            tablePanel.Controls.Clear();
            foreach (var ban in LocalDatabase.Data.BanBidas)
            {
                bool busy = ban.TrangThai == "Đang chơi";
                var dat = LocalDatabase.Data.DatBans.FirstOrDefault(x => x.MaBan == ban.MaBan);
                string sub = busy && dat != null ? dat.TenKhach : "Sẵn sàng";
                Button b = UITheme.TableButton(ban.TenBan + "\n" + (busy ? "● ĐANG CHƠI" : "● TRỐNG") + "\n" + sub, ban.MaBan, busy);
                if (ban.MaBan == selectedTable) b.FlatAppearance.BorderColor = UITheme.Gold;
                b.Click += TableButton_Click;
                tablePanel.Controls.Add(b);
            }
        }

        private void btnVeLai_Click(object sender, EventArgs e) { Close(); }
    }
}
