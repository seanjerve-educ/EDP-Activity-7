using System;
using System.Drawing;
using System.Windows.Forms;

namespace InfoSystem
{
    public class ReportGeneratorForm : Form
    {
        public ReportGeneratorForm()
        {
            this.Text = "Report Generator";
            this.Size = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            Panel headerPanel = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = Color.White };
            headerPanel.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, headerPanel.ClientRectangle, Color.White, 0, ButtonBorderStyle.None, Color.White, 0, ButtonBorderStyle.None, Color.White, 0, ButtonBorderStyle.None, Color.FromArgb(226, 232, 240), 1, ButtonBorderStyle.Solid);
            
            Label title = new Label { Text = "Reports", Font = new Font("Segoe UI Semibold", 18), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 15), AutoSize = true };

            ComboBox cmbType = new ComboBox { Location = new Point(25, 60), Width = 200, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new string[] { "User Activity", "Financial Audit", "Error Logs", "System Access" });
            cmbType.SelectedIndex = 0;

            DateTimePicker dtFrom = new DateTimePicker { Location = new Point(245, 60), Width = 150, Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short };
            DateTimePicker dtTo = new DateTimePicker { Location = new Point(415, 60), Width = 150, Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short };

            Button btnGenerate = new Button { Text = "Apply Filters", Location = new Point(585, 58), Width = 110, Height = 30, BackColor = Color.FromArgb(14, 165, 233), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnGenerate.FlatAppearance.BorderSize = 0;

            headerPanel.Controls.Add(title);
            headerPanel.Controls.Add(cmbType);
            headerPanel.Controls.Add(dtFrom);
            headerPanel.Controls.Add(dtTo);
            headerPanel.Controls.Add(btnGenerate);

            DataGridView dataGrid = new DataGridView { 
                Dock = DockStyle.Fill, 
                BackgroundColor = Color.White, 
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            };

            dataGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dataGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            dataGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10);
            dataGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dataGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGrid.ColumnHeadersHeight = 40;

            dataGrid.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGrid.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dataGrid.DefaultCellStyle.Padding = new Padding(5, 5, 5, 5);
            dataGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dataGrid.RowTemplate.Height = 40;
            dataGrid.GridColor = Color.FromArgb(226, 232, 240);

            dataGrid.Columns.Add("id", "Record ID");
            dataGrid.Columns.Add("date", "Date/Time");
            dataGrid.Columns.Add("user", "User Assigned");
            dataGrid.Columns.Add("action", "Activity detail");
            dataGrid.Columns.Add("status", "Status");

            dataGrid.Rows.Add("REC-100", "04/15/2026 10:00", "admin", "System Startup", "Success");
            dataGrid.Rows.Add("REC-101", "04/15/2026 10:15", "seanjerve", "Generated user activity report", "Success");
            dataGrid.Rows.Add("REC-102", "04/15/2026 11:30", "guest", "Failed login attempt", "Failed");
            
            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            Panel paddingPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            paddingPanel.Controls.Add(dataGrid);

            this.Controls.Add(paddingPanel);
            this.Controls.Add(headerPanel);
        }
    }
}
