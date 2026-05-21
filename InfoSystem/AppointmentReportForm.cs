using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace InfoSystem
{
    public class AppointmentReportForm : Form
    {
        private DataGridView dgv;
        private DataTable currentData;
        private ComboBox cmbStatus;
        private DateTimePicker dtFrom, dtTo;
        private string currentUser;

        public AppointmentReportForm(string username = "admin")
        {
            currentUser = username;
            this.Text = "Appointment Report";
            this.Size = new Size(1050, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            Panel header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Color.White };
            header.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), 0, 109, header.Width, 109);

            Label title    = new Label { Text = "Appointment Booking Report",        Font = new Font("Segoe UI Semibold", 18), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 12), AutoSize = true };
            Label subTitle = new Label { Text = "DermaClinic Dermatology Center", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(22, 46), AutoSize = true };

            Label lblStatus = new Label { Text = "Status:", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(22, 78), AutoSize = true };
            cmbStatus = new ComboBox { Location = new Point(72, 75), Width = 130, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new string[] { "All", "Scheduled", "Completed", "Cancelled", "No Show" });
            cmbStatus.SelectedIndex = 0;

            Label lblFrom = new Label { Text = "From:", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(215, 78), AutoSize = true };
            dtFrom = new DateTimePicker { Location = new Point(258, 74), Width = 135, Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
            Label lblTo = new Label { Text = "To:", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(402, 78), AutoSize = true };
            dtTo = new DateTimePicker { Location = new Point(422, 74), Width = 135, Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            Button btnApply  = MakeBtn("Apply Filters",   570, 73, 110, 30, Color.FromArgb(14, 165, 233));
            Button btnExport = MakeBtn("📥 Export to Excel", 695, 73, 155, 30, Color.FromArgb(34, 197, 94));
            btnApply.Click  += (s, e) => LoadData();
            btnExport.Click += BtnExport_Click;

            header.Controls.AddRange(new Control[] { title, subTitle, lblStatus, cmbStatus, lblFrom, dtFrom, lblTo, dtTo, btnApply, btnExport });

            Panel bodyPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20, 15, 20, 20) };
            dgv = BuildGrid();
            dgv.Dock = DockStyle.Fill;
            bodyPanel.Controls.Add(dgv);

            this.Controls.Add(bodyPanel);
            this.Controls.Add(header);
        }

        private void LoadData()
        {
            try
            {
                string q = @"SELECT a.appointment_id AS 'ID',
                    CONCAT(p.first_name,' ',p.last_name) AS 'Patient',
                    d.full_name AS 'Doctor',
                    a.appointment_date AS 'Date',
                    a.appointment_time AS 'Time',
                    a.reason AS 'Reason',
                    a.status AS 'Status',
                    a.created_by AS 'Booked By'
                    FROM appointments a
                    JOIN patients p ON a.patient_id=p.patient_id
                    JOIN doctors  d ON a.doctor_id=d.doctor_id
                    WHERE a.appointment_date BETWEEN @fr AND @to";

                var ps = new System.Collections.Generic.List<MySqlParameter>
                {
                    new MySqlParameter("@fr", dtFrom.Value.ToString("yyyy-MM-dd")),
                    new MySqlParameter("@to", dtTo.Value.ToString("yyyy-MM-dd"))
                };

                if (cmbStatus.SelectedItem.ToString() != "All")
                {
                    q += " AND a.status=@st";
                    ps.Add(new MySqlParameter("@st", cmbStatus.SelectedItem.ToString()));
                }
                q += " ORDER BY a.appointment_date DESC, a.appointment_time DESC";

                currentData = DatabaseHelper.ExecuteQuery(q, ps.ToArray());
                dgv.DataSource = currentData;

                if (dgv.Columns.Contains("ID")) { dgv.Columns["ID"].Width = 50; dgv.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; }

                // Color-code status
                dgv.CellFormatting -= DgvCellFormatting;
                dgv.CellFormatting += DgvCellFormatting;
            }
            catch (Exception ex) { MessageBox.Show("Error loading data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DgvCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].HeaderText == "Status" && e.Value != null)
            {
                switch (e.Value.ToString())
                {
                    case "Scheduled": e.CellStyle.ForeColor = Color.FromArgb(14, 165, 233);  break;
                    case "Completed": e.CellStyle.ForeColor = Color.FromArgb(16, 185, 129);  break;
                    case "Cancelled": e.CellStyle.ForeColor = Color.FromArgb(239, 68, 68);   break;
                    case "No Show":   e.CellStyle.ForeColor = Color.FromArgb(245, 158, 11);  break;
                }
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (currentData == null || currentData.Rows.Count == 0) { MessageBox.Show("No data to export.", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            // Build a status-count summary for chart (Sheet 2)
            DataTable chartDt = BuildStatusSummary();
            // Export the main table with a virtual "count" chart on Status column (index 6)
            ExcelExporter.Export(currentData, "Appointment Booking Report", currentUser, "Appointments by Status", 6);
        }

        private DataTable BuildStatusSummary()
        {
            var dt = new DataTable(); dt.Columns.Add("Status"); dt.Columns.Add("Count", typeof(int));
            foreach (string s in new[] { "Scheduled", "Completed", "Cancelled", "No Show" })
            {
                int cnt = 0; foreach (DataRow row in currentData.Rows) if (row["Status"].ToString() == s) cnt++; dt.Rows.Add(s, cnt);
            }
            return dt;
        }

        private DataGridView BuildGrid()
        {
            var g = new DataGridView
            {
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false, AllowUserToAddRows = false,
                RowHeadersVisible = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(15, 23, 42), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9), SelectionBackColor = Color.FromArgb(15, 23, 42) };
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeight = 38;
            g.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(30, 41, 59), Padding = new Padding(3), SelectionBackColor = Color.FromArgb(224, 242, 254), SelectionForeColor = Color.FromArgb(15, 23, 42) };
            g.RowTemplate.Height = 34; g.GridColor = Color.FromArgb(241, 245, 249);
            g.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 252) };
            return g;
        }

        private Button MakeBtn(string txt, int x, int y, int w, int h, Color bg)
        {
            var b = new Button { Text = txt, Location = new Point(x, y), Width = w, Height = h, BackColor = bg, ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0; return b;
        }
    }
}
