using System;
using System.Drawing;
using System.Windows.Forms;

namespace YadgaarEvents
{
    public class CustomerLoginForm : Form
    {
        private TextBox _txEmail, _txPass;
        private Label   _lblStatus;
        private readonly UserService _us = new UserService();

        public CustomerLoginForm()
        {
            Text = "Customer Login — Yaadgar Event Planner";
            Size = new Size(500, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.BgCream;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Controls.Add(AppTheme.GoldLine());
            Controls.Add(AppTheme.TopBar());

            var card = AppTheme.Card(380, 360);
            card.Location = new Point(58, 108);

            int lx = 28, iw = 324, cy = 22;

            var head = new Label { Text = "Customer Login", Font = new Font("Georgia",17f,FontStyle.Bold), ForeColor = AppTheme.TextDark, AutoSize = true, Location = new Point(lx, cy) }; cy += 32;
            var bar  = new Panel { BackColor = AppTheme.Gold, Size = new Size(48, 3), Location = new Point(lx, cy) }; cy += 20;

            var le = AppTheme.Lbl("EMAIL ADDRESS", AppTheme.TextMuted); le.Location = new Point(lx, cy); cy += 20;
            _txEmail = AppTheme.Input(); _txEmail.Location = new Point(lx, cy); _txEmail.Width = iw; cy += 44;

            var lp = AppTheme.Lbl("PASSWORD", AppTheme.TextMuted); lp.Location = new Point(lx, cy); cy += 20;
            _txPass = AppTheme.Input(pass:true); _txPass.Location = new Point(lx, cy); _txPass.Width = iw; cy += 52;

            var btn = AppTheme.Btn("Login", AppTheme.Gold, Color.White, iw, 44);
            btn.Location = new Point(lx, cy);
            btn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btn.Click += Login_Click;
            _txPass.KeyDown += (s,e) => { if (e.KeyCode == Keys.Enter) Login_Click(null,null); };

            // Register row
            cy += 58;
            var noAcc = AppTheme.Lbl("Don't have an account?", AppTheme.TextMuted, AppTheme.FSmall);
            noAcc.Location = new Point(lx, cy);
            var regLink = new LinkLabel { Text = "Register here", Font = new Font("Segoe UI",9f,FontStyle.Bold), AutoSize = true, Location = new Point(172, cy) };
            regLink.LinkColor = AppTheme.Gold; regLink.ActiveLinkColor = AppTheme.GoldDark;
            regLink.Click += (s,e) => new CustomerRegisterForm().ShowDialog(this);

            card.Controls.AddRange(new Control[] { head, bar, le, _txEmail, lp, _txPass, btn, noAcc, regLink });
            Controls.Add(card);

            _lblStatus = AppTheme.StatusLbl();
            _lblStatus.Location = new Point(58, 482);
            Controls.Add(_lblStatus);

            // Back button
            var back = AppTheme.BtnOutline("← Back to Home", 140, 34);
            back.Location = new Point(58, 514);
            back.Click += (s,e) => Close();
            Controls.Add(back);
        }

        private void Login_Click(object s, EventArgs e)
        {
            string email = _txEmail.Text.Trim();
            string pass  = _txPass.Text;
            if (string.IsNullOrEmpty(email)||string.IsNullOrEmpty(pass))
            { SetStatus("Please enter email and password.", AppTheme.Danger); return; }
            try
            {
                var u = _us.LoginGetUser(email, pass);
                if (u != null)
                {
                    SetStatus("Login successful!", AppTheme.Success);
                    var dash = new CustomerDashboardForm(u);
                    dash.Show(); Hide();
                    dash.FormClosed += (s2,e2) => { _txEmail.Clear(); _txPass.Clear(); SetStatus("",AppTheme.Gold); Show(); };
                }
                else SetStatus("Invalid email or password.", AppTheme.Danger);
            }
            catch(Exception ex){ SetStatus("DB error: "+ex.Message, AppTheme.Danger); }
        }

        private void SetStatus(string m, Color c) { _lblStatus.Text=m; _lblStatus.ForeColor=c; }
    }
}
