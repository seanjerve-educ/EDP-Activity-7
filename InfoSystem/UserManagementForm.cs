using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace InfoSystem
{
    public class UserManagementForm : Form
    {
        private DataGridView dgvUsers;
        private TextBox txtSearch, txtUsername, txtPassword, txtFullName, txtEmail, txtSecurityAnswer;
        private ComboBox cmbRole, cmbSecurityQuestion;
        private Button btnAdd, btnUpdate, btnActivate, btnDeactivate, btnClear;
        private int selectedUserId = -1;

        public UserManagementForm()
        {
            this.Text = "User Management";
            this.Size = new Size(1050, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadUsers("");
        }

        private void BuildUI()
        {
            Panel headerPanel = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.White };
            headerPanel.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), 0, 64, headerPanel.Width, 64);
            Label title = new Label { Text = "User Management", Font = new Font("Segoe UI Semibold", 18), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 15), AutoSize = true };
            headerPanel.Controls.Add(title);

            Panel formPanel = new Panel { Dock = DockStyle.Left, Width = 340, BackColor = Color.White };
            formPanel.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), 339, 0, 339, formPanel.Height);
            AddFormFields(formPanel);

            Panel listPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 20) };
            AddListSection(listPanel);

            this.Controls.Add(listPanel);
            this.Controls.Add(formPanel);
            this.Controls.Add(headerPanel);
        }

        private void AddFormFields(Panel p)
        {
            int y = 10;
            p.Controls.Add(new Label { Text = "Account Details", Font = new Font("Segoe UI Semibold", 13), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, y), AutoSize = true });
            y = 45;
            p.Controls.Add(MakeLabel("Username *", 20, y)); y += 20;
            txtUsername = MakeTextBox(22, y, 285); p.Controls.Add(txtUsername); y += 32;
            p.Controls.Add(MakeLabel("Password *", 20, y)); y += 20;
            txtPassword = MakeTextBox(22, y, 285); txtPassword.UseSystemPasswordChar = true; p.Controls.Add(txtPassword); y += 32;
            p.Controls.Add(MakeLabel("Full Name *", 20, y)); y += 20;
            txtFullName = MakeTextBox(22, y, 285); p.Controls.Add(txtFullName); y += 32;
            p.Controls.Add(MakeLabel("Email *", 20, y)); y += 20;
            txtEmail = MakeTextBox(22, y, 285); p.Controls.Add(txtEmail); y += 32;
            p.Controls.Add(MakeLabel("Role", 20, y)); y += 20;
            cmbRole = new ComboBox { Location = new Point(22, y), Width = 285, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new string[] { "Staff", "Admin" }); cmbRole.SelectedIndex = 0; p.Controls.Add(cmbRole); y += 32;
            p.Controls.Add(MakeLabel("Security Question *", 20, y)); y += 20;
            cmbSecurityQuestion = new ComboBox { Location = new Point(22, y), Width = 285, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSecurityQuestion.Items.AddRange(new string[] { "What is your favorite color?", "What is your pet's name?", "What city were you born in?", "What is your mother's maiden name?", "What is your favorite food?" });
            cmbSecurityQuestion.SelectedIndex = 0; p.Controls.Add(cmbSecurityQuestion); y += 32;
            p.Controls.Add(MakeLabel("Security Answer *", 20, y)); y += 20;
            txtSecurityAnswer = MakeTextBox(22, y, 285); p.Controls.Add(txtSecurityAnswer); y += 38;

            btnAdd = MakeButton("Add Account", 22, y, 138, 40, Color.FromArgb(14, 165, 233)); btnAdd.Click += BtnAdd_Click; p.Controls.Add(btnAdd);
            btnUpdate = MakeButton("Update", 168, y, 139, 40, Color.FromArgb(245, 158, 11)); btnUpdate.Enabled = false; btnUpdate.Click += BtnUpdate_Click; p.Controls.Add(btnUpdate);
            y += 48;
            btnActivate = MakeButton("Activate", 22, y, 90, 36, Color.FromArgb(16, 185, 129)); btnActivate.Enabled = false; btnActivate.Click += BtnActivate_Click; p.Controls.Add(btnActivate);
            btnDeactivate = MakeButton("Deactivate", 119, y, 97, 36, Color.FromArgb(239, 68, 68)); btnDeactivate.Enabled = false; btnDeactivate.Click += BtnDeactivate_Click; p.Controls.Add(btnDeactivate);
            btnClear = MakeButton("Clear", 223, y, 84, 36, Color.FromArgb(241, 245, 249)); btnClear.ForeColor = Color.FromArgb(71, 85, 105); btnClear.Click += (s, e) => ClearForm(); p.Controls.Add(btnClear);
        }

        private void AddListSection(Panel p)
        {
            p.Controls.Add(new Label { Text = "Account List", Font = new Font("Segoe UI Semibold", 13), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 10), AutoSize = true });
            p.Controls.Add(new Label { Text = "Search:", Font = new Font("Segoe UI Semibold", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(20, 42), AutoSize = true });
            txtSearch = new TextBox { Location = new Point(75, 40), Width = 500, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle };
            txtSearch.TextChanged += (s, e) => LoadUsers(txtSearch.Text.Trim());
            p.Controls.Add(txtSearch);

            dgvUsers = new DataGridView { Location = new Point(20, 75), BackgroundColor = Color.White, BorderStyle = BorderStyle.None, EnableHeadersVisualStyles = false, AllowUserToAddRows = false, RowHeadersVisible = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgvUsers.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 252), ForeColor = Color.FromArgb(71, 85, 105), Font = new Font("Segoe UI Semibold", 9), SelectionBackColor = Color.FromArgb(248, 250, 252) };
            dgvUsers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvUsers.ColumnHeadersHeight = 36;
            dgvUsers.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(30, 41, 59), Padding = new Padding(3), SelectionBackColor = Color.FromArgb(224, 242, 254), SelectionForeColor = Color.FromArgb(15, 23, 42) };
            dgvUsers.RowTemplate.Height = 34;
            dgvUsers.GridColor = Color.FromArgb(241, 245, 249);
            dgvUsers.CellClick += DgvUsers_CellClick;
            dgvUsers.CellFormatting += DgvUsers_CellFormatting;
            p.Controls.Add(dgvUsers);

            p.Resize += (s, e) => { dgvUsers.Size = new Size(p.Width - 40, p.Height - 95); };
        }

        private Label MakeLabel(string text, int x, int y) { return new Label { Text = text, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(x, y), AutoSize = true }; }
        private TextBox MakeTextBox(int x, int y, int w) { return new TextBox { Location = new Point(x, y), Width = w, Font = new Font("Segoe UI", 10), BorderStyle = BorderStyle.FixedSingle }; }
        private Button MakeButton(string text, int x, int y, int w, int h, Color bg) { var b = new Button { Text = text, Location = new Point(x, y), Width = w, Height = h, BackColor = bg, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand }; b.FlatAppearance.BorderSize = 0; return b; }

        private void LoadUsers(string search)
        {
            try
            {
                string q = "SELECT user_id AS 'ID', username AS 'Username', full_name AS 'Full Name', email AS 'Email', role AS 'Role', CASE WHEN is_active=1 THEN 'Active' ELSE 'Inactive' END AS 'Status' FROM users";
                MySqlParameter[] ps = null;
                if (!string.IsNullOrEmpty(search)) { q += " WHERE username LIKE @s OR full_name LIKE @s OR email LIKE @s"; ps = new[] { new MySqlParameter("@s", "%" + search + "%") }; }
                q += " ORDER BY user_id";
                dgvUsers.DataSource = ps != null ? DatabaseHelper.ExecuteQuery(q, ps) : DatabaseHelper.ExecuteQuery(q);
                if (dgvUsers.Columns.Contains("ID")) { dgvUsers.Columns["ID"].Width = 45; dgvUsers.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; }
            }
            catch (Exception ex) { MessageBox.Show("Error loading users:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvUsers.Columns[e.ColumnIndex].HeaderText == "Status" && e.Value != null)
            {
                e.CellStyle.ForeColor = e.Value.ToString() == "Active" ? Color.FromArgb(16, 185, 129) : Color.FromArgb(239, 68, 68);
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9);
            }
        }

        private void DgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvUsers.Rows[e.RowIndex];
            selectedUserId = Convert.ToInt32(row.Cells["ID"].Value);
            txtUsername.Text = row.Cells["Username"].Value.ToString(); txtUsername.Enabled = false;
            txtPassword.Text = "";
            txtFullName.Text = row.Cells["Full Name"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            cmbRole.SelectedItem = row.Cells["Role"].Value.ToString();
            try { var dt = DatabaseHelper.ExecuteQuery("SELECT security_question FROM users WHERE user_id=@id", new MySqlParameter("@id", selectedUserId)); if (dt.Rows.Count > 0) { int idx = cmbSecurityQuestion.Items.IndexOf(dt.Rows[0]["security_question"].ToString()); if (idx >= 0) cmbSecurityQuestion.SelectedIndex = idx; } } catch { }
            txtSecurityAnswer.Text = "";
            btnAdd.Enabled = false; btnUpdate.Enabled = true;
            bool active = row.Cells["Status"].Value.ToString() == "Active";
            btnActivate.Enabled = !active; btnDeactivate.Enabled = active;
        }

        private void ClearForm()
        {
            selectedUserId = -1; txtUsername.Text = ""; txtUsername.Enabled = true; txtPassword.Text = "";
            txtFullName.Text = ""; txtEmail.Text = ""; cmbRole.SelectedIndex = 0; cmbSecurityQuestion.SelectedIndex = 0; txtSecurityAnswer.Text = "";
            btnAdd.Enabled = true; btnUpdate.Enabled = false; btnActivate.Enabled = false; btnDeactivate.Enabled = false; dgvUsers.ClearSelection();
        }

        private bool ValidateForm(bool isUpdate)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text)) { MessageBox.Show("Username is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (!isUpdate && string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("Password is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (!isUpdate && txtPassword.Text.Length < 4) { MessageBox.Show("Password must be at least 4 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtFullName.Text)) { MessageBox.Show("Full Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { MessageBox.Show("Email is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            if (!isUpdate && string.IsNullOrWhiteSpace(txtSecurityAnswer.Text)) { MessageBox.Show("Security Answer is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false; }
            return true;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm(false)) return;
            try
            {
                if (Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM users WHERE username=@u", new MySqlParameter("@u", txtUsername.Text.Trim()))) > 0) { MessageBox.Show("Username already exists.", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                DatabaseHelper.ExecuteNonQuery("INSERT INTO users (username,password_hash,full_name,email,role,security_question,security_answer) VALUES (@u,@p,@n,@e,@r,@sq,@sa)",
                    new MySqlParameter("@u", txtUsername.Text.Trim()), new MySqlParameter("@p", DatabaseHelper.HashPassword(txtPassword.Text)),
                    new MySqlParameter("@n", txtFullName.Text.Trim()), new MySqlParameter("@e", txtEmail.Text.Trim()),
                    new MySqlParameter("@r", cmbRole.SelectedItem.ToString()), new MySqlParameter("@sq", cmbSecurityQuestion.SelectedItem.ToString()),
                    new MySqlParameter("@sa", DatabaseHelper.HashPassword(txtSecurityAnswer.Text.Trim().ToLower())));
                MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); LoadUsers(txtSearch.Text.Trim());
            }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedUserId < 0 || !ValidateForm(true)) return;
            try
            {
                string q = "UPDATE users SET full_name=@n, email=@e, role=@r, security_question=@sq";
                var ps = new System.Collections.Generic.List<MySqlParameter> { new MySqlParameter("@n", txtFullName.Text.Trim()), new MySqlParameter("@e", txtEmail.Text.Trim()), new MySqlParameter("@r", cmbRole.SelectedItem.ToString()), new MySqlParameter("@sq", cmbSecurityQuestion.SelectedItem.ToString()), new MySqlParameter("@id", selectedUserId) };
                if (!string.IsNullOrWhiteSpace(txtPassword.Text)) { if (txtPassword.Text.Length < 4) { MessageBox.Show("Password must be at least 4 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } q += ", password_hash=@p"; ps.Add(new MySqlParameter("@p", DatabaseHelper.HashPassword(txtPassword.Text))); }
                if (!string.IsNullOrWhiteSpace(txtSecurityAnswer.Text)) { q += ", security_answer=@sa"; ps.Add(new MySqlParameter("@sa", DatabaseHelper.HashPassword(txtSecurityAnswer.Text.Trim().ToLower()))); }
                q += " WHERE user_id=@id";
                DatabaseHelper.ExecuteNonQuery(q, ps.ToArray());
                MessageBox.Show("Account updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm(); LoadUsers(txtSearch.Text.Trim());
            }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnActivate_Click(object sender, EventArgs e)
        {
            if (selectedUserId < 0) return;
            if (MessageBox.Show("Activate this account?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { DatabaseHelper.ExecuteNonQuery("UPDATE users SET is_active=1 WHERE user_id=@id", new MySqlParameter("@id", selectedUserId)); MessageBox.Show("Account activated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearForm(); LoadUsers(txtSearch.Text.Trim()); }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnDeactivate_Click(object sender, EventArgs e)
        {
            if (selectedUserId < 0) return;
            if (MessageBox.Show("Deactivate this account? The user will not be able to log in.", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { DatabaseHelper.ExecuteNonQuery("UPDATE users SET is_active=0 WHERE user_id=@id", new MySqlParameter("@id", selectedUserId)); MessageBox.Show("Account deactivated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); ClearForm(); LoadUsers(txtSearch.Text.Trim()); }
            catch (Exception ex) { MessageBox.Show("Error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
