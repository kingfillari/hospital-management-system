
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Appointments
{
    public class AppointmentListForm : Form
    {
        private DataGridView appointmentGrid = new DataGridView();
        private TextBox searchText = new TextBox();
        private ComboBox statusCombo = new ComboBox();

        public AppointmentListForm()
        {
            InitializeInterface();
            LoadAppointments();
        }

        private void InitializeInterface()
        {
            Text = "Appointment Records";
            Size = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9);

            Label heading = new Label
            {
                Text = "Appointment Records",
                Location = new Point(25, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };

            Controls.Add(heading);

            searchText = new TextBox
            {
                Location = new Point(25, 80),
                Size = new Size(350, 35),
                PlaceholderText = "Search patient, doctor or appointment ID..."
            };

            searchText.TextChanged += (sender, e) => LoadAppointments();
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
                (sender, e) => LoadAppointments();

            Controls.Add(statusCombo);

            appointmentGrid = new DataGridView
            {
                Location = new Point(25, 135),
                Size = new Size(1030, 380),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White
            };

            Controls.Add(appointmentGrid);

            Button refreshButton = CreateButton("Refresh", 25, 545);
            Button completeButton = CreateButton("Mark Completed", 190, 545);
            Button cancelButton = CreateButton("Cancel Appointment", 355, 545);
            Button deleteButton = CreateButton("Delete", 520, 545);
            Button closeButton = CreateButton("Close", 685, 545);

            refreshButton.Click += (sender, e) => LoadAppointments();
            completeButton.Click += (sender, e) =>
                ChangeSelectedStatus("Completed");
            cancelButton.Click += (sender, e) =>
                ChangeSelectedStatus("Cancelled");
            deleteButton.Click += (sender, e) => DeleteSelectedAppointment();
            closeButton.Click += (sender, e) => Close();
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

        private void LoadAppointments()
        {
            string search = searchText.Text.Trim().ToLower();
            string selectedStatus = statusCombo.Text;

            var records = AppointmentForm.Appointments
                .Where(a =>
                    (selectedStatus == "All" ||
                     a.Status == selectedStatus) &&
                    (a.AppointmentId.ToLower().Contains(search) ||
                     a.PatientName.ToLower().Contains(search) ||
                     a.DoctorName.ToLower().Contains(search) ||
                     a.Department.ToLower().Contains(search)))
                .Select(a => new
                {
                    a.AppointmentId,
                    a.PatientName,
                    a.DoctorName,
                    a.Department,
                    AppointmentDate = a.AppointmentDate.ToShortDateString(),
                    a.AppointmentTime,
                    a.Reason,
                    a.Status
                })
                .ToList();

            appointmentGrid.DataSource = null;
            appointmentGrid.DataSource = records;
        }

        private string? GetSelectedAppointmentId()
        {
            if (appointmentGrid.SelectedRows.Count == 0)
                return null;

            object? value = appointmentGrid.SelectedRows[0]
                .Cells["AppointmentId"].Value;

            return value?.ToString();
        }

        private AppointmentForm.AppointmentRecord? GetSelectedAppointment()
        {
            string? id = GetSelectedAppointmentId();

            if (id == null)
                return null;

            return AppointmentForm.Appointments.FirstOrDefault(
                a => a.AppointmentId == id);
        }

        private void ChangeSelectedStatus(string newStatus)
        {
            AppointmentForm.AppointmentRecord? appointment =
                GetSelectedAppointment();

            if (appointment == null)
            {
                MessageBox.Show("Please select an appointment first.");
                return;
            }

            appointment.Status = newStatus;
            LoadAppointments();

            MessageBox.Show("Appointment status updated successfully.");
        }

        private void DeleteSelectedAppointment()
        {
            AppointmentForm.AppointmentRecord? appointment =
                GetSelectedAppointment();

            if (appointment == null)
            {
                MessageBox.Show("Please select an appointment to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete appointment " +
                appointment.AppointmentId + "?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                AppointmentForm.Appointments.Remove(appointment);
                LoadAppointments();

                MessageBox.Show("Appointment deleted successfully.");
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadAppointments();
        }
    }
}
