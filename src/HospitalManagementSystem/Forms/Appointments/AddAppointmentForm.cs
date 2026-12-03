
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HospitalManagementSystem.Forms.Patients;
using HospitalManagementSystem.Forms.Doctors;

namespace HospitalManagementSystem.Forms.Appointments
{
    public class AddAppointmentForm : Form
    {
        private ComboBox patientCombo = new ComboBox();
        private ComboBox doctorCombo = new ComboBox();
        private DateTimePicker datePicker = new DateTimePicker();
        private DateTimePicker timePicker = new DateTimePicker();
        private TextBox reasonText = new TextBox();
        private ComboBox statusCombo = new ComboBox();

        public AddAppointmentForm()
        {
            InitializeInterface();
            LoadPatients();
            LoadDoctors();
        }

        private void InitializeInterface()
        {
            Text = "Add New Appointment";
            Size = new Size(650, 680);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label heading = new Label
            {
                Text = "Schedule New Appointment",
                Location = new Point(30, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 80)
            };

            Controls.Add(heading);

            AddLabel("Select Patient", 35, 90);
            patientCombo = AddComboBox(35, 120, 550);

            AddLabel("Select Doctor", 35, 175);
            doctorCombo = AddComboBox(35, 205, 550);

            AddLabel("Appointment Date", 35, 260);
            datePicker = new DateTimePicker
            {
                Location = new Point(35, 290),
                Size = new Size(550, 35),
                Format = DateTimePickerFormat.Short,
                MinDate = DateTime.Today
            };
            Controls.Add(datePicker);

            AddLabel("Appointment Time", 35, 345);
            timePicker = new DateTimePicker
            {
                Location = new Point(35, 375),
                Size = new Size(550, 35),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            Controls.Add(timePicker);

            AddLabel("Appointment Reason", 35, 430);
            reasonText = new TextBox
            {
                Location = new Point(35, 460),
                Size = new Size(550, 65),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            Controls.Add(reasonText);

            AddLabel("Status", 35, 535);
            statusCombo = AddComboBox(35, 565, 250);
            statusCombo.Items.AddRange(
                new object[] { "Scheduled", "Completed", "Cancelled" });
            statusCombo.SelectedIndex = 0;

            Button saveButton = CreateButton("Save Appointment", 35, 605,
                Color.FromArgb(30, 120, 190));

            Button cancelButton = CreateButton("Cancel", 350, 605,
                Color.FromArgb(180, 70, 70));

            saveButton.Click += (sender, e) => SaveAppointment();
            cancelButton.Click += (sender, e) => Close();
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
        }

        private ComboBox AddComboBox(int x, int y, int width)
        {
            ComboBox combo = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 35),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Controls.Add(combo);
            return combo;
        }

        private Button CreateButton(string text, int x, int y, Color color)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(235, 40),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };

            Controls.Add(button);
            return button;
        }

        private void LoadPatients()
        {
            patientCombo.Items.Clear();

            foreach (PatientForm.PatientRecord patient in PatientForm.Patients)
            {
                patientCombo.Items.Add(
                    patient.PatientId + " - " + patient.FullName);
            }

            if (patientCombo.Items.Count > 0)
                patientCombo.SelectedIndex = 0;
        }

        private void LoadDoctors()
        {
            doctorCombo.Items.Clear();

            foreach (DoctorForm.DoctorRecord doctor in DoctorForm.Doctors)
            {
                doctorCombo.Items.Add(
                    doctor.DoctorId + " - " + doctor.FullName +
                    " (" + doctor.Specialization + ")");
            }

            if (doctorCombo.Items.Count > 0)
                doctorCombo.SelectedIndex = 0;
        }

        private void SaveAppointment()
        {
            if (PatientForm.Patients.Count == 0)
            {
                MessageBox.Show("Register a patient before scheduling an appointment.",
                    "Patient Required", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (DoctorForm.Doctors.Count == 0)
            {
                MessageBox.Show("Register a doctor before scheduling an appointment.",
                    "Doctor Required", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (patientCombo.SelectedIndex < 0 ||
                doctorCombo.SelectedIndex < 0)
            {
                MessageBox.Show("Please select both a patient and a doctor.");
                return;
            }

            if (string.IsNullOrWhiteSpace(reasonText.Text))
            {
                MessageBox.Show("Please enter the appointment reason.");
                reasonText.Focus();
                return;
            }

            PatientForm.PatientRecord patient =
                PatientForm.Patients[patientCombo.SelectedIndex];

            DoctorForm.DoctorRecord doctor =
                DoctorForm.Doctors[doctorCombo.SelectedIndex];

            DateTime appointmentDate = datePicker.Value.Date;
            string appointmentTime = timePicker.Value.ToString("hh:mm tt");

            bool duplicate = AppointmentForm.Appointments.Any(a =>
                a.DoctorName == doctor.FullName &&
                a.AppointmentDate.Date == appointmentDate &&
                a.AppointmentTime == appointmentTime &&
                a.Status == "Scheduled");

            if (duplicate)
            {
                MessageBox.Show(
                    "This doctor already has a scheduled appointment at that time.",
                    "Schedule Conflict", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            AppointmentForm.AppointmentRecord appointment =
                new AppointmentForm.AppointmentRecord
                {
                    AppointmentId = AppointmentForm.GenerateAppointmentId(),
                    PatientName = patient.FullName,
                    DoctorName = doctor.FullName,
                    Department = doctor.Department,
                    AppointmentDate = appointmentDate,
                    AppointmentTime = appointmentTime,
                    Reason = reasonText.Text.Trim(),
                    Status = statusCombo.Text,
                    CreatedDate = DateTime.Now
                };

            AppointmentForm.Appointments.Add(appointment);

            MessageBox.Show(
                "Appointment registered successfully.\nAppointment ID: " +
                appointment.AppointmentId,
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
