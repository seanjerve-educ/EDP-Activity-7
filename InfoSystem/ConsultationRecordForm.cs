using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace InfoSystem
{
    public class ConsultationRecordForm : Form
    {
        private DataGridView dgvConsultations;
        private TextBox txtSearch, txtDiagnosis, txtTreatment, txtPrescription, txtFollowUp, txtFee;
        private ComboBox cmbAppointment;
        private Button btnRecord, btnUpdate, btnClear, btnReport;
        private int selectedConsultationId = -1;
        private string currentUser;

        public ConsultationRecordForm(string username = "admin")
        {
            currentUser = username;
            this.Text = "Consultation Records";
            this.Size = new Size(1150, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadConsultations("");
        }

        private void BuildUI()
        {
            Panel header = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.White };
            header.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), 0, 64, header.Width, 64);
            Label title = new Label { Text = "📋  Consultation Records", Font = new Font("Segoe UI Semibold", 18), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 15), AutoSize = true };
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
            p.Controls.Add(SectionLabel("Consultation Details", 20, y)); y = 45;

            p.Controls.Add(MakeLabel("Appointment (Scheduled) *", 20, y)); y += 20;
            cmbAppointment = new ComboBox { Location = new Point(22, y), Width = 310, Font = new Font("Segoe UI", 9), DropDownStyle = ComboBoxStyle.DropDownList };
            LoadAppointmentCombo(); p.Controls.Add(cmbAppointment); y += 32;

            p.Controls.Add(MakeLabel("Diagnosis *", 20, y)); y += 20;
            txtDiagnosis = new TextBox { Location = new Point(22, y), Width = 310, Height = 55, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, Multiline = true };
            p.Controls.Add(txtDiagnosis); y += 62;

            p.Controls.Add(MakeLabel("Treatment Plan *", 20, y)); y += 20;
            txtTreatment = new TextBox { Location = new Point(22, y), Width = 310, Height = 55, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, Multiline = true };
            p.Controls.Add(txtTreatment); y += 62;

            p.Controls.Add(MakeLabel("Prescription", 20, y)); y += 20;
            txtPrescription = new TextBox { Location = new Point(22, y), Width = 310, Height = 55, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle, Multiline = true };
            p.Controls.Add(txtPrescription); y += 62;

            AddField(p, "Follow-up Date (YYYY-MM-DD)", ref y, out txtFollowUp, 310);
            AddField(p, "Consultation Fee (PHP) *", ref y, out txtFee, 310);

            btnRecord = MakeBtn("Record Consultation", 22, y, 190, 40, Color.FromArgb(14, 165, 233)); btnRecord.Click += BtnRecord_Click; p.Controls.Add(btnRecord);
            btnUpdate = MakeBtn("Update", 220, y, 100, 40, Color.FromArgb(245, 158, 11)); btnUpdate.Enabled = false; btnUpdate.Click += BtnUpdate_Click; p.Controls.Add(btnUpdate);
            y += 48;
            btnClear = MakeBtn("Clear", 22, y, 80, 36, Color.FromArgb(241, 245, 249)); btnClear.ForeColor = Color.FromArgb(71, 85, 105); btnClear.Click += (s,e) => ClearForm(); p.Controls.Add(btnClear);
        }

        private void BuildListSection(Panel p)
        {
            p.Controls.Add(SectionLabel("Consultation Records", 20, 10));
            Label lblSearch = new Label { Text = "Search:", Font = new Font("Segoe UI Semibold", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(20, 44), AutoSize = true };
            txtSearch = new TextBox { Location = new Point(78, 42), Width = 380, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            txtSearch.TextChanged += (s, e) => LoadConsultations(txtSearch.Text.Trim());

            btnReport = MakeBtn("📊 Generate Report", p.Width - 210, 38, 190, 32, Color.FromArgb(99, 102, 241));
            btnReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReport.Click += (s, e) => new ConsultationReportForm(currentUser).ShowDialog();

            p.Controls.Add(lblSearch); p.Controls.Add(txtSearch); p.Controls.Add(btnReport);

            DataGridView g = new DataGridView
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
            dgvConsultations = g;
            dgvConsultations.CellClick += Dgv_CellClick;
            p.Controls.Add(dgvConsultations);
            p.Resize += (s, e) => { dgvConsultations.Size = new Size(p.Width - 40, p.Height - 95); btnReport.Location = new Point(p.Width - 210, 38); };
        }

        private void LoadAppointmentCombo()
        {
            try
            {
                cmbAppointment.Items.Clear();
                cmbAppointment.Items.Add("-- Select Appointment --");
                var dt = DatabaseHelper.ExecuteQuery(@"
                    SELECT a.appointment_id, 
                           CONCAT(p.first_name,' ',p.last_name,' | ',d.full_name,' | ',a.appointment_date) AS lbl
                    FROM appointments a
                    JOIN patients p ON a.patient_id=p.patient_id
                    JOIN doctors  d ON a.doctor_id=d.doctor_id
                    WHERE a.status='Scheduled'
                    ORDER BY a.appointment_date DESC");
                foreach (DataRow row in dt.Rows)
                    cmbAppointment.Items.Add(new ComboItem(row["lbl"].ToString(), Convert.ToInt32(row["appointment_id"])));
                cmbAppointment.SelectedIndex = 0;
            }
            catch { }
        }

        private void LoadConsultations(string search)
        {
            try
            {
                string q = @"SELECT c.consultation_id AS 'ID',
                    CONCAT(p.first_name,' ',p.last_name) AS 'Patient',
                    d.full_name AS 'Doctor',
                    c.consultation_date AS 'Date',
                    c.diagnosis AS 'Diagnosis',
                    c.fee AS 'Fee (PHP)',
                    c.recorded_by AS 'Recorded By'
                    FROM consultations c
                    JOIN patients p ON c.patient_id=p.patient_id
                    JOIN doctors  d ON c.doctor_id=d.doctor_id";
                MySqlParameter[] ps = null;
                if (!string.IsNullOrEmpty(search))
                {
                    q += " WHERE p.first_name LIKE @s OR p.last_name LIKE @s OR d.full_name LIKE @s OR c.diagnosis LIKE @s";
                    ps = new[] { new MySqlParameter("@s", "%" + search + "%") };
                }
                q += " ORDER BY c.consultation_date DESC";
                dgvConsultations.DataSource = ps != null ? DatabaseHelper.ExecuteQuery(q, ps) : DatabaseHelper.ExecuteQuery(q);
                if (dgvConsultations.Columns.Contains("ID")) { dgvConsultations.Columns["ID"].Width = 50; dgvConsultations.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; }
            }
            catch (Exception ex) { MessageBox.Show("Error loading consultations:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvConsultations.Rows[e.RowIndex];
            selectedConsultationId = Convert.ToInt32(row.Cells["ID"].Value);
            try
            {
                var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM consultations WHERE consultation_id=@id", new MySqlParameter("@id", selectedConsultationId));
                if (dt.Rows.Count > 0)
                {
                    var r = dt.Rows[0];
                    txtDiagnosis.Text   = r["diagnosis"].ToString();
                    txtTreatment.Text   = r["treatment"].ToString();
                    txtPrescription.Text= r["prescription"].ToString();
                    txtFollowUp.Text    = r["follow_up_date"] == DBNull.Value ? "" : Convert.ToDateTime(r["follow_up_date"]).ToString("yyyy-MM-dd");
                    txtFee.Text         = r["fee"].ToString();
                }
            }
            catch { }
            btnRecord.Enabled = false; btnUpdate.Enabled = true;
        }

        private void ClearForm()
        {
            selectedConsultationId = -1;
            cmbAppointment.SelectedIndex = 0;
            txtDiagnosis.Text = ""; txtTreatment.Text = ""; txtPrescription.Text = ""; txtFollowUp.Text = ""; txtFee.Text = "";
            btnRecord.Enabled = true; btnUpdate.Enabled = false;
            dgvConsultations.ClearSelection();
            LoadAppointmentCombo(); // refresh available appointments
        }

        private bool Validate()
        {
            if (cmbAppointment.SelectedIndex < 1) { MessageBox.Show("Please select an appointment.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtDiagnosis.Text))  { MessageBox.Show("Diagnosis is required.",        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtTreatment.Text))  { MessageBox.Show("Treatment plan is required.",   "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            decimal fee; if (!decimal.TryParse(txtFee.Text, out fee)) { MessageBox.Show("Invalid fee amount.",    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void BtnRecord_Click(object sender, EventArgs e)
        {
            if (!Validate()) return;
            try
            {
                int apptId = ((ComboItem)cmbAppointment.SelectedItem).Value;
                var apptDt = DatabaseHelper.ExecuteQuery("SELECT * FROM appointments WHERE appointment_id=@id", new MySqlParameter("@id", apptId));
                var apptRow = apptDt.Rows[0];
                int pid = Convert.ToInt32(apptRow["patient_id"]);
                int did = Convert.ToInt32(apptRow["doctor_id"]);
                DateTime apptDate = Convert.ToDateTime(apptRow["appointment_date"]);

                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO consultations (appointment_id,patient_id,doctor_id,consultation_date,diagnosis,treatment,prescription,follow_up_date,fee,recorded_by) VALUES (@aid,@pid,@did,@cd,@dg,@tr,@pr,@fu,@fe,@rb)",
                    new MySqlParameter("@aid", apptId),
                    new MySqlParameter("@pid", pid),
                    new MySqlParameter("@did", did),
                    new MySqlParameter("@cd",  apptDate.ToString("yyyy-MM-dd")),
                    new MySqlParameter("@dg",  txtDiagnosis.Text.Trim()),
                    new MySqlParameter("@tr",  txtTreatment.Text.Trim()),
                    new MySqlParameter("@pr",  txtPrescription.Text.Trim()),
                    new MySqlParameter("@fu",  string.IsNullOrWhiteSpace(txtFollowUp.Text) ? (object)DBNull.Value : (object)txtFollowUp.Text.Trim()),
                    new MySqlParameter("@fe",  decimal.Parse(txtFee.Text)),
                    new MySqlParameter("@rb",  currentUser));

                // mark appointment as Completed
                DatabaseHelper.ExecuteNonQuery("UPDATE appointments SET status='Completed' WHERE appointment_id=@id", new MySqlParameter("@id", apptId));

                MessageBox.Show("Consultation recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); LoadConsultations(txtSearch.Text.Trim());
            }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedConsultationId < 0 || !Validate()) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE consultations SET diagnosis=@dg,treatment=@tr,prescription=@pr,follow_up_date=@fu,fee=@fe WHERE consultation_id=@id",
                    new MySqlParameter("@dg",  txtDiagnosis.Text.Trim()),
                    new MySqlParameter("@tr",  txtTreatment.Text.Trim()),
                    new MySqlParameter("@pr",  txtPrescription.Text.Trim()),
                    new MySqlParameter("@fu",  string.IsNullOrWhiteSpace(txtFollowUp.Text) ? (object)DBNull.Value : (object)txtFollowUp.Text.Trim()),
                    new MySqlParameter("@fe",  decimal.Parse(txtFee.Text)),
                    new MySqlParameter("@id",  selectedConsultationId));
                MessageBox.Show("Consultation updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); LoadConsultations(txtSearch.Text.Trim());
            }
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
}
