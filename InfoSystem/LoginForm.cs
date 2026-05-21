using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace InfoSystem
{
    public class LoginForm : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;

        public LoginForm()
        {
            this.Text = "Login";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            Label lblTitle = new Label { Text = "Welcome Back", Font = new Font("Segoe UI Semibold", 22), ForeColor = Color.FromArgb(30, 41, 59), Location = new Point(40, 40), AutoSize = true };
            Label lblSub = new Label { Text = "Sign in to continue to InfoSystem", Font = new Font("Segoe UI", 10), ForeColor = Color.Gray, Location = new Point(43, 85), AutoSize = true };
            
            Label lblUser = new Label { Text = "Username", Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(43, 140), AutoSize = true };
            txtUser = new TextBox { Location = new Point(45, 165), Width = 300, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle };
            
            Label lblPass = new Label { Text = "Password", Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(43, 210), AutoSize = true };
            txtPass = new TextBox { Location = new Point(45, 235), Width = 300, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true };

            Button btnLogin = new Button { Text = "Login", Location = new Point(45, 290), Width = 300, Height = 45, BackColor = Color.FromArgb(14, 165, 233), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 11), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnLogin.FlatAppearance.BorderSize = 0;
            
            LinkLabel lnkForgot = new LinkLabel { Text = "Forgot Password?", Location = new Point(135, 355), Font = new Font("Segoe UI", 10), LinkColor = Color.FromArgb(14, 165, 233), LinkBehavior = LinkBehavior.HoverUnderline, AutoSize = true };

            btnLogin.Click += BtnLogin_Click;
            lnkForgot.Click += (s, e) => { this.Hide(); new PasswordRecoveryForm().ShowDialog(); this.Show(); };

            // Allow Enter key to trigger login
            txtPass.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { BtnLogin_Click(s, e); e.SuppressKeyPress = true; } };
            txtUser.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { txtPass.Focus(); e.SuppressKeyPress = true; } };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSub);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lnkForgot);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string hash = DatabaseHelper.HashPassword(password);
                string query = "SELECT user_id, full_name, role, is_active FROM users WHERE username = @user AND password_hash = @pass";
                DataTable dt = DatabaseHelper.ExecuteQuery(query,
                    new MySqlParameter("@user", username),
                    new MySqlParameter("@pass", hash));

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPass.Clear();
                    txtPass.Focus();
                    return;
                }

                DataRow row = dt.Rows[0];
                bool isActive = Convert.ToBoolean(row["is_active"]);

                if (!isActive)
                {
                    MessageBox.Show("Your account has been deactivated. Please contact an administrator.", "Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Login successful
                this.Hide();
                new DashboardForm(username, row["full_name"].ToString(), row["role"].ToString()).ShowDialog();
                // After Dashboard closes (logout), return to login
                txtUser.Clear();
                txtPass.Clear();
                this.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
