using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace InfoSystem
{
    public class PatientRegistrationForm : Form
    {
        private DataGridView dgvPatients;
        private TextBox txtSearch, txtFirstName, txtLastName, txtDOB, txtContact, txtEmail, txtAddress, txtSkinType, txtAllergies;
        private ComboBox cmbGender;
        private Button btnAdd, btnUpdate, btnDeactivate, btnActivate, btnClear, btnReport;
        private int selectedPatientId = -1;
        private string currentUser;

        public PatientRegistrationForm(string username = "admin")
        {
            currentUser = username;
            this.Text = "Patient Registration";
            this.Size = new Size(1150, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadPatients("");
        }

        private void BuildUI()
        {
            // ── Header ──────────────────────────────────────────────────
            Panel header = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.White };
            header.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), 0, 64, header.Width, 64);
            Label title = new Label { Text = "🏥  Patient Registration", Font = new Font("Segoe UI Semibold", 18), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 15), AutoSize = true };
            header.Controls.Add(title);

            // ── Left Form Panel ──────────────────────────────────────────
            Panel formPanel = new Panel { Dock = DockStyle.Left, Width = 360, BackColor = Color.White };
            formPanel.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), 359, 0, 359, formPanel.Height);
            BuildFormFields(formPanel);

            // ── Right List Panel ─────────────────────────────────────────
            Panel listPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20) };
            BuildListSection(listPanel);

            this.Controls.Add(listPanel);
            this.Controls.Add(formPanel);
            this.Controls.Add(header);
        }

        private void BuildFormFields(Panel p)
        {
            int y = 10;
            p.Controls.Add(SectionLabel("Patient Details", 20, y)); y = 45;

            AddField(p, "First Name *", ref y, out txtFirstName, 285);
            AddField(p, "Last Name *", ref y, out txtLastName, 285);
            AddField(p, "Date of Birth (YYYY-MM-DD) *", ref y, out txtDOB, 285);

            p.Controls.Add(MakeLabel("Gender", 20, y)); y += 20;
            cmbGender = new ComboBox { Location = new Point(22, y), Width = 285, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGender.Items.AddRange(new string[] { "Male", "Female", "Other" });
            cmbGender.SelectedIndex = 0; p.Controls.Add(cmbGender); y += 32;

            AddField(p, "Contact Number", ref y, out txtContact, 285);
            AddField(p, "Email", ref y, out txtEmail, 285);
            AddField(p, "Address", ref y, out txtAddress, 285);
            AddField(p, "Skin Type", ref y, out txtSkinType, 285);
            AddField(p, "Known Allergies", ref y, out txtAllergies, 285);

            btnAdd       = MakeBtn("Add Patient",  22, y,  140, 40, Color.FromArgb(14, 165, 233)); btnAdd.Click += BtnAdd_Click; p.Controls.Add(btnAdd);
            btnUpdate    = MakeBtn("Update",       170, y, 110, 40, Color.FromArgb(245, 158, 11)); btnUpdate.Enabled = false; btnUpdate.Click += BtnUpdate_Click; p.Controls.Add(btnUpdate);
            y += 48;
            btnActivate  = MakeBtn("Activate",     22,  y,  90, 36, Color.FromArgb(16, 185, 129)); btnActivate.Enabled = false; btnActivate.Click += BtnActivate_Click; p.Controls.Add(btnActivate);
            btnDeactivate= MakeBtn("Deactivate",  120,  y,  97, 36, Color.FromArgb(239, 68, 68));  btnDeactivate.Enabled = false; btnDeactivate.Click += BtnDeactivate_Click; p.Controls.Add(btnDeactivate);
            btnClear     = MakeBtn("Clear",        225, y,  80, 36, Color.FromArgb(241, 245, 249)); btnClear.ForeColor = Color.FromArgb(71, 85, 105); btnClear.Click += (s,e) => ClearForm(); p.Controls.Add(btnClear);
        }

        private void BuildListSection(Panel p)
        {
            p.Controls.Add(SectionLabel("Patient Records", 20, 10));

            Label lblSearch = new Label { Text = "Search:", Font = new Font("Segoe UI Semibold", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(20, 44), AutoSize = true };
            txtSearch = new TextBox { Location = new Point(78, 42), Width = 420, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            txtSearch.TextChanged += (s, e) => LoadPatients(txtSearch.Text.Trim());

            btnReport = MakeBtn("📊 Generate Report", p.Width - 210, 38, 190, 32, Color.FromArgb(99, 102, 241));
            btnReport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReport.Click += (s, e) => new PatientReportForm(currentUser).ShowDialog();

            p.Controls.Add(lblSearch);
            p.Controls.Add(txtSearch);
            p.Controls.Add(btnReport);

            dgvPatients = BuildGrid();
            dgvPatients.CellClick += Dgv_CellClick;
            p.Controls.Add(dgvPatients);
            p.Resize += (s, e) => { dgvPatients.Size = new Size(p.Width - 40, p.Height - 95); btnReport.Location = new Point(p.Width - 210, 38); };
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
                    e.CellStyle.ForeColor = e.Value.ToString() == "Active" ? Color.FromArgb(16, 185, 129) : Color.FromArgb(239, 68, 68);
                    e.CellStyle.Font = new Font("Segoe UI Semibold", 9);
                }
            };
            return g;
        }

        private void LoadPatients(string search)
        {
            try
            {
                string q = "SELECT patient_id AS 'ID', CONCAT(first_name,' ',last_name) AS 'Full Name', date_of_birth AS 'DOB', gender AS 'Gender', contact_number AS 'Contact', skin_type AS 'Skin Type', CASE WHEN is_active=1 THEN 'Active' ELSE 'Inactive' END AS 'Status' FROM patients";
                MySqlParameter[] ps = null;
                if (!string.IsNullOrEmpty(search))
                {
                    q += " WHERE first_name LIKE @s OR last_name LIKE @s OR contact_number LIKE @s OR email LIKE @s";
                    ps = new[] { new MySqlParameter("@s", "%" + search + "%") };
                }
                q += " ORDER BY patient_id DESC";
                dgvPatients.DataSource = ps != null ? DatabaseHelper.ExecuteQuery(q, ps) : DatabaseHelper.ExecuteQuery(q);
                if (dgvPatients.Columns.Contains("ID")) { dgvPatients.Columns["ID"].Width = 50; dgvPatients.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; }
            }
            catch (Exception ex) { MessageBox.Show("Error loading patients:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvPatients.Rows[e.RowIndex];
            selectedPatientId = Convert.ToInt32(row.Cells["ID"].Value);
            try
            {
                var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM patients WHERE patient_id=@id", new MySqlParameter("@id", selectedPatientId));
                if (dt.Rows.Count > 0)
                {
                    var r = dt.Rows[0];
                    txtFirstName.Text = r["first_name"].ToString();
                    txtLastName.Text  = r["last_name"].ToString();
                    txtDOB.Text       = Convert.ToDateTime(r["date_of_birth"]).ToString("yyyy-MM-dd");
                    cmbGender.SelectedItem = r["gender"].ToString();
                    txtContact.Text   = r["contact_number"].ToString();
                    txtEmail.Text     = r["email"].ToString();
                    txtAddress.Text   = r["address"].ToString();
                    txtSkinType.Text  = r["skin_type"].ToString();
                    txtAllergies.Text = r["allergies"].ToString();
                }
            }
            catch { }
            btnAdd.Enabled = false; btnUpdate.Enabled = true;
            bool active = row.Cells["Status"].Value.ToString() == "Active";
            btnActivate.Enabled = !active; btnDeactivate.Enabled = active;
        }

        private void ClearForm()
        {
            selectedPatientId = -1;
            txtFirstName.Text = ""; txtLastName.Text = ""; txtDOB.Text = ""; cmbGender.SelectedIndex = 0;
            txtContact.Text = ""; txtEmail.Text = ""; txtAddress.Text = ""; txtSkinType.Text = ""; txtAllergies.Text = "";
            btnAdd.Enabled = true; btnUpdate.Enabled = false; btnActivate.Enabled = false; btnDeactivate.Enabled = false;
            dgvPatients.ClearSelection();
        }

        private bool Validate()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text)) { MessageBox.Show("First Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtLastName.Text))  { MessageBox.Show("Last Name is required.",  "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtDOB.Text))       { MessageBox.Show("Date of Birth is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            DateTime dob;
            if (!DateTime.TryParse(txtDOB.Text, out dob))     { MessageBox.Show("Invalid date format. Use YYYY-MM-DD.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!Validate()) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO patients (first_name,last_name,date_of_birth,gender,contact_number,email,address,skin_type,allergies,registered_by) VALUES (@fn,@ln,@dob,@g,@c,@em,@ad,@st,@al,@rb)",
                    new MySqlParameter("@fn", txtFirstName.Text.Trim()),
                    new MySqlParameter("@ln", txtLastName.Text.Trim()),
                    new MySqlParameter("@dob", txtDOB.Text.Trim()),
                    new MySqlParameter("@g",  cmbGender.SelectedItem.ToString()),
                    new MySqlParameter("@c",  txtContact.Text.Trim()),
                    new MySqlParameter("@em", txtEmail.Text.Trim()),
                    new MySqlParameter("@ad", txtAddress.Text.Trim()),
                    new MySqlParameter("@st", txtSkinType.Text.Trim()),
                    new MySqlParameter("@al", txtAllergies.Text.Trim()),
                    new MySqlParameter("@rb", currentUser));
                MessageBox.Show("Patient registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); LoadPatients(txtSearch.Text.Trim());
            }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedPatientId < 0 || !Validate()) return;
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE patients SET first_name=@fn,last_name=@ln,date_of_birth=@dob,gender=@g,contact_number=@c,email=@em,address=@ad,skin_type=@st,allergies=@al WHERE patient_id=@id",
                    new MySqlParameter("@fn",  txtFirstName.Text.Trim()),
                    new MySqlParameter("@ln",  txtLastName.Text.Trim()),
                    new MySqlParameter("@dob", txtDOB.Text.Trim()),
                    new MySqlParameter("@g",   cmbGender.SelectedItem.ToString()),
                    new MySqlParameter("@c",   txtContact.Text.Trim()),
                    new MySqlParameter("@em",  txtEmail.Text.Trim()),
                    new MySqlParameter("@ad",  txtAddress.Text.Trim()),
                    new MySqlParameter("@st",  txtSkinType.Text.Trim()),
                    new MySqlParameter("@al",  txtAllergies.Text.Trim()),
                    new MySqlParameter("@id",  selectedPatientId));
                MessageBox.Show("Patient updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); LoadPatients(txtSearch.Text.Trim());
            }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnActivate_Click(object sender, EventArgs e)
        {
            if (selectedPatientId < 0) return;
            if (MessageBox.Show("Activate this patient record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { DatabaseHelper.ExecuteNonQuery("UPDATE patients SET is_active=1 WHERE patient_id=@id", new MySqlParameter("@id", selectedPatientId)); ClearForm(); LoadPatients(txtSearch.Text.Trim()); }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnDeactivate_Click(object sender, EventArgs e)
        {
            if (selectedPatientId < 0) return;
            if (MessageBox.Show("Deactivate this patient record?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { DatabaseHelper.ExecuteNonQuery("UPDATE patients SET is_active=0 WHERE patient_id=@id", new MySqlParameter("@id", selectedPatientId)); ClearForm(); LoadPatients(txtSearch.Text.Trim()); }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ── Helpers ───────────────────────────────────────────────────────
        private void AddField(Panel p, string label, ref int y, out TextBox tb, int w)
        {
            p.Controls.Add(MakeLabel(label, 20, y)); y += 20;
            tb = new TextBox { Location = new Point(22, y), Width = w, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            p.Controls.Add(tb); y += 32;
        }
        private Label MakeLabel(string t, int x, int y)   { return new Label { Text = t, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(x, y), AutoSize = true }; }
        private Label SectionLabel(string t, int x, int y) { return new Label { Text = t, Font = new Font("Segoe UI Semibold", 13), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(x, y), AutoSize = true }; }
        private Button MakeBtn(string txt, int x, int y, int w, int h, Color bg)
        {
            var b = new Button { Text = txt, Location = new Point(x, y), Width = w, Height = h, BackColor = bg, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }
    }
}
