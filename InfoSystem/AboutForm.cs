using System;
using System.Drawing;
using System.Windows.Forms;

namespace InfoSystem
{
    public class AboutForm : Form
    {
        public AboutForm()
        {
            this.Text = "About";
            this.Size = new Size(350, 320);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;

            Label lblApp = new Label { Text = "InfoSystem", Font = new Font("Segoe UI Semibold", 22), ForeColor = Color.FromArgb(30, 41, 59), TextAlign = ContentAlignment.MiddleCenter, Location = new Point(0, 50), Width = 330 };
            
            Label lblVersion = new Label { Text = "Version 2.0 - Simple Modern UI", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(14, 165, 233), TextAlign = ContentAlignment.MiddleCenter, Location = new Point(0, 95), Width = 330 };
            
            Label lblRights = new Label { Text = "© 2026 Seanjerve.", Font = new Font("Segoe UI", 9), ForeColor = Color.Gray, TextAlign = ContentAlignment.MiddleCenter, Location = new Point(0, 130), Width = 330 };
            
            Label lblDesc = new Label { Text = "A modern, sleek overview system built for Activities 4 and 5.", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(71, 85, 105), TextAlign = ContentAlignment.MiddleCenter, Location = new Point(20, 160), AutoSize = false, Size = new Size(300, 40) };

            Button btnOk = new Button { Text = "Close", Location = new Point(120, 220), Width = 100, Height = 40, BackColor = Color.FromArgb(241, 245, 249), ForeColor = Color.FromArgb(30, 41, 59), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI Semibold", 10), Cursor = Cursors.Hand };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, e) => this.Close();

            this.Controls.Add(lblApp);
            this.Controls.Add(lblVersion);
            this.Controls.Add(lblRights);
            this.Controls.Add(lblDesc);
            this.Controls.Add(btnOk);
        }
    }
}
