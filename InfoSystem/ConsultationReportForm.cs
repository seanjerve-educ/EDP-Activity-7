using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace InfoSystem
{
    public class ConsultationReportForm : Form
    {
        private DataGridView dgv;
        private DataTable currentData;
        private DateTimePicker dtFrom, dtTo;
        private string currentUser;

        public ConsultationReportForm(string username = "admin")
        {
            currentUser = username;
            this.Text = "Consultation Report";
            this.Size = new Size(1100, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            Panel header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Color.White };
            header.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), 0, 109, header.Width, 109);

            Label title    = new Label { Text = "Consultation Records Report",       Font = new Font("Segoe UI Semibold", 18), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 12), AutoSize = true };
            Label subTitle = new Label { Text = "DermaClinic Dermatology Center", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(22, 46), AutoSize = true };

            Label lblFrom = new Label { Text = "From:", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(22, 78), AutoSize = true };
            dtFrom = new DateTimePicker { Location = new Point(65, 74), Width = 135, Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
            Label lblTo = new Label { Text = "To:", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(210, 78), AutoSize = true };
            dtTo = new DateTimePicker { Location = new Point(232, 74), Width = 135, Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            // Summary labels (will be updated after data load)
            Label lblTotalFee = new Label { Name = "lblTotalFee", Text = "Total Fees: —", Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.FromArgb(14, 165, 233), Location = new Point(390, 76), AutoSize = true };
            Label lblCount    = new Label { Name = "lblCount",    Text = "Records: —",    Font = new Font("Segoe UI Semibold", 10), ForeColor = Color.FromArgb(16, 185, 129), Location = new Point(530, 76), AutoSize = true };

            Button btnApply  = MakeBtn("Apply Filters",   660, 73, 110, 30, Color.FromArgb(14, 165, 233));
            Button btnExport = MakeBtn("📥 Export to Excel", 785, 73, 155, 30, Color.FromArgb(34, 197, 94));
            btnApply.Click  += (s, e) => LoadData();
            btnExport.Click += BtnExport_Click;

            header.Controls.AddRange(new Control[] { title, subTitle, lblFrom, dtFrom, lblTo, dtTo, lblTotalFee, lblCount, btnApply, btnExport });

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
                string q = @"SELECT c.consultation_id AS 'ID',
                    CONCAT(p.first_name,' ',p.last_name) AS 'Patient',
                    d.full_name AS 'Doctor',
                    c.consultation_date AS 'Date',
                    c.diagnosis AS 'Diagnosis',
                    c.treatment AS 'Treatment',
                    c.prescription AS 'Prescription',
                    c.follow_up_date AS 'Follow-up',
                    c.fee AS 'Fee (PHP)',
                    c.recorded_by AS 'Recorded By'
                    FROM consultations c
                    JOIN patients p ON c.patient_id=p.patient_id
                    JOIN doctors  d ON c.doctor_id=d.doctor_id
                    WHERE c.consultation_date BETWEEN @fr AND @to
                    ORDER BY c.consultation_date DESC";

                currentData = DatabaseHelper.ExecuteQuery(q,
                    new MySqlParameter("@fr", dtFrom.Value.ToString("yyyy-MM-dd")),
                    new MySqlParameter("@to", dtTo.Value.ToString("yyyy-MM-dd")));

                dgv.DataSource = currentData;
                if (dgv.Columns.Contains("ID")) { dgv.Columns["ID"].Width = 50; dgv.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; }

                // Update summary labels
                decimal total = 0;
                foreach (DataRow row in currentData.Rows)
                    try { total += Convert.ToDecimal(row["Fee (PHP)"]); } catch { }

                var lblFee   = (Label)this.Controls.Find("lblTotalFee", true)[0];
                var lblCount = (Label)this.Controls.Find("lblCount",    true)[0];
                lblFee.Text   = "Total Fees: ₱" + total.ToString("N2");
                lblCount.Text = "Records: " + currentData.Rows.Count;
            }
            catch (Exception ex) { MessageBox.Show("Error loading data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (currentData == null || currentData.Rows.Count == 0) { MessageBox.Show("No data to export.", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            // Chart on Fee column (index 8)
            ExcelExporter.Export(currentData, "Consultation Records Report", currentUser, "Fee (PHP)", 8);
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
