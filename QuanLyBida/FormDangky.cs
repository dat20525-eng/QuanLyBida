using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public partial class FormDangky : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;
        private TextBox txtConfirm;

        public FormDangky()
        {
            InitializeComponent();
            Load += FormDangky_Load;
        }

        private void FormDangky_Load(object sender, EventArgs e)
        {
            BuildUI();
        }

        private void BuildUI()
        {
            UITheme.ApplyForm(this, "Đăng ký - Billiard Pro");
            Width = 760; Height = 540; MinimumSize = new Size(760,540);
            Controls.Clear();
            Panel card = UITheme.Card(210, 60, 340, 400);
            Controls.Add(card);
            card.Controls.Add(UITheme.Label("TẠO TÀI KHOẢN", 20, 24, 280, 35, 20, UITheme.Accent, true));
            card.Controls.Add(UITheme.Label("Tài khoản", 20, 84, 240, 22, 10, UITheme.Muted, false));
            txtUser = UITheme.TextBox(20, 108, 285); card.Controls.Add(txtUser);
            card.Controls.Add(UITheme.Label("Mật khẩu", 20, 158, 240, 22, 10, UITheme.Muted, false));
            txtPass = UITheme.TextBox(20, 182, 285); txtPass.PasswordChar='*'; card.Controls.Add(txtPass);
            card.Controls.Add(UITheme.Label("Nhập lại mật khẩu", 20, 232, 240, 22, 10, UITheme.Muted, false));
            txtConfirm = UITheme.TextBox(20, 256, 285); txtConfirm.PasswordChar='*'; card.Controls.Add(txtConfirm);
            Button create = UITheme.Button("ĐĂNG KÝ", 20, 314, 285, 44, UITheme.Accent); create.Click += button2_Click;
            Button back = UITheme.Button("QUAY LẠI ĐĂNG NHẬP", 20, 364, 285, 36, Color.FromArgb(54,64,72)); back.Click += (s,e)=>{ new FormDangNhap().Show(); Hide(); };
            card.Controls.Add(create); card.Controls.Add(back);
        }

        private void label3_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }

        private void button2_Click(object sender, EventArgs e)
        {
            LocalDatabase.Load();
            string username = (txtUser != null ? txtUser.Text : textBox1.Text).Trim();
            string pass = (txtPass != null ? txtPass.Text : textBox2.Text).Trim();
            string confirm = (txtConfirm != null ? txtConfirm.Text : textBox3.Text).Trim();
            if (username == "" || pass == "") { MessageBox.Show("Vui lòng nhập tên tài khoản và mật khẩu!"); return; }
            if (pass != confirm) { MessageBox.Show("Mật khẩu nhập lại không khớp!"); return; }
            if (LocalDatabase.Data.TaiKhoans.Any(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase))) { MessageBox.Show("Tên tài khoản đã tồn tại!"); return; }
            LocalDatabase.Data.TaiKhoans.Add(new TaiKhoan { Id = LocalDatabase.NextAccountId(), Username = username, Password = pass, Role = "NhanVien" });
            LocalDatabase.Save();
            MessageBox.Show("Đăng ký thành công. Bạn có thể đăng nhập ngay.");
            new FormDangNhap().Show(); Hide();
        }
    }
}
