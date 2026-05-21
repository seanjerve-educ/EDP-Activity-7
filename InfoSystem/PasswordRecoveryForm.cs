using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace InfoSystem
{
    public class PasswordRecoveryForm : Form
    {
        private Panel stepPanel;
        private int currentStep = 1;
        private string recoveryUsername = "";
        private string securityQuestion = "";
        private Label lblTitle;
        private Label lblInstructions;

        public PasswordRecoveryForm()
        {
            this.Text = "Recover Password";
            this.Size = new Size(420, 420);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.White;

            lblTitle = new Label { Text = "Reset Password", Font = new Font("Segoe UI Semibold", 20), ForeColor = Color.FromArgb(30, 41, 59), Location = new Point(40, 25), AutoSize = true };
            lblInstructions = new Label { Text = "Step 1: Enter your username", Font = new Font("Segoe UI", 10), ForeColor = Color.Gray, Location = new Point(43, 68), AutoSize = true };

            // Step indicator
            Panel stepIndicator = new Panel { Location = new Point(43, 100), Size = new Size(320, 6), BackColor = Color.FromArgb(226, 232, 240) };
            Panel stepProgress = new Panel { Size = new Size(107, 6), BackColor = Color.FromArgb(14, 165, 233), Dock = DockStyle.Left };
            stepIndicator.Controls.Add(stepProgress);

            stepPanel = new Panel { Location = new Point(0, 120), Size = new Size(420, 200), BackColor = Color.White };

            LinkLabel lnkBack = new LinkLabel { Text = "Back to Login", Location = new Point(160, 345), Font = new Font("Segoe UI", 10), LinkColor = Color.Gray, LinkBehavior = LinkBehavior.HoverUnderline, AutoSize = true };
            lnkBack.Click += (s, e) => this.Close();

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblInstructions);
            this.Controls.Add(stepIndicator);
            this.Controls.Add(stepPanel);
            this.Controls.Add(lnkBack);

            ShowStep1();
        }

        private void ShowStep1()
        {
            stepPanel.Controls.Clear();
            currentStep = 1;
            lblInstructions.Text = "Step 1: Enter your username";
            UpdateStepIndicator(1);

            Label lblUser = new Label { Text = "Username", Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(43, 20), AutoSize = true };
            TextBox txtUser = new TextBox { Location = new Point(45, 45), Width = 310, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle };

            Button btnNext = new Button { Text = "Verify Username", Location = new Point(45, 95), Width = 310, Height = 45, BackColor = Color.FromArgb(14, 165, 233), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 11), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnNext.FlatAppearance.BorderSize = 0;

            btnNext.Click += (s, e) =>
            {
                string username = txtUser.Text.Trim();
                if (string.IsNullOrEmpty(username))
                {
                    MessageBox.Show("Please enter a username.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    DataTable dt = DatabaseHelper.ExecuteQuery(
                        "SELECT security_question FROM users WHERE username = @user",
                        new MySqlParameter("@user", username));

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("Username not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    recoveryUsername = username;
                    securityQuestion = dt.Rows[0]["security_question"].ToString();
                    ShowStep2();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            stepPanel.Controls.Add(lblUser);
            stepPanel.Controls.Add(txtUser);
            stepPanel.Controls.Add(btnNext);
        }

        private void ShowStep2()
        {
            stepPanel.Controls.Clear();
            currentStep = 2;
            lblInstructions.Text = "Step 2: Answer your security question";
            UpdateStepIndicator(2);

            Label lblQ = new Label { Text = securityQuestion, Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.FromArgb(30, 41, 59), Location = new Point(43, 10), AutoSize = true, MaximumSize = new Size(310, 0) };
            Label lblAns = new Label { Text = "Your Answer", Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(43, 50), AutoSize = true };
            TextBox txtAnswer = new TextBox { Location = new Point(45, 75), Width = 310, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle };

            Button btnVerify = new Button { Text = "Verify Answer", Location = new Point(45, 125), Width = 310, Height = 45, BackColor = Color.FromArgb(14, 165, 233), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 11), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnVerify.FlatAppearance.BorderSize = 0;

            btnVerify.Click += (s, e) =>
            {
                string answer = txtAnswer.Text.Trim().ToLower();
                if (string.IsNullOrEmpty(answer))
                {
                    MessageBox.Show("Please enter your answer.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    string hashedAnswer = DatabaseHelper.HashPassword(answer);
                    object result = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM users WHERE username = @user AND security_answer = @ans",
                        new MySqlParameter("@user", recoveryUsername),
                        new MySqlParameter("@ans", hashedAnswer));

                    if (Convert.ToInt32(result) == 0)
                    {
                        MessageBox.Show("Incorrect answer. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    ShowStep3();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            stepPanel.Controls.Add(lblQ);
            stepPanel.Controls.Add(lblAns);
            stepPanel.Controls.Add(txtAnswer);
            stepPanel.Controls.Add(btnVerify);
        }

        private void ShowStep3()
        {
            stepPanel.Controls.Clear();
            currentStep = 3;
            lblInstructions.Text = "Step 3: Set your new password";
            UpdateStepIndicator(3);

            Label lblNew = new Label { Text = "New Password", Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(43, 15), AutoSize = true };
            TextBox txtNew = new TextBox { Location = new Point(45, 40), Width = 310, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true };

            Label lblConfirm = new Label { Text = "Confirm Password", Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(43, 80), AutoSize = true };
            TextBox txtConfirm = new TextBox { Location = new Point(45, 105), Width = 310, Font = new Font("Segoe UI", 12), BorderStyle = BorderStyle.FixedSingle, UseSystemPasswordChar = true };

            Button btnReset = new Button { Text = "Reset Password", Location = new Point(45, 155), Width = 310, Height = 45, BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 11), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnReset.FlatAppearance.BorderSize = 0;

            btnReset.Click += (s, e) =>
            {
                string newPass = txtNew.Text;
                string confirm = txtConfirm.Text;

                if (string.IsNullOrEmpty(newPass) || newPass.Length < 4)
                {
                    MessageBox.Show("Password must be at least 4 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (newPass != confirm)
                {
                    MessageBox.Show("Passwords do not match.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    string hash = DatabaseHelper.HashPassword(newPass);
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE users SET password_hash = @pass WHERE username = @user",
                        new MySqlParameter("@pass", hash),
                        new MySqlParameter("@user", recoveryUsername));

                    MessageBox.Show("Password has been reset successfully!\nYou can now log in with your new password.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            stepPanel.Controls.Add(lblNew);
            stepPanel.Controls.Add(txtNew);
            stepPanel.Controls.Add(lblConfirm);
            stepPanel.Controls.Add(txtConfirm);
            stepPanel.Controls.Add(btnReset);
        }

        private void UpdateStepIndicator(int step)
        {
            foreach (Control c in this.Controls)
            {
                if (c is Panel && c.Location.Y == 100 && c.Height == 6)
                {
                    Panel indicator = (Panel)c;
                    if (indicator.Controls.Count > 0)
                    {
                        int width = (int)(indicator.Width * step / 3.0);
                        indicator.Controls[0].Width = width;
                    }
                    break;
                }
            }
        }
    }
}
