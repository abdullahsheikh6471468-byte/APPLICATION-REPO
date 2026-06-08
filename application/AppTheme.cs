using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace YadgaarEvents
{
    public static class AppTheme
    {
        // ── Palette ───────────────────────────────────────────────────────
        public static Color BgCream   = Color.FromArgb(240, 234, 223);
        public static Color BgCard    = Color.FromArgb(255, 255, 255);
        public static Color NavBlack  = Color.FromArgb(12,  12,  12);
        public static Color Gold      = Color.FromArgb(196, 148,  40);
        public static Color GoldDark  = Color.FromArgb(155, 112,  18);
        public static Color GoldLight = Color.FromArgb(228, 190, 110);
        public static Color TextDark  = Color.FromArgb(18,   18,  18);
        public static Color TextMuted = Color.FromArgb(105,  88,  72);
        public static Color InputBg   = Color.FromArgb(252, 248, 243);
        public static Color Border    = Color.FromArgb(205, 188, 162);
        public static Color Success   = Color.FromArgb(28,  120,  50);
        public static Color Danger    = Color.FromArgb(185,  28,  28);
        public static Color TabActive = Color.FromArgb(255, 255, 255);
        public static Color TabInact  = Color.FromArgb(28,   28,  28);

        // ── Fonts ─────────────────────────────────────────────────────────
        public static Font FTitle  => new Font("Georgia",   24f, FontStyle.Bold);
        public static Font FBrand  => new Font("Georgia",   19f, FontStyle.Bold);
        public static Font FHeader => new Font("Segoe UI",  13f, FontStyle.Bold);
        public static Font FLabel  => new Font("Segoe UI",   9f, FontStyle.Bold);
        public static Font FInput  => new Font("Segoe UI",  10f, FontStyle.Regular);
        public static Font FBtn    => new Font("Segoe UI",  10f, FontStyle.Bold);
        public static Font FSmall  => new Font("Segoe UI",   8f, FontStyle.Regular);
        public static Font FNav    => new Font("Segoe UI",  10f, FontStyle.Bold);

        // ── Logo loader ───────────────────────────────────────────────────
        private static Image _logo;
        public static Image Logo
        {
            get
            {
                if (_logo != null) return _logo;
                // Look next to the .exe at runtime
                string[] candidates = {
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.jpg"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logo.jpeg"),
                    Path.Combine(Application.StartupPath, "logo.jpg"),
                    "logo.jpg"
                };
                foreach (var p in candidates)
                    if (File.Exists(p)) { _logo = Image.FromFile(p); return _logo; }
                return null;
            }
        }

        // ── TOP HEADER BAR ────────────────────────────────────────────────
        // Cream-coloured header so the logo blends perfectly (no black halo)
        // Gold divider line separates it from the form body
        public static Panel TopBar(string rightBadge = "")
        {
            // Outer wrapper docked to top — acts as background
            var wrapper = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 90,
                BackColor = BgCream          // matches logo background exactly
            };

            // Logo PictureBox — square crop centred on the floral Y
            var pic = new PictureBox
            {
                Size      = new Size(80, 80),
                Location  = new Point(14, 5),
                SizeMode  = PictureBoxSizeMode.Zoom,
                BackColor = BgCream,         // transparent-feel against cream
                Image     = Logo
            };

            // Vertical gold rule separating logo from text
            var rule = new Panel
            {
                BackColor = Gold,
                Size      = new Size(2, 56),
                Location  = new Point(102, 18)
            };

            // Brand name
            var brand = new Label
            {
                Text      = "YAADGAR",
                Font      = new Font("Georgia", 22f, FontStyle.Bold),
                ForeColor = NavBlack,        // black on cream — crisp
                AutoSize  = true,
                Location  = new Point(114, 14)
            };

            var sub = new Label
            {
                Text      = "EVENT PLANNER",
                Font      = new Font("Segoe UI", 9f, FontStyle.Regular),
                ForeColor = TextMuted,
                AutoSize  = true,
                Location  = new Point(116, 52)
            };

            wrapper.Controls.AddRange(new Control[] { pic, rule, brand, sub });

            // Optional right-side badge (e.g. "ADMIN PANEL")
            if (!string.IsNullOrEmpty(rightBadge))
            {
                var badge = new Label
                {
                    Text      = rightBadge,
                    Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                    ForeColor = Gold,
                    BackColor = NavBlack,
                    AutoSize  = true,
                    Padding   = new Padding(10, 5, 10, 5),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                wrapper.Controls.Add(badge);
                // Right-align once size is known
                wrapper.SizeChanged += (s, e) =>
                    badge.Location = new Point(wrapper.Width - badge.Width - 20, (90 - badge.Height) / 2);
                badge.Location = new Point(wrapper.Width - 160, 32);
            }

            return wrapper;
        }

        // Gold accent line (goes BELOW TopBar via DockStyle.Top stacking)
        public static Panel GoldLine() =>
            new Panel { Dock = DockStyle.Top, Height = 4, BackColor = Gold };

        // ── Card with gold top accent ──────────────────────────────────────
        public static Panel Card(int w, int h)
        {
            var p = new Panel { BackColor = BgCard, Size = new Size(w, h) };
            p.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(Gold), 0, 0, w, 5);
                e.Graphics.DrawRectangle(new Pen(Border, 1), 0, 0, w - 1, h - 1);
            };
            return p;
        }

        // Section heading with left gold bar
        public static void AddSectionHead(Panel parent, string text, int x, int y)
        {
            var bar = new Panel { BackColor = Gold, Size = new Size(4, 22), Location = new Point(x, y + 2) };
            var lbl = new Label
            {
                Text = text, Font = new Font("Georgia", 14f, FontStyle.Bold),
                ForeColor = TextDark, AutoSize = true, Location = new Point(x + 10, y)
            };
            parent.Controls.AddRange(new Control[] { bar, lbl });
        }

        // ── Control factories ─────────────────────────────────────────────
        public static Button Btn(string text, Color back, Color fore, int w = 150, int h = 40)
        {
            var b = new Button
            {
                Text = text, BackColor = back, ForeColor = fore,
                FlatStyle = FlatStyle.Flat, Font = FBtn,
                Size = new Size(w, h), Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            b.FlatAppearance.BorderColor = back == BgCard ? Border : GoldDark;
            b.FlatAppearance.BorderSize  = 1;
            var orig = back;
            b.MouseEnter += (s, e) => b.BackColor = Darken(orig, 20);
            b.MouseLeave += (s, e) => b.BackColor = orig;
            return b;
        }

        public static Button BtnOutline(string text, int w = 140, int h = 36)
        {
            var b = new Button
            {
                Text = text, BackColor = BgCard, ForeColor = TextDark,
                FlatStyle = FlatStyle.Flat, Font = FBtn,
                Size = new Size(w, h), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderColor = Border;
            b.FlatAppearance.BorderSize  = 1;
            b.MouseEnter += (s, e) => b.BackColor = BgCream;
            b.MouseLeave += (s, e) => b.BackColor = BgCard;
            return b;
        }

        public static TextBox Input(bool pass = false)
        {
            var t = new TextBox
            {
                BackColor = InputBg, ForeColor = TextDark, Font = FInput,
                BorderStyle = BorderStyle.FixedSingle, Height = 34
            };
            if (pass) t.PasswordChar = '●';
            return t;
        }

        public static Label Lbl(string text, Color? c = null, Font f = null) =>
            new Label { Text = text, ForeColor = c ?? TextDark, Font = f ?? FLabel, AutoSize = true };

        public static ComboBox Combo(string[] items)
        {
            var cb = new ComboBox
            {
                BackColor = InputBg, ForeColor = TextDark, Font = FInput,
                FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList
            };
            cb.Items.AddRange(items);
            return cb;
        }

        public static DataGridView Grid()
        {
            var g = new DataGridView
            {
                BackgroundColor = BgCard, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(225, 210, 185),
                RowHeadersVisible = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9f), Dock = DockStyle.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 38
            };
            g.ColumnHeadersDefaultCellStyle.BackColor          = NavBlack;
            g.ColumnHeadersDefaultCellStyle.ForeColor          = Gold;
            g.ColumnHeadersDefaultCellStyle.Font               = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = NavBlack;
            g.ColumnHeadersDefaultCellStyle.Alignment          = DataGridViewContentAlignment.MiddleLeft;
            g.DefaultCellStyle.BackColor          = BgCard;
            g.DefaultCellStyle.ForeColor          = TextDark;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(252, 238, 200);
            g.DefaultCellStyle.SelectionForeColor = TextDark;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 246, 239);
            g.RowTemplate.Height = 32;
            return g;
        }

        public static Label StatusLbl() =>
            new Label
            {
                AutoSize = false, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9f), Size = new Size(500, 26),
                BackColor = Color.Transparent
            };

        private static Color Darken(Color c, int a) =>
            Color.FromArgb(Math.Max(0, c.R - a), Math.Max(0, c.G - a), Math.Max(0, c.B - a));
    }
}
