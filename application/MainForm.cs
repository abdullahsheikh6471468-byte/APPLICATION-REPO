using System;
using System.Drawing;
using System.Windows.Forms;

namespace YadgaarEvents
{
    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "Yaadgar Event Planner";
            Size = new Size(900, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.BgCream;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Controls.Add(AppTheme.GoldLine());
            Controls.Add(AppTheme.TopBar());

            // Tagline
            var tag = new Label
            {
                Text = "✦   Making Every Moment Unforgettable   ✦",
                Font = new Font("Georgia", 12f, FontStyle.Italic),
                ForeColor = AppTheme.Gold,
                AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Size = new Size(900, 32), Location = new Point(0, 108)
            };
            Controls.Add(tag);

            // Decorative gold divider
            var div = new Panel { BackColor = AppTheme.Gold, Size = new Size(200, 1), Location = new Point(350, 148) };
            Controls.Add(div);

            // Portal cards
            BuildCard(50, 162, "⚙", "Admin Portal",
                "Manage bookings, users\nand all event operations",
                "Enter Admin Panel", AppTheme.NavBlack, AppTheme.Gold,
                () => Launch(new AdminLoginForm()));

            BuildCard(490, 162, "🎉", "Customer Portal",
                "Register, login and book\nyour dream event today",
                "Login / Sign Up", AppTheme.Gold, Color.White,
                () => Launch(new CustomerLoginForm()));

            // Footer
            var foot = new Label
            {
                Text = "© 2025  Yaadgar Event Planner  •  Lahore, Pakistan",
                Font = AppTheme.FSmall, ForeColor = AppTheme.TextMuted,
                AutoSize = false, TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(900, 24), Location = new Point(0, 572)
            };
            Controls.Add(foot);
        }

        private void BuildCard(int x, int y, string emoji, string title,
            string desc, string btnText, Color btnBack, Color btnFore, Action onClick)
        {
            int w = 340, h = 370;
            var card = AppTheme.Card(w, h);
            card.Location = new Point(x, y);

            var ico = new Label { Text = emoji, Font = new Font("Segoe UI Emoji", 36f), AutoSize = true };
            ico.Location = new Point((w - ico.PreferredWidth) / 2, 24);

            var ttl = new Label
            {
                Text = title, Font = new Font("Georgia", 16f, FontStyle.Bold),
                ForeColor = AppTheme.TextDark, AutoSize = true
            };
            ttl.Location = new Point((w - ttl.PreferredWidth) / 2, 95);

            var goldBar = new Panel { BackColor = AppTheme.Gold, Size = new Size(52, 3) };
            goldBar.Location = new Point((w - 52) / 2, 126);

            var dsc = new Label
            {
                Text = desc, Font = new Font("Segoe UI", 10f), ForeColor = AppTheme.TextMuted,
                TextAlign = ContentAlignment.MiddleCenter, Size = new Size(w - 40, 52),
                Location = new Point(20, 140)
            };

            var btn = AppTheme.Btn(btnText, btnBack, btnFore, 250, 46);
            btn.Location = new Point((w - 250) / 2, 230);
            btn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btn.Click += (s, e) => onClick();

            // Hover card lift
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(252, 250, 245);
            card.MouseLeave += (s, e) => card.BackColor = AppTheme.BgCard;

            card.Controls.AddRange(new Control[] { ico, ttl, goldBar, dsc, btn });
            Controls.Add(card);
        }

        private void Launch(Form f)
        {
            f.Show(); Hide();
            f.FormClosed += (s, e) => Show();
        }
    }
}
