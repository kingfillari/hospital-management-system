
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
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            Label heading = new Label
            {
                Text = "Patient Records Report",
                Location = new Point(25, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };
            Controls.Add(heading);

            searchText = new TextBox
            {
                Location = new Point(25, 80),
                Size = new Size(400, 35),
                PlaceholderText = "Search patient name, ID, phone..."
            };
            searchText.TextChanged += (s, e) => LoadReport();
            Controls.Add(searchText);

            countLabel = new Label
            {
                Text = "Total patients: 0",
                Location = new Point(450, 87),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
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

            var patients = PatientForm.Patients
                .Where(p =>
                    p.PatientId.ToLower().Contains(search) ||
                    p.FullName.ToLower().Contains(search) ||
                    p.Phone.ToLower().Contains(search) ||
                    p.Gender.ToLower().Contains(search))
                .Select(p => new
                {
                    p.PatientId,
                    p.FullName,
                    p.Gender,
                    DateOfBirth = p.DateOfBirth.ToShortDateString(),
                    p.Phone,
                    p.Email,
                    p.BloodGroup,
                    p.Address,
                    RegistrationDate = p.RegistrationDate.ToShortDateString()
                })
                .ToList();

            reportGrid.DataSource = null;
            reportGrid.DataSource = patients;
            countLabel.Text = "Matching patients: " + patients.Count;
        }

        private void ExportReport()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "PatientReport.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder csv = new StringBuilder();

                csv.AppendLine(
                    "Patient ID,Full Name,Gender,Date of Birth,Phone,Email,Blood Group,Address,Registration Date");

                foreach (PatientForm.PatientRecord patient in PatientForm.Patients)
                {
                    string[] values =
                    {
                        patient.PatientId,
                        patient.FullName,
                        patient.Gender,
                        patient.DateOfBirth.ToShortDateString(),
                        patient.Phone,
                        patient.Email,
                        patient.BloodGroup,
                        patient.Address,
                        patient.RegistrationDate.ToShortDateString()
                    };

                    csv.AppendLine(string.Join(",", values.Select(EscapeCsv)));
                }

                File.WriteAllText(dialog.FileName, csv.ToString(),
                    Encoding.UTF8);

                MessageBox.Show("Patient report exported successfully.");
            }
        }

        private string EscapeCsv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
