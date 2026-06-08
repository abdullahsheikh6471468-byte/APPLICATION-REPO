using System;
using System.Drawing;
using System.Windows.Forms;

namespace YadgaarEvents
{
    public class AdminLoginForm : Form
    {
        private TextBox _txUser, _txPass;
        private Label   _lblStatus;
        private readonly ValidationService _val = new ValidationService();

        public AdminLoginForm()
        {
            Text = "Admin Login — Yaadgar Event Planner";
            Size = new Size(500, 560);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.BgCream;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Controls.Add(AppTheme.GoldLine());
            Controls.Add(AppTheme.TopBar());

            // Card
            var card = AppTheme.Card(380, 340);
            card.Location = new Point(58, 108);

            int lx = 28, iw = 324, cy = 22;

            var head = new Label { Text = "Admin Sign In", Font = new Font("Georgia", 17f, FontStyle.Bold), ForeColor = AppTheme.TextDark, AutoSize = true, Location = new Point(lx, cy) }; cy += 32;
            var bar  = new Panel { BackColor = AppTheme.Gold, Size = new Size(48, 3), Location = new Point(lx, cy) }; cy += 20;

            var lu = AppTheme.Lbl("USERNAME", AppTheme.TextMuted); lu.Location = new Point(lx, cy); cy += 20;
            _txUser = AppTheme.Input(); _txUser.Location = new Point(lx, cy); _txUser.Width = iw; cy += 44;

            var lp = AppTheme.Lbl("PASSWORD", AppTheme.TextMuted); lp.Location = new Point(lx, cy); cy += 20;
            _txPass = AppTheme.Input(pass: true); _txPass.Location = new Point(lx, cy); _txPass.Width = iw; cy += 52;

            var btn = AppTheme.Btn("Login as Admin", AppTheme.NavBlack, AppTheme.Gold, iw, 44);
            btn.Location = new Point(lx, cy);
            btn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btn.Click += Login_Click;
            _txPass.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) Login_Click(null, null); };

            card.Controls.AddRange(new Control[] { head, bar, lu, _txUser, lp, _txPass, btn });
            Controls.Add(card);

            _lblStatus = AppTheme.StatusLbl();
            _lblStatus.Location = new Point(58, 462);
            Controls.Add(_lblStatus);

            // Back button
            var back = AppTheme.BtnOutline("← Back", 110, 34);
            back.Location = new Point(58, 494);
            back.Click += (s, e) => Close();
            Controls.Add(back);

            // Hint
            var hint = new Label { Text = "Default: admin / admin", Font = AppTheme.FSmall, ForeColor = AppTheme.TextMuted, AutoSize = true, Location = new Point(180, 502) };
            Controls.Add(hint);
        }

        private void Login_Click(object s, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txUser.Text) || string.IsNullOrWhiteSpace(_txPass.Text))
            { SetStatus("Please enter username and password.", AppTheme.Danger); return; }

            if (_val.IsValidAdminCredentials(_txUser.Text.Trim(), _txPass.Text.Trim()))
            {
                SetStatus("Access granted! Loading panel…", AppTheme.Success);
                var dash = new AdminDashboardForm();
                dash.Show(); Hide();
                dash.FormClosed += (s2, e2) => { _txUser.Clear(); _txPass.Clear(); SetStatus("", AppTheme.Gold); Show(); };
            }
            else SetStatus("Invalid username or password.", AppTheme.Danger);
        }

        private void SetStatus(string m, Color c) { _lblStatus.Text = m; _lblStatus.ForeColor = c; }
    }
}
