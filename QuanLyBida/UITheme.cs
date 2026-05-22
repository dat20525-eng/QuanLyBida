using System;
using System.Drawing;
using System.Windows.Forms;

namespace Đồ_án_Wed
{
    public static class UITheme
    {
        public static readonly Color Bg = Color.FromArgb(10, 14, 18);
        public static readonly Color Panel = Color.FromArgb(18, 26, 33);
        public static readonly Color Panel2 = Color.FromArgb(25, 36, 45);
        public static readonly Color Accent = Color.FromArgb(0, 212, 170);
        public static readonly Color Gold = Color.FromArgb(238, 184, 80);
        public static readonly Color Danger = Color.FromArgb(230, 80, 80);
        public static readonly Color Text = Color.FromArgb(238, 244, 241);
        public static readonly Color Muted = Color.FromArgb(150, 164, 170);

        public static Font FontTitle(float size) { return new Font("Segoe UI", size, FontStyle.Bold); }
        public static Font FontText(float size, FontStyle style) { return new Font("Segoe UI", size, style); }

        public static void ApplyForm(Form f, string title)
        {
            f.Text = title;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.BackColor = Bg;
            f.ForeColor = Text;
            f.Font = FontText(10, FontStyle.Regular);
            f.MinimumSize = new Size(980, 620);
        }

        public static Panel Card(int x, int y, int w, int h)
        {
            return new Panel { Left = x, Top = y, Width = w, Height = h, BackColor = Panel, Padding = new Padding(18) };
        }

        public static System.Windows.Forms.Label Label(string text, int x, int y, int w, int h, float size, Color color, bool bold)
        {
            return new System.Windows.Forms.Label { Text = text, Left = x, Top = y, Width = w, Height = h, ForeColor = color, BackColor = Color.Transparent, Font = FontText(size, bold ? FontStyle.Bold : FontStyle.Regular) };
        }

        public static System.Windows.Forms.Button Button(string text, int x, int y, int w, int h, Color back)
        {
            System.Windows.Forms.Button b = new System.Windows.Forms.Button();
            b.Text = text;
            b.Left = x; b.Top = y; b.Width = w; b.Height = h;
            b.BackColor = back;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.Font = FontText(10, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            return b;
        }

        public static System.Windows.Forms.TextBox TextBox(int x, int y, int w)
        {
            System.Windows.Forms.TextBox t = new System.Windows.Forms.TextBox();
            t.Left = x; t.Top = y; t.Width = w; t.Height = 34;
            t.BackColor = Color.FromArgb(7, 11, 15);
            t.ForeColor = Text;
            t.BorderStyle = BorderStyle.FixedSingle;
            t.Font = FontText(11, FontStyle.Regular);
            return t;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = Panel;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(29, 43, 54);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Gold;
            dgv.ColumnHeadersDefaultCellStyle.Font = FontText(10, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(14, 22, 29);
            dgv.DefaultCellStyle.ForeColor = Text;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 100);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.GridColor = Color.FromArgb(35, 48, 58);
            dgv.RowHeadersVisible = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
        }

        public static System.Windows.Forms.Button TableButton(string text, int id, bool busy)
        {
            System.Windows.Forms.Button b = new System.Windows.Forms.Button();
            b.Tag = id;
            b.Text = text;
            b.Width = 158; b.Height = 92;
            b.Margin = new Padding(8);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 2;
            b.FlatAppearance.BorderColor = busy ? Danger : Accent;
            b.BackColor = busy ? Color.FromArgb(70, 28, 32) : Color.FromArgb(15, 48, 42);
            b.ForeColor = Text;
            b.Font = FontText(10, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            return b;
        }
    }
}
