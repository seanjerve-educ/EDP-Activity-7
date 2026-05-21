using System;
using System.Drawing;
using System.Windows.Forms;

namespace InfoSystem
{
    public class DashboardForm : Form
    {
        private string currentUser;
        private string currentFullName;
        private string currentRole;

        public DashboardForm() : this("admin", "System Administrator", "Admin") { }

        public DashboardForm(string username, string fullName, string role)
        {
            currentUser = username;
            currentFullName = fullName;
            currentRole = role;

            this.Text = "DermaClinic Information System";
            this.Size = new Size(1100, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);

            // ── Menu Strip ───────────────────────────────────────────────
            MenuStrip menu = new MenuStrip { BackColor = Color.White, ForeColor = Color.FromArgb(30, 41, 59), Font = new Font("Segoe UI", 9) };
            ToolStripMenuItem fileItem = new ToolStripMenuItem("Workspace");
            fileItem.DropDownItems.Add("Report Generator");
            fileItem.DropDownItems.Add("User Management");
            fileItem.DropDownItems.Add(new ToolStripSeparator());
            fileItem.DropDownItems.Add("Log Out");
            ToolStripMenuItem helpItem = new ToolStripMenuItem("Help");
            helpItem.DropDownItems.Add("About Program");
            menu.Items.Add(fileItem);
            menu.Items.Add(helpItem);

            // ── Sidebar Navigation ───────────────────────────────────────
            Panel navPanel = new Panel { Dock = DockStyle.Left, Width = 235, BackColor = Color.FromArgb(15, 23, 42) };

            Label navTitle = new Label { Text = "DERMACLINIC IS", ForeColor = Color.White, Font = new Font("Segoe UI Black", 11), Location = new Point(15, 18), AutoSize = true };
            Label navSub   = new Label { Text = "Information System", ForeColor = Color.FromArgb(100, 116, 139), Font = new Font("Segoe UI", 8), Location = new Point(17, 43), AutoSize = true };

            Button btnHome          = NavBtn("🏠  Dashboard");
            Button btnPatients      = NavBtn("🏥  Patients");
            Button btnAppointments  = NavBtn("📅  Appointments");
            Button btnConsultations = NavBtn("📋  Consultations");
            Button btnReports       = NavBtn("📊  Reports");
            Button btnUsers         = NavBtn("👥  Users");

            btnHome.ForeColor = Color.FromArgb(56, 189, 248);
            btnHome.BackColor = Color.FromArgb(30, 41, 59);

            Panel userPanel = new Panel { Dock = DockStyle.Bottom, Height = 65, BackColor = Color.FromArgb(30, 41, 59) };
            Label lblUserName = new Label { Text = currentFullName, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 10), Location = new Point(15, 10), AutoSize = true, MaximumSize = new Size(205, 0) };
            Label lblUserRole = new Label { Text = currentRole, ForeColor = Color.FromArgb(56, 189, 248), Font = new Font("Segoe UI", 9), Location = new Point(15, 34), AutoSize = true };
            userPanel.Controls.Add(lblUserName);
            userPanel.Controls.Add(lblUserRole);

            Panel navTop = new Panel { Dock = DockStyle.Top, Height = 75, BackColor = Color.FromArgb(15, 23, 42) };
            navTop.Controls.Add(navTitle);
            navTop.Controls.Add(navSub);

            navPanel.Controls.Add(userPanel);
            navPanel.Controls.Add(btnUsers);
            navPanel.Controls.Add(btnReports);
            navPanel.Controls.Add(btnConsultations);
            navPanel.Controls.Add(btnAppointments);
            navPanel.Controls.Add(btnPatients);
            navPanel.Controls.Add(btnHome);
            navPanel.Controls.Add(navTop);

            // ── Content Panel ────────────────────────────────────────────
            Panel contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.FromArgb(248, 250, 252) };
            Label contentTitle = new Label { Text = "Overview", Font = new Font("Segoe UI Semibold", 24), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(40, 30), AutoSize = true };
            Label welcomeLabel = new Label { Text = "Welcome back, " + currentFullName + "!", Font = new Font("Segoe UI", 11), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(43, 72), AutoSize = true };

