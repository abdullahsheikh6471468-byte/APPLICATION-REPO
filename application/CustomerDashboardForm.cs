using System;
using System.Drawing;
using System.Windows.Forms;

namespace YadgaarEvents
{
    public class CustomerDashboardForm : Form
    {
        private readonly User           _user;
        private readonly BookingService _bs = new BookingService();
        private DataGridView _gMine;
        private Label        _lblBookSt;

        private static readonly string[] Events  = { "Wedding","Walima","Birthday Party","Corporate Event","Mehndi Night","Engagement Ceremony","Anniversary","Baby Shower","Other" };
        private static readonly string[] Areas   = { "Lahore","Karachi","Islamabad","Rawalpindi","Faisalabad","Multan","Gujranwala","Peshawar","Other" };
        private static readonly string[] Timings = { "Morning  (9AM – 1PM)","Afternoon  (1PM – 5PM)","Evening  (5PM – 9PM)","Night  (9PM – 1AM)","Full Day" };

        public CustomerDashboardForm(User user)
        {
            _user = user;
            Text = $"Welcome, {user.Name} — Yaadgar";
            Size = new Size(1060, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = AppTheme.BgCream;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var topBar = AppTheme.TopBar();
            Controls.Add(AppTheme.GoldLine());
            Controls.Add(topBar);

            // Welcome badge
            var wlc = new Label
            {
                Text = $"👋  {user.Name}",
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = true, BackColor = Color.Transparent
            };
            topBar.Controls.Add(wlc);
            topBar.SizeChanged += (s,e) => wlc.Location = new Point(topBar.Width - wlc.Width - 18, (70-wlc.Height)/2);

            var tabs = new TabControl
            {
                Location = new Point(14, 98), Size = new Size(1028, 558),
                Font = AppTheme.FNav, DrawMode = TabDrawMode.OwnerDrawFixed, ItemSize = new Size(240, 40)
            };
            tabs.DrawItem += DrawTab;
            tabs.TabPages.Add(BookTab());
            tabs.TabPages.Add(MyBookingsTab());
            tabs.TabPages.Add(ProfileTab());
            Controls.Add(tabs);

            var logout = AppTheme.Btn("Logout", AppTheme.Danger, Color.White, 100, 34);
            logout.Location = new Point(946, 652);
            logout.Click += (s,e) => Close();
            Controls.Add(logout);
        }

        // ── Book Event Tab ────────────────────────────────────────────────
        private TabPage BookTab()
        {
            var pg = Page("🎉   Book an Event");
            var p  = new Panel { Dock=DockStyle.Fill, BackColor=AppTheme.BgCream, Padding=new Padding(20) };
            pg.Controls.Add(p);

            // LEFT: form card
            var form = AppTheme.Card(430, 450);
            form.Location = new Point(16, 10);

            int lx=22, iw=386, cy=18;
            var head = new Label { Text="Book Your Event", Font=new Font("Georgia",14f,FontStyle.Bold), ForeColor=AppTheme.TextDark, AutoSize=true, Location=new Point(lx,cy) }; cy+=28;
            var bar  = new Panel { BackColor=AppTheme.Gold, Size=new Size(48,3), Location=new Point(lx,cy) }; cy+=16;

            var ln = AppTheme.Lbl("YOUR NAME", AppTheme.TextMuted); ln.Location=new Point(lx,cy); cy+=18;
            var txN = AppTheme.Input(); txN.Text=_user.Name; txN.Enabled=false; txN.Location=new Point(lx,cy); txN.Width=iw; cy+=38;

            var lc = AppTheme.Lbl("CONTACT", AppTheme.TextMuted); lc.Location=new Point(lx,cy); cy+=18;
            var txC = AppTheme.Input(); txC.Text=_user.Phone; txC.Enabled=false; txC.Location=new Point(lx,cy); txC.Width=iw; cy+=38;

            var lev = AppTheme.Lbl("EVENT TYPE", AppTheme.TextMuted); lev.Location=new Point(lx,cy); cy+=18;
            var cbEv = AppTheme.Combo(Events); cbEv.Location=new Point(lx,cy); cbEv.Width=iw; cbEv.SelectedIndex=0; cy+=36;

            // Area + Timing side by side
            var la = AppTheme.Lbl("AREA / CITY", AppTheme.TextMuted); la.Location=new Point(lx,cy);
            var lt = AppTheme.Lbl("TIMING", AppTheme.TextMuted); lt.Location=new Point(228,cy); cy+=18;
            var cbA = AppTheme.Combo(Areas);   cbA.Location=new Point(lx,cy);  cbA.Width=190; cbA.SelectedIndex=0;
            var cbT = AppTheme.Combo(Timings); cbT.Location=new Point(228,cy); cbT.Width=190; cbT.SelectedIndex=0; cy+=38;

            var ld = AppTheme.Lbl("EVENT DATE", AppTheme.TextMuted); ld.Location=new Point(lx,cy); cy+=18;
            var dt = new DateTimePicker { Location=new Point(lx,cy), Width=iw, Font=AppTheme.FInput, MinDate=DateTime.Today }; cy+=44;

            var btn = AppTheme.Btn("✔  Confirm Booking", AppTheme.Gold, Color.White, 260, 44);
            btn.Location=new Point(lx,cy); btn.Font=new Font("Segoe UI",11f,FontStyle.Bold);
            btn.Click += (s,e) =>
            {
                var b = new Booking { Name=_user.Name, Contact=_user.Phone, EventName=cbEv.SelectedItem?.ToString()??"", Area=cbA.SelectedItem?.ToString()??"", Timing=cbT.SelectedItem?.ToString()??"", Date=dt.Value.ToString("dd/MM/yyyy") };
                try
                {
                    _bs.AddBooking(b);
                    SetSt(_lblBookSt,"✔  Booked! Check 'My Bookings' tab.",AppTheme.Success);
                    cbEv.SelectedIndex=0; cbA.SelectedIndex=0; cbT.SelectedIndex=0; dt.Value=DateTime.Today;
                    LoadMine();
                }
                catch(Exception ex){ SetSt(_lblBookSt,"Error: "+ex.Message, AppTheme.Danger); }
            };

            form.Controls.AddRange(new Control[]{ head,bar,ln,txN,lc,txC,lev,cbEv,la,lt,cbA,cbT,ld,dt,btn });
            p.Controls.Add(form);

            // RIGHT: info card
            var info = new Panel { BackColor=AppTheme.NavBlack, Size=new Size(310,450), Location=new Point(462,10) };
            info.Paint += (s,e) => e.Graphics.FillRectangle(new SolidBrush(AppTheme.Gold),0,0,310,5);

            var ih = new Label { Text="🎊  Our Packages", Font=new Font("Georgia",13f,FontStyle.Bold), ForeColor=AppTheme.Gold, AutoSize=true, Location=new Point(18,18) };
            var it = new Label
            {
                Text = "✦  Wedding & Walima\n     Full decor + catering\n\n" +
                       "✦  Birthday Parties\n     Themed setup + cake\n\n" +
                       "✦  Corporate Events\n     AV + seating\n\n" +
                       "✦  Mehndi & Engagement\n     Traditional decor + music\n\n" +
                       "──────────────────────\n" +
                       "All packages include:\n  📷 Photography\n  🌸 Flowers\n  🔊 Sound & Lighting",
                Font=new Font("Segoe UI",9f), ForeColor=Color.FromArgb(215,200,175),
                Location=new Point(18,52), Size=new Size(272,320), AutoSize=false
            };
            var ic = new Label { Text="📞  +92-XXX-XXXXXXX\n📧  yaadgar@events.pk", Font=AppTheme.FSmall, ForeColor=AppTheme.GoldLight, Location=new Point(18,385), AutoSize=true };
            info.Controls.AddRange(new Control[]{ ih,it,ic });
            p.Controls.Add(info);

            _lblBookSt = AppTheme.StatusLbl();
            _lblBookSt.Location=new Point(16,470); _lblBookSt.Width=760;
            p.Controls.Add(_lblBookSt);

            return pg;
        }

        // ── My Bookings Tab ───────────────────────────────────────────────
        private TabPage MyBookingsTab()
        {
            var pg = Page("📋   My Bookings");
            var p  = new Panel { Dock=DockStyle.Fill, BackColor=AppTheme.BgCream, Padding=new Padding(20) };
            pg.Controls.Add(p);

            var btnR = AppTheme.Btn("Refresh", AppTheme.NavBlack, Color.White, 110, 34); btnR.Location=new Point(0,2);
            var note = AppTheme.Lbl("Bookings for phone: "+_user.Phone, AppTheme.TextMuted, AppTheme.FSmall); note.Location=new Point(120,10);

            _gMine = AppTheme.Grid();
            foreach(var h in new[]{"Event Type","Area","Date","Timing","Contact"})
                _gMine.Columns.Add(h.Replace(" ","_"),h);

            var wrap = new Panel { Location=new Point(0,46), Size=new Size(1010,465) };
            wrap.Controls.Add(_gMine);

            btnR.Click += (s,e) => LoadMine();
            p.Controls.AddRange(new Control[]{ btnR,note,wrap });
            LoadMine();
            return pg;
        }

        // ── Profile Tab ───────────────────────────────────────────────────
        private TabPage ProfileTab()
        {
            var pg = Page("👤   My Profile");
            var p  = new Panel { Dock=DockStyle.Fill, BackColor=AppTheme.BgCream, Padding=new Padding(20) };
            pg.Controls.Add(p);

            var card = AppTheme.Card(400, 370); card.Location=new Point(16,10);
            int cy=18, lx=24, iw=352;
            var head = new Label { Text="Account Details", Font=new Font("Georgia",14f,FontStyle.Bold), ForeColor=AppTheme.TextDark, AutoSize=true, Location=new Point(lx,cy) }; cy+=28;
            var bar  = new Panel { BackColor=AppTheme.Gold, Size=new Size(48,3), Location=new Point(lx,cy) }; cy+=16;
            card.Controls.AddRange(new Control[]{head,bar});

            void PR(string label, string value)
            {
                var l = AppTheme.Lbl(label, AppTheme.TextMuted); l.Location=new Point(lx,cy); cy+=18;
                var t = AppTheme.Input(); t.Text=value; t.Enabled=false; t.Location=new Point(lx,cy); t.Width=iw; cy+=36;
                card.Controls.AddRange(new Control[]{l,t});
            }
            PR("FULL NAME",     _user.Name);
            PR("EMAIL ADDRESS", _user.Email);
            PR("PHONE NUMBER",  _user.Phone);
            PR("GENDER",        _user.Gender);
            PR("CNIC",          _user.CNIC);
            p.Controls.Add(card);

            // Stats
            int cnt=0; try{ cnt=_bs.GetByContact(_user.Phone).Count; }catch{}
            var sc = new Panel { BackColor=AppTheme.NavBlack, Size=new Size(230,180), Location=new Point(438,10) };
            sc.Paint += (s,e) => e.Graphics.FillRectangle(new SolidBrush(AppTheme.Gold),0,0,230,5);
            sc.Controls.Add(new Label { Text="Your Stats", Font=new Font("Georgia",12f,FontStyle.Bold), ForeColor=AppTheme.Gold, AutoSize=true, Location=new Point(16,18) });
            sc.Controls.Add(new Label { Text=cnt.ToString(), Font=new Font("Georgia",44f,FontStyle.Bold), ForeColor=Color.White, AutoSize=true, Location=new Point(80,50) });
            sc.Controls.Add(new Label { Text="Total Bookings", Font=AppTheme.FSmall, ForeColor=AppTheme.GoldLight, AutoSize=true, Location=new Point(58,115) });
            p.Controls.Add(sc);
            return pg;
        }

        // ── Helpers ───────────────────────────────────────────────────────
        private void LoadMine()
        {
            if (_gMine==null) return;
            _gMine.Rows.Clear();
            try{ _bs.GetByContact(_user.Phone).ForEach(b=>_gMine.Rows.Add(b.EventName,b.Area,b.Date,b.Timing,b.Contact)); }
            catch(Exception ex){ MessageBox.Show("DB: "+ex.Message); }
        }

        private TabPage Page(string t) => new TabPage(t){ BackColor=AppTheme.BgCream };
        private void SetSt(Label l, string m, Color c){ l.Text=m; l.ForeColor=c; }

        private void DrawTab(object s, DrawItemEventArgs e)
        {
            var tc = (TabControl)s;
            bool sel = e.Index==tc.SelectedIndex;
            e.Graphics.FillRectangle(new SolidBrush(sel?AppTheme.BgCard:AppTheme.TabInact),e.Bounds);
            if(sel) e.Graphics.FillRectangle(new SolidBrush(AppTheme.Gold),e.Bounds.X,e.Bounds.Bottom-3,e.Bounds.Width,3);
            var sf=new System.Drawing.StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center};
            e.Graphics.DrawString(tc.TabPages[e.Index].Text, new Font("Segoe UI",9f,sel?FontStyle.Bold:FontStyle.Regular),
                new SolidBrush(sel?AppTheme.TextDark:Color.White),e.Bounds,sf);
        }
    }
}
