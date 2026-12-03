
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HospitalManagementSystem.Forms.Appointments;

namespace HospitalManagementSystem.Forms.Reports
{
    public class AppointmentReportForm : Form
    {
        private DataGridView reportGrid = new DataGridView();
        private TextBox searchText = new TextBox();
        private ComboBox statusCombo = new ComboBox();
        private Label countLabel = new Label();

        public AppointmentReportForm()
        {
            InitializeInterface();
            LoadReport();
        }

        private void InitializeInterface()
        {
            Text = "Appointment Report";
            Size = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            Label heading = new Label
            {
                Text = "Appointment Report",
                Location = new Point(25, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };
            Controls.Add(heading);

            searchText = new TextBox
            {
                Location = new Point(25, 80),
                Size = new Size(350, 35),
                PlaceholderText = "Search patient or doctor..."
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
                "All", "Scheduled", "Completed", "Cancelled"
            });
            statusCombo.SelectedIndex = 0;
            statusCombo.SelectedIndexChanged +=
                (s, e) => LoadReport();
            Controls.Add(statusCombo);

            countLabel = new Label
            {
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

            var records = AppointmentForm.Appointments
                .Where(a =>
                    (status == "All" || a.Status == status) &&
                    (a.PatientName.ToLower().Contains(search) ||
                     a.DoctorName.ToLower().Contains(search) ||
                     a.AppointmentId.ToLower().Contains(search)))
                .Select(a => new
                {
                    a.AppointmentId,
                    a.PatientName,
                    a.DoctorName,
                    a.Department,
                    Date = a.AppointmentDate.ToShortDateString(),
                    a.AppointmentTime,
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
                dialog.FileName = "AppointmentReport.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder csv = new StringBuilder();
                csv.AppendLine(
                    "Appointment ID,Patient,Doctor,Department,Date,Time,Reason,Status");

                foreach (AppointmentForm.AppointmentRecord a
                         in AppointmentForm.Appointments)
                {
                    string[] values =
                    {
                        a.AppointmentId,
                        a.PatientName,
                        a.DoctorName,
                        a.Department,
                        a.AppointmentDate.ToShortDateString(),
                        a.AppointmentTime,
                        a.Reason,
                        a.Status
                    };

                    csv.AppendLine(string.Join(",",
                        values.Select(EscapeCsv)));
                }

                File.WriteAllText(dialog.FileName, csv.ToString(),
                    Encoding.UTF8);

                MessageBox.Show("Appointment report exported successfully.");
            }
        }

        private string EscapeCsv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }
    }
}
