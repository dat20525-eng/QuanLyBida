using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public partial class FormQuanLyBanBida : Form
    {
        private int selectedTable = 1;
        private Label lblSelectedTable;
        private Label lblTableInfo;
        private Label lblServiceTotalLabel;
        private FlowLayoutPanel tablePanel;
        private DataGridView dgvFood;
        private ComboBox cboFood;
        private ComboBox cboPrice;
        private NumericUpDown runtimeNumQty;

        public FormQuanLyBanBida()
        {
            InitializeComponent();
        }

        private void FormQuanLyBanBida_Load(object sender, EventArgs e)
        {
            LocalDatabase.Load();
            BuildUI();
            RefreshAll();
        }

        private void BuildUI()
        {
            UITheme.ApplyForm(this, "Quản lý bàn bida - Billiard Pro");
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1180, 720);
            Controls.Clear();

            Panel header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(8, 12, 16) };
            Controls.Add(header);
            header.Controls.Add(UITheme.Label("QUẢN LÝ BÀN & DỊCH VỤ", 35, 18, 540, 36, 22, UITheme.Accent, true));
            header.Controls.Add(UITheme.Label("Chọn bàn, thêm dịch vụ, xem trạng thái và chuyển sang thanh toán nhanh.", 38, 55, 760, 24, 10, UITheme.Muted, false));
            Button btnBack = UITheme.Button("ĐÓNG", 980, 25, 120, 42, Color.FromArgb(54,64,72)); btnBack.Click += (s,e) => Close();
            header.Controls.Add(btnBack);

            Panel map = UITheme.Card(28, 120, 445, 520);
            Controls.Add(map);
            map.Controls.Add(UITheme.Label("MODULE BÀN", 20, 16, 250, 30, 15, UITheme.Text, true));
            map.Controls.Add(UITheme.Label("Bấm vào bàn để xử lý dịch vụ.", 22, 48, 330, 24, 10, UITheme.Muted, false));
            tablePanel = new FlowLayoutPanel { Left = 18, Top = 84, Width = 405, Height = 410, BackColor = UITheme.Panel, AutoScroll = true };
            map.Controls.Add(tablePanel);

            Panel info = UITheme.Card(500, 120, 620, 158);
            Controls.Add(info);
            lblSelectedTable = UITheme.Label("Đang chọn: Bàn 1", 20, 16, 400, 30, 15, UITheme.Gold, true);
            lblTableInfo = UITheme.Label("", 20, 50, 570, 38, 10, UITheme.Muted, false);

            // Đặt 2 nút trong vùng an toàn bên trái để không bị cắt chữ khi chạy ở DPI cao.
            Button btnBookNow = UITheme.Button("ĐẶT BÀN", 20, 100, 180, 42, UITheme.Gold);
            btnBookNow.ForeColor = Color.FromArgb(20, 20, 20);
            btnBookNow.Click += btnBookNow_Click;

            Button btnPayNow = UITheme.Button("THANH TOÁN", 220, 100, 190, 42, UITheme.Accent);
            btnPayNow.Click += btnPay_Click;

            info.Controls.AddRange(new Control[] { lblSelectedTable, lblTableInfo, btnBookNow, btnPayNow });

            Panel add = UITheme.Card(500, 288, 620, 135);
            Controls.Add(add);
            add.Controls.Add(UITheme.Label("THÊM DỊCH VỤ", 20, 12, 250, 26, 13, UITheme.Text, true));
            add.Controls.Add(UITheme.Label("Tên món", 20, 48, 100, 22, 9, UITheme.Muted, false));
            cboFood = CreateComboBox(20, 72, 230);
            add.Controls.Add(cboFood);
            add.Controls.Add(UITheme.Label("Giá", 250, 48, 100, 22, 9, UITheme.Muted, false));
            cboPrice = CreateComboBox(270, 72, 110);
            add.Controls.Add(cboPrice);
            add.Controls.Add(UITheme.Label("SL", 380, 48, 60, 22, 9, UITheme.Muted, false));
            runtimeNumQty = new NumericUpDown { Left = 400, Top = 72, Width = 60, Height = 30, Minimum = 1, Maximum = 99, Value = 1, BackColor = Color.FromArgb(7,11,15), ForeColor = UITheme.Text };
            add.Controls.Add(runtimeNumQty);
            Button btnAdd = UITheme.Button("THÊM", 485, 68, 100, 38, UITheme.Gold); btnAdd.ForeColor = Color.FromArgb(20,20,20); btnAdd.Click += btnAddFood_Click;
            add.Controls.Add(btnAdd);
            LoadFoodCombos();

            Panel gridCard = UITheme.Card(500, 445, 620, 195);
            Controls.Add(gridCard);
            gridCard.Controls.Add(UITheme.Label("DANH SÁCH DỊCH VỤ", 18, 12, 250, 28, 13, UITheme.Text, true));
            lblServiceTotalLabel = UITheme.Label("0 đ", 410, 14, 170, 26, 12, UITheme.Gold, true);
            gridCard.Controls.Add(lblServiceTotalLabel);
            dgvFood = new DataGridView { Left = 18, Top = 48, Width = 584, Height = 125 };
            UITheme.StyleGrid(dgvFood);
            dgvFood.Columns.Add("TenMon", "Tên món");
            dgvFood.Columns.Add("Gia", "Giá");
            dgvFood.Columns.Add("SoLuong", "SL");
            dgvFood.Columns.Add("ThanhTien", "Thành tiền");
            gridCard.Controls.Add(dgvFood);
        }

        private ComboBox CreateComboBox(int x, int y, int w)
        {
            ComboBox c = new ComboBox();
            c.Left = x;
            c.Top = y;
            c.Width = w;
            c.Height = 34;
            c.BackColor = Color.FromArgb(7, 11, 15);
            c.ForeColor = UITheme.Text;
            c.FlatStyle = FlatStyle.Flat;
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Font = UITheme.FontText(11, FontStyle.Regular);
            return c;
        }

        private void LoadFoodCombos()
        {
            cboFood.Items.Clear();
            cboFood.Items.AddRange(new object[] { "Coca Cola", "Pepsi", "Sting", "7Up", "Nước suối", "Mì ly", "Snack", "Khăn lạnh" });

            cboPrice.Items.Clear();
            cboPrice.Items.AddRange(new object[] { "5000", "10000", "12000", "15000", "20000", "25000" });

            cboFood.SelectedIndexChanged += cboFood_SelectedIndexChanged;
            cboFood.SelectedIndex = 0;
            cboPrice.SelectedIndex = 1;
        }

        private void cboFood_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cboFood.Text)
            {
                case "Khăn lạnh":
                    cboPrice.Text = "5000";
                    break;
                case "Nước suối":
                case "Coca Cola":
                case "Pepsi":
                case "7Up":
                    cboPrice.Text = "10000";
                    break;
                case "Sting":
                case "Snack":
                    cboPrice.Text = "15000";
                    break;
                case "Mì ly":
                    cboPrice.Text = "20000";
                    break;
            }
        }

        private void TableButton_Click(object sender, EventArgs e)
        {
            selectedTable = (int)((Button)sender).Tag;
            AppState.CurrentTableId = selectedTable;
            RefreshAll();
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            string tenMon = cboFood.Text.Trim();
            double gia;
            if (tenMon == "") { MessageBox.Show("Nhập tên món/dịch vụ."); return; }
            if (!double.TryParse(cboPrice.Text.Trim(), out gia) || gia <= 0) { MessageBox.Show("Giá không hợp lệ."); return; }
            LocalDatabase.Data.MonAnTams.Add(new MonAnTam { MaBan = selectedTable, TenMon = tenMon, Gia = gia, SoLuong = (int)runtimeNumQty.Value });
            LocalDatabase.Save();
            cboFood.SelectedIndex = 0; cboPrice.SelectedIndex = 1; runtimeNumQty.Value = 1;
            RefreshAll();
        }

        private void RefreshAll()
        {
            RefreshTableButtons();
            RefreshFoodGrid();
            var ban = LocalDatabase.Data.BanBidas.First(x => x.MaBan == selectedTable);
            var dat = LocalDatabase.Data.DatBans.FirstOrDefault(x => x.MaBan == selectedTable);
            lblSelectedTable.Text = "Đang chọn: " + ban.TenBan;
            lblTableInfo.Text = dat == null ? "Trạng thái: " + ban.TrangThai + " | Giá: " + ban.GiaTheoGio.ToString("N0") + "đ/giờ" : "Khách: " + dat.TenKhach + " | SĐT: " + dat.SDT + " | Giờ vào: " + dat.GioBatDau.ToString("dd/MM/yyyy HH:mm") + " | Giá: " + ban.GiaTheoGio.ToString("N0") + "đ/giờ";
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
                b.Width = 180; b.Height = 78;
                if (ban.MaBan == selectedTable) b.FlatAppearance.BorderColor = UITheme.Gold;
                b.Click += TableButton_Click;
                tablePanel.Controls.Add(b);
            }
        }

        private void RefreshFoodGrid()
        {
            if (dgvFood == null) return;
            dgvFood.Rows.Clear();
            double total = 0;
            foreach (var m in LocalDatabase.Data.MonAnTams.Where(x => x.MaBan == selectedTable).ToList())
            {
                dgvFood.Rows.Add(m.TenMon, m.Gia.ToString("N0"), m.SoLuong, m.ThanhTien.ToString("N0"));
                total += m.ThanhTien;
            }
            lblServiceTotalLabel.Text = "Tổng dịch vụ: " + total.ToString("N0", CultureInfo.InvariantCulture) + " đ";
        }

        private void btnBookNow_Click(object sender, EventArgs e)
        {
            AppState.CurrentTableId = selectedTable;
            using (var f = new frmDatban())
            {
                f.ShowDialog();
            }
            LocalDatabase.Load();
            RefreshAll();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            AppState.CurrentTableId = selectedTable;
            new FormPay().ShowDialog();
            LocalDatabase.Load();
            RefreshAll();
        }
    }
}
