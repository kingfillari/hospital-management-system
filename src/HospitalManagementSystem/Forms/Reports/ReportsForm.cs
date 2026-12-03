
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HospitalManagementSystem.Forms.Patients;
using HospitalManagementSystem.Forms.Appointments;
using HospitalManagementSystem.Forms.Admissions;
using HospitalManagementSystem.Forms.Billing;

namespace HospitalManagementSystem.Forms.Reports
{
    public class ReportsForm : Form
    {
        private Label patientsLabel = new Label();
        private Label appointmentsLabel = new Label();
        private Label admissionsLabel = new Label();
        private Label paymentsLabel = new Label();

        public ReportsForm()
        {
            InitializeInterface();
            UpdateSummary();
        }

        private void InitializeInterface()
        {
            Text = "Hospital Reports";
            Size = new Size(950, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label heading = new Label
            {
                Text = "Hospital Reports Center",
                Location = new Point(30, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 80)
            };

            Label subtitle = new Label
            {
                Text = "Review patient, appointment, admission, and payment records.",
                Location = new Point(33, 72),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            Controls.Add(heading);
            Controls.Add(subtitle);

            CreateSummaryCard("Patients", patientsLabel, 30, 120);
            CreateSummaryCard("Appointments", appointmentsLabel, 250, 120);
            CreateSummaryCard("Admissions", admissionsLabel, 470, 120);
            CreateSummaryCard("Payments", paymentsLabel, 690, 120);

            CreateReportButton("Patient Report", 30, 340,
                () => OpenReport<PatientReportForm>());

            CreateReportButton("Appointment Report", 250, 340,
                () => OpenReport<AppointmentReportForm>());

            CreateReportButton("Admission Report", 470, 340,
                () => OpenReport<AdmissionReportForm>());

            CreateReportButton("Payment Report", 690, 340,
                () => OpenReport<PaymentReportForm>());

            Button refreshButton = new Button
            {
                Text = "Refresh Summary",
                Location = new Point(30, 450),
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(40, 120, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            refreshButton.Click += (s, e) => UpdateSummary();
            Controls.Add(refreshButton);

            Button closeButton = new Button
            {
                Text = "Close",
                Location = new Point(250, 450),
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(180, 70, 70),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            closeButton.Click += (s, e) => Close();
            Controls.Add(closeButton);
        }

        private void CreateSummaryCard(string title, Label value, int x, int y)
        {
            Panel panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(200, 150),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(15, 20),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            value.Text = "0";
            value.Location = new Point(15, 70);
            value.AutoSize = true;
            value.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            value.ForeColor = Color.FromArgb(35, 75, 120);

            panel.Controls.Add(titleLabel);
            panel.Controls.Add(value);
            Controls.Add(panel);
        }

        private void CreateReportButton(
            string text, int x, int y, Action action)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(200, 65),
                BackColor = Color.FromArgb(35, 105, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            button.Click += (s, e) => action();
            Controls.Add(button);
        }

        private void UpdateSummary()
        {
            patientsLabel.Text = PatientForm.Patients.Count.ToString();

            appointmentsLabel.Text =
                AppointmentForm.Appointments.Count.ToString();

            admissionsLabel.Text =
                AdmissionForm.Admissions.Count.ToString();

            paymentsLabel.Text =
                PaymentForm.Payments.Count.ToString();
        }

        private void OpenReport<T>() where T : Form, new()
        {
            using (T report = new T())
            {
                report.ShowDialog(this);
            }

            UpdateSummary();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            UpdateSummary();
        }
    }
}
