using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public partial class FormDangNhap : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;

        public FormDangNhap()
        {
            InitializeComponent();
        }

        private void FormDangNhap_Load(object sender, EventArgs e)
        {
            LocalDatabase.Load();
            BuildUI();
        }

        private void BuildUI()
        {
            UITheme.ApplyForm(this, "Đăng nhập - Billiard Pro");
            Width = 900; Height = 560; MinimumSize = new Size(900,560);
            Controls.Clear();
            Panel hero = new Panel { Dock = DockStyle.Left, Width = 470, BackColor = Color.FromArgb(8,12,16) };
            Controls.Add(hero);
            hero.Controls.Add(UITheme.Label("BILLIARD\nPRO", 55, 95, 330, 100, 32, UITheme.Accent, true));
            hero.Controls.Add(UITheme.Label("Hệ thống quản lý quán bida: đặt bàn, dịch vụ, thanh toán, doanh thu.", 58, 220, 330, 70, 12, UITheme.Muted, false));
            hero.Controls.Add(UITheme.Label("admin / 123\nnhanvien / 123", 58, 360, 330, 60, 12, UITheme.Gold, true));

            Panel card = UITheme.Card(525, 90, 310, 360);
            Controls.Add(card);
            card.Controls.Add(UITheme.Label("ĐĂNG NHẬP", 20, 24, 250, 35, 20, UITheme.Text, true));
            card.Controls.Add(UITheme.Label("Tài khoản", 20, 86, 240, 22, 10, UITheme.Muted, false));
            txtUser = UITheme.TextBox(20, 112, 255); txtUser.Text = "admin";
            card.Controls.Add(txtUser);
            card.Controls.Add(UITheme.Label("Mật khẩu", 20, 166, 240, 22, 10, UITheme.Muted, false));
            txtPass = UITheme.TextBox(20, 192, 255); txtPass.PasswordChar = '*'; txtPass.Text = "123";
            card.Controls.Add(txtPass);
            Button login = UITheme.Button("ĐĂNG NHẬP", 20, 250, 255, 46, UITheme.Accent); login.Click += button1_Click;
            Button reg = UITheme.Button("TẠO TÀI KHOẢN", 20, 306, 255, 40, Color.FromArgb(54,64,72)); reg.Click += button2_Click;
            card.Controls.Add(login); card.Controls.Add(reg);
            AcceptButton = login;
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            LocalDatabase.Load();
            string username = (txtUser != null ? txtUser.Text : textBox1.Text).Trim();
            string password = (txtPass != null ? txtPass.Text : textBox2.Text).Trim();
            var user = LocalDatabase.Data.TaiKhoans.FirstOrDefault(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && x.Password == password);
            if (user == null)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!\nTài khoản mẫu: admin / 123", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AppState.CurrentUser = user.Username; AppState.CurrentRole = user.Role;
            new FormMenu().Show(); Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new FormDangky().Show(); Hide();
        }
    }
}
