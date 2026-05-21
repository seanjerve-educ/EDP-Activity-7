using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace InfoSystem
{
    public class AppointmentBookingForm : Form
    {
        private DataGridView dgvAppointments;
        private TextBox txtSearch, txtDate, txtTime, txtReason, txtNotes;
        private ComboBox cmbPatient, cmbDoctor, cmbStatus;
        private Button btnBook, btnUpdate, btnCancel, btnClear, btnReport;
        private int selectedAppointmentId = -1;
        private string currentUser;

        public AppointmentBookingForm(string username = "admin")
        {
            currentUser = username;
            this.Text = "Appointment Booking";
            this.Size = new Size(1150, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadAppointments("");
        }

        private void BuildUI()
        {
            Panel header = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.White };
            header.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), 0, 64, header.Width, 64);
            Label title = new Label { Text = "📅  Appointment Booking", Font = new Font("Segoe UI Semibold", 18), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 15), AutoSize = true };
            header.Controls.Add(title);

            Panel formPanel = new Panel { Dock = DockStyle.Left, Width = 360, BackColor = Color.White };
            formPanel.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), 359, 0, 359, formPanel.Height);
            BuildFormFields(formPanel);

            Panel listPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20) };
            BuildListSection(listPanel);

            this.Controls.Add(listPanel);
            this.Controls.Add(formPanel);
            this.Controls.Add(header);
        }

        private void BuildFormFields(Panel p)
        {
            int y = 10;
            p.Controls.Add(SectionLabel("Book Appointment", 20, y)); y = 45;

            p.Controls.Add(MakeLabel("Patient *", 20, y)); y += 20;
            cmbPatient = new ComboBox { Location = new Point(22, y), Width = 310, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            LoadPatientCombo(); p.Controls.Add(cmbPatient); y += 32;

            p.Controls.Add(MakeLabel("Doctor *", 20, y)); y += 20;
            cmbDoctor = new ComboBox { Location = new Point(22, y), Width = 310, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            LoadDoctorCombo(); p.Controls.Add(cmbDoctor); y += 32;

            AddField(p, "Date * (YYYY-MM-DD)", ref y, out txtDate, 310);
            AddField(p, "Time * (HH:MM)", ref y, out txtTime, 310);
            AddField(p, "Reason for Visit", ref y, out txtReason, 310);
            AddField(p, "Notes", ref y, out txtNotes, 310);

            p.Controls.Add(MakeLabel("Status", 20, y)); y += 20;
            cmbStatus = new ComboBox { Location = new Point(22, y), Width = 310, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new string[] { "Scheduled", "Completed", "Cancelled", "No Show" });
            cmbStatus.SelectedIndex = 0; p.Controls.Add(cmbStatus); y += 38;

            btnBook   = MakeBtn("Book Appointment", 22, y, 180, 40, Color.FromArgb(14, 165, 233)); btnBook.Click += BtnBook_Click; p.Controls.Add(btnBook);
            btnUpdate = MakeBtn("Update", 210, y, 100, 40, Color.FromArgb(245, 158, 11)); btnUpdate.Enabled = false; btnUpdate.Click += BtnUpdate_Click; p.Controls.Add(btnUpdate);
            y += 48;
            btnCancel = MakeBtn("Cancel Appt.", 22, y, 130, 36, Color.FromArgb(239, 68, 68)); btnCancel.Enabled = false; btnCancel.Click += BtnCancel_Click; p.Controls.Add(btnCancel);
            btnClear  = MakeBtn("Clear", 162, y, 80, 36, Color.FromArgb(241, 245, 249)); btnClear.ForeColor = Color.FromArgb(71, 85, 105); btnClear.Click += (s,e) => ClearForm(); p.Controls.Add(btnClear);
        }

        private void BuildListSection(Panel p)
        {
            p.Controls.Add(SectionLabel("Appointment Records", 20, 10));
            Label lblSearch = new Label { Text = "Search:", Font = new Font("Segoe UI Semibold", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(20, 44), AutoSize = true };
            txtSearch = new TextBox { Location = new Point(78, 42), Width = 380, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            txtSearch.TextChanged += (s, e) => LoadAppointments(txtSearch.Text.Trim());

            btnReport = MakeBtn("📊 Generate Report", p.Width - 210, 38, 190, 32, Color.FromArgb(99, 102, 241));
            btnReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReport.Click += (s, e) => new AppointmentReportForm(currentUser).ShowDialog();

            p.Controls.Add(lblSearch); p.Controls.Add(txtSearch); p.Controls.Add(btnReport);

            dgvAppointments = BuildGrid();
            dgvAppointments.CellClick += Dgv_CellClick;
            p.Controls.Add(dgvAppointments);
            p.Resize += (s, e) => { dgvAppointments.Size = new Size(p.Width - 40, p.Height - 95); btnReport.Location = new Point(p.Width - 210, 38); };
        }

        private DataGridView BuildGrid()
        {
            var g = new DataGridView
            {
                Location = new Point(20, 80),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 252), ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI Semibold", 9), SelectionBackColor = Color.FromArgb(248, 250, 252) };
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeight = 36;
            g.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(30, 41, 59), Padding = new Padding(3), SelectionBackColor = Color.FromArgb(224, 242, 254), SelectionForeColor = Color.FromArgb(15, 23, 42) };
            g.RowTemplate.Height = 34;
            g.GridColor = Color.FromArgb(241, 245, 249);
            g.CellFormatting += (s, e) =>
            {
                if (g.Columns[e.ColumnIndex].HeaderText == "Status" && e.Value != null)
                {
                    switch (e.Value.ToString())
                    {
                        case "Scheduled":  e.CellStyle.ForeColor = Color.FromArgb(14, 165, 233);  break;
                        case "Completed":  e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);  break;
                        case "Cancelled":  e.CellStyle.ForeColor = Color.FromArgb(239, 68, 68);   break;
                        case "No Show":    e.CellStyle.ForeColor = Color.FromArgb(245, 158, 11);  break;
                    }
                    e.CellStyle.Font = new Font("Segoe UI Semibold", 9);
                }
            };
            return g;
        }

        private void LoadPatientCombo()
        {
            try
            {
                cmbPatient.Items.Clear();
                cmbPatient.Items.Add("-- Select Patient --");
                var dt = DatabaseHelper.ExecuteQuery("SELECT patient_id, CONCAT(first_name,' ',last_name) AS pname FROM patients WHERE is_active=1 ORDER BY last_name");
                foreach (DataRow row in dt.Rows)
                    cmbPatient.Items.Add(new ComboItem(row["pname"].ToString(), Convert.ToInt32(row["patient_id"])));
                cmbPatient.SelectedIndex = 0;
            }
            catch { }
        }

        private void LoadDoctorCombo()
        {
            try
            {
                cmbDoctor.Items.Clear();
                cmbDoctor.Items.Add("-- Select Doctor --");
                var dt = DatabaseHelper.ExecuteQuery("SELECT doctor_id, full_name FROM doctors WHERE is_active=1 ORDER BY full_name");
                foreach (DataRow row in dt.Rows)
                    cmbDoctor.Items.Add(new ComboItem(row["full_name"].ToString(), Convert.ToInt32(row["doctor_id"])));
                cmbDoctor.SelectedIndex = 0;
            }
            catch { }
        }

        private void LoadAppointments(string search)
        {
            try
            {
                string q = @"SELECT a.appointment_id AS 'ID', 
                    CONCAT(p.first_name,' ',p.last_name) AS 'Patient',
                    d.full_name AS 'Doctor',
                    a.appointment_date AS 'Date',
                    a.appointment_time AS 'Time',
                    a.reason AS 'Reason',
                    a.status AS 'Status'
                    FROM appointments a
                    JOIN patients p ON a.patient_id=p.patient_id
                    JOIN doctors  d ON a.doctor_id=d.doctor_id";
                MySqlParameter[] ps = null;
                if (!string.IsNullOrEmpty(search))
                {
                    q += " WHERE p.first_name LIKE @s OR p.last_name LIKE @s OR d.full_name LIKE @s OR a.reason LIKE @s";
                    ps = new[] { new MySqlParameter("@s", "%" + search + "%") };
                }
                q += " ORDER BY a.appointment_date DESC, a.appointment_time DESC";
                dgvAppointments.DataSource = ps != null ? DatabaseHelper.ExecuteQuery(q, ps) : DatabaseHelper.ExecuteQuery(q);
                if (dgvAppointments.Columns.Contains("ID")) { dgvAppointments.Columns["ID"].Width = 50; dgvAppointments.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; }
            }
            catch (Exception ex) { MessageBox.Show("Error loading appointments:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvAppointments.Rows[e.RowIndex];
            selectedAppointmentId = Convert.ToInt32(row.Cells["ID"].Value);
            try
            {
                var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM appointments WHERE appointment_id=@id", new MySqlParameter("@id", selectedAppointmentId));
                if (dt.Rows.Count > 0)
                {
                    var r = dt.Rows[0];
                    txtDate.Text   = Convert.ToDateTime(r["appointment_date"]).ToString("yyyy-MM-dd");
                    txtTime.Text   = r["appointment_time"].ToString().Substring(0, 5);
                    txtReason.Text = r["reason"].ToString();
                    txtNotes.Text  = r["notes"].ToString();
                    cmbStatus.SelectedItem = r["status"].ToString();
                    // set patient/doctor combos
                    int pid = Convert.ToInt32(r["patient_id"]);
                    int did = Convert.ToInt32(r["doctor_id"]);
                    for (int i = 1; i < cmbPatient.Items.Count; i++)
                        if (((ComboItem)cmbPatient.Items[i]).Value == pid) { cmbPatient.SelectedIndex = i; break; }
                    for (int i = 1; i < cmbDoctor.Items.Count; i++)
                        if (((ComboItem)cmbDoctor.Items[i]).Value == did) { cmbDoctor.SelectedIndex = i; break; }
                }
            }
            catch { }
            btnBook.Enabled = false; btnUpdate.Enabled = true; btnCancel.Enabled = true;
        }

        private void ClearForm()
        {
            selectedAppointmentId = -1;
            cmbPatient.SelectedIndex = 0; cmbDoctor.SelectedIndex = 0;
            txtDate.Text = ""; txtTime.Text = ""; txtReason.Text = ""; txtNotes.Text = ""; cmbStatus.SelectedIndex = 0;
            btnBook.Enabled = true; btnUpdate.Enabled = false; btnCancel.Enabled = false;
            dgvAppointments.ClearSelection();
        }

        private bool Validate()
        {
            if (cmbPatient.SelectedIndex < 1) { MessageBox.Show("Please select a patient.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (cmbDoctor.SelectedIndex < 1)  { MessageBox.Show("Please select a doctor.",  "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtDate.Text)) { MessageBox.Show("Date is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            DateTime dt; if (!DateTime.TryParse(txtDate.Text, out dt)) { MessageBox.Show("Invalid date format.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtTime.Text)) { MessageBox.Show("Time is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            TimeSpan ts; if (!TimeSpan.TryParse(txtTime.Text, out ts)) { MessageBox.Show("Invalid time format. Use HH:MM.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            if (!Validate()) return;
            try
            {
                int pid = ((ComboItem)cmbPatient.SelectedItem).Value;
                int did = ((ComboItem)cmbDoctor.SelectedItem).Value;
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO appointments (patient_id,doctor_id,appointment_date,appointment_time,reason,notes,status,created_by) VALUES (@pid,@did,@dt,@tm,@rs,@nt,@st,@cb)",
                    new MySqlParameter("@pid", pid), new MySqlParameter("@did", did),
                    new MySqlParameter("@dt",  txtDate.Text.Trim()),
                    new MySqlParameter("@tm",  txtTime.Text.Trim() + ":00"),
                    new MySqlParameter("@rs",  txtReason.Text.Trim()),
                    new MySqlParameter("@nt",  txtNotes.Text.Trim()),
                    new MySqlParameter("@st",  cmbStatus.SelectedItem.ToString()),
                    new MySqlParameter("@cb",  currentUser));
                MessageBox.Show("Appointment booked successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); LoadAppointments(txtSearch.Text.Trim());
            }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId < 0 || !Validate()) return;
            try
            {
                int pid = ((ComboItem)cmbPatient.SelectedItem).Value;
                int did = ((ComboItem)cmbDoctor.SelectedItem).Value;
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE appointments SET patient_id=@pid,doctor_id=@did,appointment_date=@dt,appointment_time=@tm,reason=@rs,notes=@nt,status=@st WHERE appointment_id=@id",
                    new MySqlParameter("@pid", pid), new MySqlParameter("@did", did),
                    new MySqlParameter("@dt",  txtDate.Text.Trim()),
                    new MySqlParameter("@tm",  txtTime.Text.Trim() + ":00"),
                    new MySqlParameter("@rs",  txtReason.Text.Trim()),
                    new MySqlParameter("@nt",  txtNotes.Text.Trim()),
                    new MySqlParameter("@st",  cmbStatus.SelectedItem.ToString()),
                    new MySqlParameter("@id",  selectedAppointmentId));
                MessageBox.Show("Appointment updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); LoadAppointments(txtSearch.Text.Trim());
            }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId < 0) return;
            if (MessageBox.Show("Cancel this appointment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { DatabaseHelper.ExecuteNonQuery("UPDATE appointments SET status='Cancelled' WHERE appointment_id=@id", new MySqlParameter("@id", selectedAppointmentId)); ClearForm(); LoadAppointments(txtSearch.Text.Trim()); }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ── Helpers ───────────────────────────────────────────────────────
        private void AddField(Panel p, string label, ref int y, out TextBox tb, int w)
        {
            p.Controls.Add(MakeLabel(label, 20, y)); y += 20;
            tb = new TextBox { Location = new Point(22, y), Width = w, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(tb); y += 32;
        }
        private Label MakeLabel(string t, int x, int y)    { return new Label { Text = t, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(x, y), AutoSize = true }; }
        private Label SectionLabel(string t, int x, int y) { return new Label { Text = t, Font = new Font("Segoe UI Semibold", 13), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(x, y), AutoSize = true }; }
        private Button MakeBtn(string txt, int x, int y, int w, int h, Color bg)
        {
            var b = new Button { Text = txt, Location = new Point(x, y), Width = w, Height = h, BackColor = bg, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }
    }

    // Simple combo item helper ─────────────────────────────────────────────
    public class ComboItem
    {
        private string _text;
        private int    _value;
        public string Text  { get { return _text;  } }
        public int    Value { get { return _value; } }
        public ComboItem(string text, int value) { _text = text; _value = value; }
        public override string ToString() { return _text; }
    }
}
