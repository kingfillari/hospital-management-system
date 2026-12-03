
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HospitalManagementSystem.Forms.Patients;

namespace HospitalManagementSystem.Forms.Reports
{
    public class PatientReportForm : Form
    {
        private DataGridView reportGrid = new DataGridView();
        private TextBox searchText = new TextBox();
        private Label countLabel = new Label();

        public PatientReportForm()
        {
            InitializeInterface();
            LoadReport();
        }

        private void InitializeInterface()
        {
            Text = "Patient Report";
            Size = new Size(1100, 650);
            MinimumSize = new Size(900, 550);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            Label heading = new Label
            {
                Text = "Patient Records Report",
                Location = new Point(25, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 55, 80)
            };

            Controls.Add(heading);

            searchText = new TextBox
            {
                Location = new Point(25, 80),
                Size = new Size(400, 35),
                Font = new Font("Segoe UI", 10),
                PlaceholderText = "Search patient name, ID, phone..."
            };

            searchText.TextChanged += (s, e) => LoadReport();
            Controls.Add(searchText);

            countLabel = new Label
            {
                Text = "Total patients: 0",
                Location = new Point(450, 87),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 105, 160)
            };

            Controls.Add(countLabel);

            reportGrid = new DataGridView
            {
                Location = new Point(25, 135),
                Size = new Size(1030, 390),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9),
                ColumnHeadersHeight = 40,
                EnableHeadersVisualStyles = false
            };

            reportGrid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 105, 160);

            reportGrid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            reportGrid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            reportGrid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(245, 248, 252);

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
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;

            Controls.Add(button);

            return button;
        }

        private void LoadReport()
        {
            string search = searchText.Text.Trim();

            var patients = PatientForm.Patients
                .Where(p =>
                    p.PatientId.ToString().Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ||

                    p.FullName.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ||

                    p.Phone.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase) ||

                    p.Gender.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase))
                .Select(p => new
                {
                    PatientID = p.PatientId.ToString(),
                    p.FullName,
                    p.Gender,
                    DateOfBirth = p.DateOfBirth.ToShortDateString(),
                    p.Phone,
                    p.Email,
                    p.BloodGroup,
                    p.Address,
                    RegistrationDate =
                        p.RegistrationDate.ToShortDateString()
                })
                .ToList();

            reportGrid.DataSource = null;
            reportGrid.DataSource = patients;

            countLabel.Text =
                $"Matching patients: {patients.Count}";
        }

        private void ExportReport()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "PatientReport.csv";
                dialog.Title = "Export Patient Report";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    StringBuilder csv = new StringBuilder();

                    csv.AppendLine(
                        "Patient ID,Full Name,Gender,Date of Birth," +
                        "Phone,Email,Blood Group,Address,Registration Date");

                    foreach (PatientForm.PatientRecord patient
                             in PatientForm.Patients)
                    {
                        string[] values =
                        {
                            patient.PatientId.ToString(),
                            patient.FullName,
                            patient.Gender,
                            patient.DateOfBirth.ToShortDateString(),
                            patient.Phone,
                            patient.Email,
                            patient.BloodGroup,
                            patient.Address,
                            patient.RegistrationDate.ToShortDateString()
                        };

                        csv.AppendLine(
                            string.Join(",", values.Select(EscapeCsv)));
                    }

                    File.WriteAllText(
                        dialog.FileName,
                        csv.ToString(),
                        Encoding.UTF8);

                    MessageBox.Show(
                        "Patient report exported successfully.",
                        "Export Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Failed to export patient report.\n\n" + ex.Message,
                        "Export Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private string EscapeCsv(string value)
        {
            return "\"" +
                   (value ?? string.Empty).Replace("\"", "\"\"") +
                   "\"";
        }
    }
}