            // Live stats from DB
            int activePatients = 0, todayAppointments = 0, totalConsultations = 0, activeUsers = 0;
            try
            {
                activePatients     = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM patients WHERE is_active=1"));
                todayAppointments  = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM appointments WHERE appointment_date=CURDATE() AND status='Scheduled'"));
                totalConsultations = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM consultations"));
                activeUsers        = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM users WHERE is_active=1"));
            }
            catch { }

            Panel w1 = Widget(40,  115, activePatients.ToString(),    "Active Patients",     Color.FromArgb(14, 165, 233));
            Panel w2 = Widget(290, 115, todayAppointments.ToString(),  "Today's Appointments",Color.FromArgb(16, 185, 129));
            Panel w3 = Widget(540, 115, totalConsultations.ToString(), "Total Consultations", Color.FromArgb(245, 158, 11));
            Panel w4 = Widget(40,  265, activeUsers.ToString(),        "Active System Users", Color.FromArgb(99, 102, 241));

            Label quickLabel = new Label { Text = "Quick Actions", Font = new Font("Segoe UI Semibold", 14), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(43, 420), AutoSize = true };
            Button qA = QuickBtn("+ Register Patient",  40,  458, Color.FromArgb(14, 165, 233));
            Button qB = QuickBtn("+ Book Appointment", 200,  458, Color.FromArgb(16, 185, 129));
            Button qC = QuickBtn("+ Consultation",     360,  458, Color.FromArgb(245, 158, 11));
            Button qD = QuickBtn("📊 Reports",         520,  458, Color.FromArgb(99, 102, 241));

            qA.Click += (s, e) => new PatientRegistrationForm(currentUser).ShowDialog();
            qB.Click += (s, e) => new AppointmentBookingForm(currentUser).ShowDialog();
            qC.Click += (s, e) => new ConsultationRecordForm(currentUser).ShowDialog();
            qD.Click += (s, e) => new ReportGeneratorForm().ShowDialog();

            contentPanel.Controls.AddRange(new Control[] { contentTitle, welcomeLabel, w1, w2, w3, w4, quickLabel, qA, qB, qC, qD });

            // ── Nav click handlers ────────────────────────────────────────
            btnPatients.Click      += (s, e) => new PatientRegistrationForm(currentUser).ShowDialog();
            btnAppointments.Click  += (s, e) => new AppointmentBookingForm(currentUser).ShowDialog();
            btnConsultations.Click += (s, e) => new ConsultationRecordForm(currentUser).ShowDialog();
            btnReports.Click       += (s, e) => new ReportGeneratorForm().ShowDialog();
            btnUsers.Click         += (s, e) => new UserManagementForm().ShowDialog();

            fileItem.DropDownItems[0].Click += (s, e) => new ReportGeneratorForm().ShowDialog();
            fileItem.DropDownItems[1].Click += (s, e) => new UserManagementForm().ShowDialog();
            fileItem.DropDownItems[3].Click += (s, e) => this.Close();
            helpItem.DropDownItems[0].Click += (s, e) => new AboutForm().ShowDialog();

            this.MainMenuStrip = menu;
            this.Controls.Add(contentPanel);
            this.Controls.Add(navPanel);
            this.Controls.Add(menu);
        }

        private Button NavBtn(string text)
        {
            var b = new Button
            {
                Text = text, Dock = DockStyle.Top, Height = 50, FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(203, 213, 225), BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10), TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(18, 0, 0, 0), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, e) => { if (b.BackColor == Color.Transparent) b.BackColor = Color.FromArgb(25, 35, 55); };
            b.MouseLeave += (s, e) => { if (b.BackColor == Color.FromArgb(25, 35, 55)) b.BackColor = Color.Transparent; };
            return b;
        }

        private Panel Widget(int x, int y, string val, string label, Color accent)
        {
            var p = new Panel { Size = new Size(225, 130), Location = new Point(x, y), BackColor = Color.White };
            p.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, p.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);
            p.Controls.Add(new Label { Text = val, Font = new Font("Segoe UI Bold", 28), ForeColor = accent, Location = new Point(20, 20), AutoSize = true });
            p.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 11), ForeColor = Color.Gray, Location = new Point(25, 78), AutoSize = true });
            return p;
        }

        private Button QuickBtn(string text, int x, int y, Color bg)
        {
            var b = new Button { Text = text, Location = new Point(x, y), Width = 152, Height = 42, BackColor = bg, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }
    }
}
