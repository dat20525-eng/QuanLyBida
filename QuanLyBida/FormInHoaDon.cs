using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public class FormInHoaDon : Form
    {
        private DataGridView dgv;
        private TextBox txtPreview;
        private DateTimePicker dtpFrom, dtpTo;
        private HoaDon selected;

        public FormInHoaDon()
        {
            Load += (s, e) => { LocalDatabase.Load(); BuildUI(); LoadBills(); };
        }

        private void BuildUI()
        {
            UITheme.ApplyForm(this, "Report in hóa đơn - Billiard Pro");
            Width = 1160; Height = 720;
            Controls.Clear();
            Panel header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Color.FromArgb(8, 12, 16) };
            Controls.Add(header);
            header.Controls.Add(UITheme.Label("REPORT / IN HÓA ĐƠN", 35, 18, 520, 36, 22, UITheme.Accent, true));
            header.Controls.Add(UITheme.Label("Chọn hóa đơn đã thanh toán để xem mẫu in và gửi ra máy in.", 38, 55, 760, 24, 10, UITheme.Muted, false));
            Button btnClose = UITheme.Button("ĐÓNG", 1000, 25, 110, 42, Color.FromArgb(54, 64, 72)); btnClose.Click += (s, e) => Close();
            header.Controls.Add(btnClose);

            Panel filter = UITheme.Card(35, 120, 1070, 90);
            Controls.Add(filter);
            filter.Controls.Add(UITheme.Label("Từ", 20, 18, 50, 22, 10, UITheme.Muted, false));
            dtpFrom = new DateTimePicker { Left = 20, Top = 42, Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30) }; filter.Controls.Add(dtpFrom);
            filter.Controls.Add(UITheme.Label("Đến", 180, 18, 50, 22, 10, UITheme.Muted, false));
            dtpTo = new DateTimePicker { Left = 180, Top = 42, Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Today }; filter.Controls.Add(dtpTo);
            Button btnLoc = UITheme.Button("LỌC", 345, 36, 90, 36, UITheme.Accent); btnLoc.Click += (s, e) => LoadBills(); filter.Controls.Add(btnLoc);
            Button btnPrint = UITheme.Button("IN HÓA ĐƠN", 900, 30, 135, 42, UITheme.Gold); btnPrint.ForeColor = Color.FromArgb(18, 18, 18); btnPrint.Click += (s, e) => PrintSelected(); filter.Controls.Add(btnPrint);

            Panel left = UITheme.Card(35, 235, 650, 390);
            Controls.Add(left);
            dgv = new DataGridView { Left = 18, Top = 18, Width = 614, Height = 352 };
            UITheme.StyleGrid(dgv);
            dgv.Columns.Add("MaHD", "Mã HĐ"); dgv.Columns.Add("Ban", "Bàn"); dgv.Columns.Add("Khach", "Khách"); dgv.Columns.Add("GioRa", "Ngày thanh toán"); dgv.Columns.Add("Tong", "Tổng tiền");
            dgv.CellClick += Dgv_CellClick;
            left.Controls.Add(dgv);

            Panel right = UITheme.Card(710, 235, 395, 390);
            Controls.Add(right);
            right.Controls.Add(UITheme.Label("MẪU HÓA ĐƠN", 18, 16, 220, 28, 14, UITheme.Gold, true));
            txtPreview = new TextBox { Left = 18, Top = 52, Width = 358, Height = 318, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, BackColor = Color.FromArgb(7, 11, 15), ForeColor = UITheme.Text, Font = new Font("Consolas", 10) };
            right.Controls.Add(txtPreview);
        }

        private void LoadBills()
        {
            dgv.Rows.Clear(); txtPreview.Clear(); selected = null;
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date.AddDays(1).AddTicks(-1);
            foreach (var h in LocalDatabase.Data.HoaDons.Where(x => x.GioRa >= from && x.GioRa <= to).OrderByDescending(x => x.GioRa))
                dgv.Rows.Add(h.MaHD, "Bàn " + h.MaBan, h.TenKhach, h.GioRa.ToString("dd/MM/yyyy HH:mm"), h.TongTien.ToString("N0"));
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells[0].Value);
            selected = LocalDatabase.Data.HoaDons.FirstOrDefault(x => x.MaHD == id);
            txtPreview.Text = BuildInvoiceText(selected);
        }

        private string BuildInvoiceText(HoaDon h)
        {
            if (h == null) return "";
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("        BILLIARD PRO");
            sb.AppendLine("================================");
            sb.AppendLine("HÓA ĐƠN THANH TOÁN #" + h.MaHD);
            sb.AppendLine("Bàn: " + h.MaBan);
            sb.AppendLine("Khách: " + h.TenKhach);
            sb.AppendLine("Giờ vào: " + h.GioVao.ToString("dd/MM/yyyy HH:mm"));
            sb.AppendLine("Giờ ra : " + h.GioRa.ToString("dd/MM/yyyy HH:mm"));
            sb.AppendLine("--------------------------------");
            sb.AppendLine("Tiền bàn : " + h.TienBan.ToString("N0", CultureInfo.InvariantCulture) + " VND");
            sb.AppendLine("Dịch vụ   : " + h.TienDichVu.ToString("N0", CultureInfo.InvariantCulture) + " VND");
            sb.AppendLine("--------------------------------");
            sb.AppendLine("TỔNG CỘNG : " + h.TongTien.ToString("N0", CultureInfo.InvariantCulture) + " VND");
            sb.AppendLine("================================");
            sb.AppendLine("Cảm ơn quý khách!");
            return sb.ToString();
        }

        private void PrintSelected()
        {
            if (selected == null) { MessageBox.Show("Chọn hóa đơn cần in."); return; }
            PrintDocument pd = new PrintDocument();
            pd.PrintPage += (s, e) => e.Graphics.DrawString(BuildInvoiceText(selected), new Font("Consolas", 11), Brushes.Black, 40, 40);
            PrintPreviewDialog dlg = new PrintPreviewDialog { Document = pd, Width = 900, Height = 700 };
            dlg.ShowDialog();
        }
    }
}
