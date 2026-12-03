
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HospitalManagementSystem.Forms.Admissions;

namespace HospitalManagementSystem.Forms.Reports
{
    public class AdmissionReportForm : Form
    {
        private DataGridView reportGrid = new DataGridView();
        private TextBox searchText = new TextBox();
        private ComboBox statusCombo = new ComboBox();
        private Label countLabel = new Label();

        public AdmissionReportForm()
        {
            InitializeInterface();
            LoadReport();
        }

        private void InitializeInterface()
        {
            Text = "Admission Report";
            Size = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            Label heading = new Label
            {
                Text = "Hospital Admission Report",
                Location = new Point(25, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };
            Controls.Add(heading);

            searchText = new TextBox
            {
                Location = new Point(25, 80),
                Size = new Size(350, 35),
                PlaceholderText = "Search patient, admission ID or room..."
            };
            searchText.TextChanged += (s, e) => LoadReport();
            Controls.Add(searchText);

            statusCombo = new ComboBox
            {
                Location = new Point(390, 80),
                Size = new Size(180, 35),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            statusCombo.Items.AddRange(new object[]
            {
                "All", "Admitted", "Pending", "Discharged"
            });
            statusCombo.SelectedIndex = 0;
            statusCombo.SelectedIndexChanged +=
                (s, e) => LoadReport();
            Controls.Add(statusCombo);

            countLabel = new Label
            {
                Text = "Records: 0",
                Location = new Point(600, 87),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            Controls.Add(countLabel);

            reportGrid = new DataGridView
            {
                Location = new Point(25, 135),
                Size = new Size(1030, 390),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            Controls.Add(reportGrid);

            Button refreshButton = CreateButton("Refresh", 25, 550);
            Button exportButton = CreateButton("Export CSV", 190, 550);
            Button closeButton = CreateButton("Close", 355, 550);

            refreshButton.Click += (s, e) => LoadReport();
            exportButton.Click += (s, e) => ExportReport();
            closeButton.Click += (s, e) => Close();
        }

        private Button CreateButton(string text, int x, int y)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(150, 42),
                BackColor = Color.FromArgb(35, 105, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Controls.Add(button);
            return button;
        }

        private void LoadReport()
        {
            string search = searchText.Text.Trim().ToLower();
            string status = statusCombo.Text;

            var records = AdmissionForm.Admissions
                .Where(a =>
                    (status == "All" || a.Status == status) &&
                    (a.PatientName.ToLower().Contains(search) ||
                     a.AdmissionId.ToLower().Contains(search) ||
                     a.Department.ToLower().Contains(search) ||
                     a.BedNumber.ToLower().Contains(search)))
                .Select(a => new
                {
                    a.AdmissionId,
                    a.PatientName,
                    a.Department,
                    a.BedNumber,
                    AdmissionDate = a.AdmissionDate.ToShortDateString(),
                    DischargeDate = a.DischargeDate.HasValue
                        ? a.DischargeDate.Value.ToShortDateString()
                        : "Not discharged",
                    a.Reason,
                    a.Status
                })
                .ToList();

            reportGrid.DataSource = null;
            reportGrid.DataSource = records;
            countLabel.Text = "Records: " + records.Count;
        }

        private void ExportReport()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "AdmissionReport.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder csv = new StringBuilder();

                csv.AppendLine(
                    "Admission ID,Patient,Department,Bed,Admission Date,Discharge Date,Reason,Status");

                foreach (AdmissionForm.AdmissionRecord a
                         in AdmissionForm.Admissions)
                {
                    string dischargeDate = a.DischargeDate.HasValue
                        ? a.DischargeDate.Value.ToShortDateString()
                        : "Not discharged";

                    string[] values =
                    {
                        a.AdmissionId,
                        a.PatientName,
                        a.Department,
                        a.BedNumber,
                        a.AdmissionDate.ToShortDateString(),
                        dischargeDate,
                        a.Reason,
                        a.Status
                    };

                    csv.AppendLine(string.Join(",",
                        values.Select(EscapeCsv)));
                }

                File.WriteAllText(dialog.FileName, csv.ToString(),
                    Encoding.UTF8);

                MessageBox.Show(
                    "Admission report exported successfully.",
                    "Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private string EscapeCsv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadReport();
        }
    }
}
