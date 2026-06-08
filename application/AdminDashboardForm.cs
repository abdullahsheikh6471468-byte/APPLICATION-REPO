using System;
using System.Drawing;
using System.Windows.Forms;

namespace YadgaarEvents
{
    public class AdminDashboardForm : Form
    {
        private readonly BookingService _bs = new BookingService();
        private readonly UserService    _us = new UserService();
        private DataGridView _gBookings, _gUsers;

        public AdminDashboardForm()
        {
            Text = "Admin Dashboard — Yaadgar";
            Size = new Size(1120, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.BgCream;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Top bar with badge
            var topBar = AppTheme.TopBar("ADMIN PANEL");
            Controls.Add(AppTheme.GoldLine());
            Controls.Add(topBar);

            // Tabs
            var tabs = new TabControl
            {
                Location = new Point(16, 100), Size = new Size(1080, 555),
                Font = AppTheme.FNav, DrawMode = TabDrawMode.OwnerDrawFixed, ItemSize = new Size(210, 40)
            };
            tabs.DrawItem += DrawTab;
            tabs.TabPages.Add(BookingsTab());
            tabs.TabPages.Add(UsersTab());
            tabs.TabPages.Add(UpdateTab());
            tabs.TabPages.Add(DeleteTab());
            Controls.Add(tabs);

            var logout = AppTheme.Btn("Logout", AppTheme.Danger, Color.White, 100, 34);
            logout.Location = new Point(1000, 650);
            logout.Click += (s, e) => Close();
            Controls.Add(logout);
        }

        // ── Tab 1 ─────────────────────────────────────────────────────────
        private TabPage BookingsTab()
        {
            var pg = Page("📋   All Bookings");
            var p  = Pad(pg);

            var txSearch = AppTheme.Input(); txSearch.Location = new Point(0, 2); txSearch.Width = 260; txSearch.Font = AppTheme.FInput;
            var btnS  = AppTheme.Btn("Search", AppTheme.Gold, Color.White, 90, 34); btnS.Location = new Point(266, 2);
            var btnR  = AppTheme.Btn("Refresh All", AppTheme.NavBlack, Color.White, 120, 34); btnR.Location = new Point(362, 2);
            var lblSt = AppTheme.StatusLbl(); lblSt.Location = new Point(490, 6);

            _gBookings = AppTheme.Grid();
            foreach (var h in new[] { "Customer Name","Area","Contact","Event Date","Timing","Event Type" })
                _gBookings.Columns.Add(h.Replace(" ","_"), h);

            var wrap = new Panel { Location = new Point(0, 46), Size = new Size(1050, 460) };
            wrap.Controls.Add(_gBookings);

            btnR.Click += (s,e) => LoadBookings(null, lblSt);
            btnS.Click += (s,e) =>
            {
                string q = txSearch.Text.Trim().ToLower();
                _gBookings.Rows.Clear();
                var all = _bs.GetAllBookings();
                var res = string.IsNullOrEmpty(q) ? all : all.FindAll(b => b.Name.ToLower().Contains(q)||b.Contact.Contains(q));
                res.ForEach(b => _gBookings.Rows.Add(b.Name,b.Area,b.Contact,b.Date,b.Timing,b.EventName));
                lblSt.Text = $"{res.Count} record(s)"; lblSt.ForeColor = AppTheme.Gold;
            };

            p.Controls.AddRange(new Control[] { txSearch, btnS, btnR, lblSt, wrap });
            LoadBookings(null, lblSt);
            return pg;
        }

        // ── Tab 2 ─────────────────────────────────────────────────────────
        private TabPage UsersTab()
        {
            var pg = Page("👤   All Users");
            var p  = Pad(pg);

            var btnR = AppTheme.Btn("Refresh", AppTheme.NavBlack, Color.White, 120, 34); btnR.Location = new Point(0, 2);
            var lbl  = AppTheme.StatusLbl(); lbl.Location = new Point(130, 8);

            _gUsers = AppTheme.Grid();
            foreach (var h in new[] { "Name","CNIC","Gender","Phone","Email" })
                _gUsers.Columns.Add(h, h);

            var wrap = new Panel { Location = new Point(0, 46), Size = new Size(1050, 460) };
            wrap.Controls.Add(_gUsers);

            btnR.Click += (s,e) => LoadUsers(lbl);
            p.Controls.AddRange(new Control[] { btnR, lbl, wrap });
            LoadUsers(lbl);
            return pg;
        }

        // ── Tab 3 ─────────────────────────────────────────────────────────
        private TabPage UpdateTab()
        {
            var pg = Page("✏   Update Booking Date");
            var p  = Pad(pg);
            int cy = 10, lx = 10, iw = 340;

            AppTheme.AddSectionHead(p, "Update Booking Date", lx, cy); cy += 46;

            var lc = AppTheme.Lbl("CONTACT NUMBER", AppTheme.TextMuted); lc.Location = new Point(lx, cy); cy += 20;
            var txC = AppTheme.Input(); txC.Location = new Point(lx, cy); txC.Width = iw; cy += 44;

            var ld = AppTheme.Lbl("NEW DATE  (DD/MM/YYYY)", AppTheme.TextMuted); ld.Location = new Point(lx, cy); cy += 20;
            var txD = AppTheme.Input(); txD.Location = new Point(lx, cy); txD.Width = iw;
            txD.Text = DateTime.Today.ToString("dd/MM/yyyy"); cy += 52;

            var btn = AppTheme.Btn("Update Date", AppTheme.Gold, Color.White, 180, 44); btn.Location = new Point(lx, cy); cy += 60;
            var lbl = AppTheme.StatusLbl(); lbl.Location = new Point(lx, cy); lbl.Width = 600;

            btn.Click += (s,e) =>
            {
                if (string.IsNullOrWhiteSpace(txC.Text)||string.IsNullOrWhiteSpace(txD.Text))
                { lbl.Text="Fill all fields."; lbl.ForeColor=AppTheme.Danger; return; }
                try
                {
                    bool ok = _bs.UpdateBookingDate(txC.Text.Trim(), txD.Text.Trim());
                    lbl.Text = ok ? "✔  Date updated successfully!" : "✖  No booking found.";
                    lbl.ForeColor = ok ? AppTheme.Success : AppTheme.Danger;
                    if (ok) { txC.Clear(); LoadBookings(null, null); }
                }
                catch(Exception ex){ lbl.Text="Error: "+ex.Message; lbl.ForeColor=AppTheme.Danger; }
            };

            p.Controls.AddRange(new Control[]{ lc,txC,ld,txD,btn,lbl });
            return pg;
        }

        // ── Tab 4 ─────────────────────────────────────────────────────────
        private TabPage DeleteTab()
        {
            var pg = Page("🗑   Delete Booking");
            var p  = Pad(pg);
            int cy = 10, lx = 10, iw = 340;

            AppTheme.AddSectionHead(p, "Delete a Booking", lx, cy); cy += 46;

            var warn = new Label { Text = "⚠  This action is permanent and cannot be undone.", Font = new Font("Segoe UI",9f,FontStyle.Italic), ForeColor = AppTheme.Danger, AutoSize = true, Location = new Point(lx, cy) }; cy += 34;

            var lc = AppTheme.Lbl("CONTACT NUMBER", AppTheme.TextMuted); lc.Location = new Point(lx, cy); cy += 20;
            var txC = AppTheme.Input(); txC.Location = new Point(lx, cy); txC.Width = iw; cy += 52;

            var btn = AppTheme.Btn("Delete Booking", AppTheme.Danger, Color.White, 180, 44); btn.Location = new Point(lx, cy); cy += 60;
            var lbl = AppTheme.StatusLbl(); lbl.Location = new Point(lx, cy); lbl.Width = 600;

            btn.Click += (s,e) =>
            {
                if (string.IsNullOrWhiteSpace(txC.Text)){ lbl.Text="Enter contact."; lbl.ForeColor=AppTheme.Danger; return; }
                if (MessageBox.Show($"Delete booking for contact: {txC.Text.Trim()}?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)!=DialogResult.Yes) return;
                try
                {
                    bool ok = _bs.DeleteBooking(txC.Text.Trim());
                    lbl.Text = ok ? "✔  Booking deleted!" : "✖  No booking found.";
                    lbl.ForeColor = ok ? AppTheme.Success : AppTheme.Danger;
                    if (ok) { txC.Clear(); LoadBookings(null, null); }
                }
                catch(Exception ex){ lbl.Text="Error: "+ex.Message; lbl.ForeColor=AppTheme.Danger; }
            };

            p.Controls.AddRange(new Control[]{ warn,lc,txC,btn,lbl });
            return pg;
        }

        // ── Helpers ───────────────────────────────────────────────────────
        private void LoadBookings(string q, Label lbl)
        {
            if (_gBookings == null) return;
            _gBookings.Rows.Clear();
            try
            {
                var list = _bs.GetAllBookings();
                list.ForEach(b => _gBookings.Rows.Add(b.Name,b.Area,b.Contact,b.Date,b.Timing,b.EventName));
                if (lbl!=null){ lbl.Text=$"{list.Count} booking(s)"; lbl.ForeColor=AppTheme.Gold; }
            }
            catch(Exception ex){ if(lbl!=null){ lbl.Text="DB: "+ex.Message; lbl.ForeColor=AppTheme.Danger; } }
        }

        private void LoadUsers(Label lbl)
        {
            _gUsers.Rows.Clear();
            try
            {
                var list = _us.GetAllUsers();
                list.ForEach(u => _gUsers.Rows.Add(u.Name,u.CNIC,u.Gender,u.Phone,u.Email));
                lbl.Text=$"{list.Count} user(s)"; lbl.ForeColor=AppTheme.Gold;
            }
            catch(Exception ex){ lbl.Text="DB: "+ex.Message; lbl.ForeColor=AppTheme.Danger; }
        }

        private TabPage Page(string title) =>
            new TabPage(title) { BackColor = AppTheme.BgCream, Padding = new Padding(0) };

        private Panel Pad(TabPage pg)
        {
            var p = new Panel { Dock = DockStyle.Fill, BackColor = AppTheme.BgCream, Padding = new Padding(20) };
            pg.Controls.Add(p); return p;
        }

        private void DrawTab(object s, DrawItemEventArgs e)
        {
            var tc  = (TabControl)s;
            bool sel = e.Index == tc.SelectedIndex;
            var back = sel ? AppTheme.BgCard : AppTheme.TabInact;
            e.Graphics.FillRectangle(new SolidBrush(back), e.Bounds);
            if (sel) e.Graphics.FillRectangle(new SolidBrush(AppTheme.Gold), e.Bounds.X, e.Bounds.Bottom-3, e.Bounds.Width, 3);
            var sf = new System.Drawing.StringFormat { Alignment=StringAlignment.Center, LineAlignment=StringAlignment.Center };
            e.Graphics.DrawString(tc.TabPages[e.Index].Text, new Font("Segoe UI",9f,sel?FontStyle.Bold:FontStyle.Regular),
                new SolidBrush(sel ? AppTheme.TextDark : Color.White), e.Bounds, sf);
        }
    }
}
