using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace InfoSystem
{
    public class PatientReportForm : Form
    {
        private DataGridView dgv;
        private DataTable currentData;
        private ComboBox cmbFilter;
        private DateTimePicker dtFrom, dtTo;
        private string currentUser;

        public PatientReportForm(string username = "admin")
        {
            currentUser = username;
            this.Text = "Patient Registration Report";
            this.Size = new Size(1000, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(248, 250, 252);
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            // ── Header ──────────────────────────────────────────────────
            Panel header = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Color.White };
            header.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Color.FromArgb(226, 232, 240)), 0, 109, header.Width, 109);

            Label title = new Label { Text = "Patient Registration Report", Font = new Font("Segoe UI Semibold", 18), ForeColor = Color.FromArgb(15, 23, 42), Location = new Point(20, 12), AutoSize = true };
            Label subTitle = new Label { Text = "DermaClinic Dermatology Center", Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(100, 116, 139), Location = new Point(22, 46), AutoSize = true };

            // Filter controls
            Label lblFilter = new Label { Text = "Gender:", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(22, 78), AutoSize = true };
            cmbFilter = new ComboBox { Location = new Point(80, 75), Width = 120, Font = new Font("Segoe UI", 10), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbFilter.Items.AddRange(new string[] { "All", "Male", "Female", "Other" });
            cmbFilter.SelectedIndex = 0;

            Label lblFrom = new Label { Text = "From:", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(215, 78), AutoSize = true };
            dtFrom = new DateTimePicker { Location = new Point(258, 74), Width = 135, Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
            Label lblTo = new Label { Text = "To:", Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(71, 85, 105), Location = new Point(402, 78), AutoSize = true };
            dtTo = new DateTimePicker { Location = new Point(426, 74), Width = 135, Font = new Font("Segoe UI", 10), Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            Button btnApply = MakeBtn("Apply Filters", 575, 73, 110, 30, Color.FromArgb(14, 165, 233));
            btnApply.Click += (s, e) => LoadData();

            Button btnExport = MakeBtn("📥 Export to Excel", 700, 73, 155, 30, Color.FromArgb(34, 197, 94));
            btnExport.Click += BtnExport_Click;

            header.Controls.AddRange(new Control[] { title, subTitle, lblFilter, cmbFilter, lblFrom, dtFrom, lblTo, dtTo, btnApply, btnExport });

            // ── DataGridView ─────────────────────────────────────────────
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
                string q = @"SELECT patient_id AS 'ID', 
                    CONCAT(first_name,' ',last_name) AS 'Full Name',
                    date_of_birth AS 'Date of Birth',
                    gender AS 'Gender',
                    contact_number AS 'Contact',
                    email AS 'Email',
                    skin_type AS 'Skin Type',
                    CASE WHEN is_active=1 THEN 'Active' ELSE 'Inactive' END AS 'Status',
                    DATE(registered_at) AS 'Registered Date',
                    registered_by AS 'Registered By'
                    FROM patients
                    WHERE DATE(registered_at) BETWEEN @fr AND @to";

                var ps = new System.Collections.Generic.List<MySqlParameter>
                {
                    new MySqlParameter("@fr", dtFrom.Value.ToString("yyyy-MM-dd")),
                    new MySqlParameter("@to", dtTo.Value.ToString("yyyy-MM-dd"))
                };

                if (cmbFilter.SelectedItem.ToString() != "All")
                {
                    q += " AND gender=@gen";
                    ps.Add(new MySqlParameter("@gen", cmbFilter.SelectedItem.ToString()));
                }
                q += " ORDER BY registered_at DESC";

                currentData = DatabaseHelper.ExecuteQuery(q, ps.ToArray());
                dgv.DataSource = currentData;

                if (dgv.Columns.Contains("ID")) { dgv.Columns["ID"].Width = 50; dgv.Columns["ID"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None; }
            }
            catch (Exception ex) { MessageBox.Show("Error loading data:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            if (currentData == null || currentData.Rows.Count == 0) { MessageBox.Show("No data to export.", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            // Chart: column 3 = Gender won't be numeric; let's build a summary table for the chart
            DataTable chartDt = BuildGenderSummary();
            ExcelExporter.Export(currentData, "Patient Registration Report", currentUser, "Patient Count by Gender", -1);
        }

        private DataTable BuildGenderSummary()
        {
            var dt = new DataTable();
            dt.Columns.Add("Gender"); dt.Columns.Add("Count", typeof(int));
            foreach (string g in new[] { "Male", "Female", "Other" })
            {
                int cnt = 0;
                foreach (DataRow row in currentData.Rows)
                    if (row["Gender"].ToString() == g) cnt++;
                dt.Rows.Add(g, cnt);
            }
            return dt;
        }

        private DataGridView BuildGrid()
        {
            var g = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            g.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(15, 23, 42), ForeColor = Color.White, Font = new Font("Segoe UI Semibold", 9), SelectionBackColor = Color.FromArgb(15, 23, 42) };
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeight = 38;
            g.DefaultCellStyle = new DataGridViewCellStyle { Font = new Font("Segoe UI", 9), ForeColor = Color.FromArgb(30, 41, 59), Padding = new Padding(3), SelectionBackColor = Color.FromArgb(224, 242, 254), SelectionForeColor = Color.FromArgb(15, 23, 42) };
            g.RowTemplate.Height = 34;
            g.GridColor = Color.FromArgb(241, 245, 249);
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
