using System;
using System.Drawing;
using System.Windows.Forms;

namespace YadgaarEvents
{
    public class CustomerRegisterForm : Form
    {
        private TextBox  _txName, _txCnic, _txPhone, _txEmail, _txPass, _txConfirm;
        private ComboBox _cbGender;
        private Label    _lblStatus;
        private readonly UserService       _us  = new UserService();
        private readonly ValidationService _val = new ValidationService();

        public CustomerRegisterForm()
        {
            Text = "Register — Yaadgar Event Planner";
            Size = new Size(540, 700);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = AppTheme.BgCream;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            Controls.Add(AppTheme.GoldLine());
            Controls.Add(AppTheme.TopBar());

            var card = AppTheme.Card(440, 510);
            card.Location = new Point(48, 100);

            int lx = 26, iw = 388, cy = 18;

            var head = new Label { Text = "Create Your Account", Font = new Font("Georgia",17f,FontStyle.Bold), ForeColor = AppTheme.TextDark, AutoSize = true, Location = new Point(lx, cy) }; cy += 30;
            var bar  = new Panel { BackColor = AppTheme.Gold, Size = new Size(48, 3), Location = new Point(lx, cy) }; cy += 18;

            // Row 1: Name + CNIC
            F(card,"FULL NAME",       lx,     cy, 186, ref _txName,    false);
            F(card,"CNIC (13 digits)", 224, cy, 190, ref _txCnic,    false); cy += 62;

            // Row 2: Phone + Gender
            F(card,"PHONE (11 digits)", lx,  cy, 186, ref _txPhone, false);
            var lgLabel = AppTheme.Lbl("GENDER", AppTheme.TextMuted); lgLabel.Location = new Point(224, cy);
            _cbGender = AppTheme.Combo(new[]{"Male","Female"});
            _cbGender.Location = new Point(224, cy+18); _cbGender.Width = 190; _cbGender.SelectedIndex = 0;
            card.Controls.AddRange(new Control[]{ lgLabel, _cbGender }); cy += 62;

            // Row 3: Email full width
            var le = AppTheme.Lbl("EMAIL ADDRESS", AppTheme.TextMuted); le.Location = new Point(lx, cy); cy += 18;
            _txEmail = AppTheme.Input(); _txEmail.Location = new Point(lx, cy); _txEmail.Width = iw; cy += 44;

            // Row 4: Password + Confirm
            F(card,"PASSWORD (min 8 chars)", lx,  cy, 186, ref _txPass,    true);
            F(card,"CONFIRM PASSWORD",       224, cy, 190, ref _txConfirm, true); cy += 62;

            var btn = AppTheme.Btn("Create Account", AppTheme.Gold, Color.White, iw, 44);
            btn.Location = new Point(lx, cy); btn.Font = new Font("Segoe UI",11f,FontStyle.Bold);
            btn.Click += Register_Click;

            card.Controls.AddRange(new Control[]{ head, bar, le, _txEmail, btn });
            Controls.Add(card);

            _lblStatus = AppTheme.StatusLbl();
            _lblStatus.Location = new Point(48, 622); _lblStatus.Width = 440;
            Controls.Add(_lblStatus);

            // ── BACK BUTTON (the missing fix) ──────────────────────────
            var back = AppTheme.BtnOutline("← Back to Login", 150, 34);
            back.Location = new Point(48, 652);
            back.Click += (s,e) => Close();
            Controls.Add(back);
        }

        private void F(Panel parent, string label, int x, int y, int w, ref TextBox target, bool pass)
        {
            var l = AppTheme.Lbl(label, AppTheme.TextMuted); l.Location = new Point(x, y);
            target = AppTheme.Input(pass); target.Location = new Point(x, y+18); target.Width = w;
            parent.Controls.AddRange(new Control[]{ l, target });
        }

        private void Register_Click(object s, EventArgs e)
        {
            string name  = _txName.Text.Trim();
            string cnic  = _txCnic.Text.Trim();
            string phone = _txPhone.Text.Trim();
            string gend  = _cbGender.SelectedItem?.ToString() ?? "";
            string email = _txEmail.Text.Trim();
            string pass  = _txPass.Text;
            string conf  = _txConfirm.Text;

            if (string.IsNullOrEmpty(name))    { S("Name is required.",              AppTheme.Danger); return; }
            if (!_val.IsValidCNIC(cnic))        { S("CNIC must be exactly 13 digits.",AppTheme.Danger); return; }
            if (!_val.IsValidPhone(phone))       { S("Phone must be exactly 11 digits.",AppTheme.Danger); return; }
            if (!_val.IsValidEmail(email))       { S("Invalid email address.",        AppTheme.Danger); return; }
            if (!_val.IsValidPassword(pass))     { S("Password min 8 characters.",    AppTheme.Danger); return; }
            if (pass != conf)                    { S("Passwords do not match.",        AppTheme.Danger); return; }

            try
            {
                if (_us.EmailExists(email)) { S("Email already registered. Please login.", AppTheme.Danger); return; }
                _us.SignUp(new User { Name=name,CNIC=cnic,Gender=gend,Phone=phone,Email=email,Password=pass });
                S("✔  Account created successfully!", AppTheme.Success);
                MessageBox.Show("Registration successful!\nYou can now login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch(Exception ex){ S("DB error: "+ex.Message, AppTheme.Danger); }
        }

        private void S(string m, Color c){ _lblStatus.Text=m; _lblStatus.ForeColor=c; }
    }
}
