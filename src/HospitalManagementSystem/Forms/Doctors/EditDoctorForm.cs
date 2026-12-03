
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HospitalManagementSystem.Forms.Departments;

namespace HospitalManagementSystem.Forms.Doctors
{
    public class EditDoctorForm : Form
    {
        private readonly DoctorForm.DoctorRecord doctor;

        private TextBox nameTextBox;
        private TextBox phoneTextBox;
        private TextBox emailTextBox;
        private TextBox qualificationTextBox;

        private ComboBox genderComboBox;
        private ComboBox specializationComboBox;
        private ComboBox departmentComboBox;
        private ComboBox statusComboBox;

        private DateTimePicker joiningDatePicker;

        private Label doctorIdLabel;
        private Button updateButton;
        private Button cancelButton;

        public EditDoctorForm(DoctorForm.DoctorRecord doctor)
        {
            this.doctor = doctor ??
                throw new ArgumentNullException(nameof(doctor));

            InitializeComponent();
            LoadDepartments();
            LoadDoctorInformation();
        }

        private void InitializeComponent()
        {
            Text = "Edit Doctor Information";
            Size = new Size(750, 680);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.White
            };

            Label titleLabel = new Label
            {
                Text = "Edit Doctor Information",
                Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68),
                AutoSize = true,
                Location = new Point(25, 18)
            };

            doctorIdLabel = new Label
            {
                Text = "Doctor ID:",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 115, 175),
                AutoSize = true,
                Location = new Point(29, 65)
            };

            header.Controls.Add(titleLabel);
            header.Controls.Add(doctorIdLabel);

            Panel formPanel = new Panel
            {
                Location = new Point(25, 120),
                Size = new Size(680, 440),
                BackColor = Color.White
            };

            nameTextBox = CreateTextBox(175, 35);
            genderComboBox = CreateComboBox(175, 90);
            specializationComboBox = CreateComboBox(175, 145);
            departmentComboBox = CreateComboBox(175, 200);
            phoneTextBox = CreateTextBox(175, 255);
            emailTextBox = CreateTextBox(175, 310);

            qualificationTextBox = CreateTextBox(495, 35);
            statusComboBox = CreateComboBox(495, 90);

            AddLabel(formPanel, "Full Name:", 35, 40);
            AddLabel(formPanel, "Gender:", 35, 95);
            AddLabel(formPanel, "Specialization:", 35, 150);
            AddLabel(formPanel, "Department:", 35, 205);
            AddLabel(formPanel, "Phone Number:", 35, 260);
            AddLabel(formPanel, "Email:", 35, 315);

            AddLabel(formPanel, "Qualification:", 355, 40);
            AddLabel(formPanel, "Status:", 355, 95);
            AddLabel(formPanel, "Joining Date:", 355, 150);

            genderComboBox.Items.AddRange(
                new object[] { "Male", "Female", "Other" });

            specializationComboBox.Items.AddRange(
                new object[]
                {
                    "General Medicine",
                    "Cardiology",
                    "Pediatrics",
                    "Neurology",
                    "Surgery",
                    "Dermatology",
                    "Gynecology",
                    "Orthopedics",
                    "Radiology",
                    "Other"
                });

            statusComboBox.Items.AddRange(
                new object[] { "Available", "Unavailable" });

            joiningDatePicker = new DateTimePicker
            {
                Location = new Point(495, 145),
                Size = new Size(160, 30),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today
            };

            formPanel.Controls.Add(nameTextBox);
            formPanel.Controls.Add(genderComboBox);
            formPanel.Controls.Add(specializationComboBox);
            formPanel.Controls.Add(departmentComboBox);
            formPanel.Controls.Add(phoneTextBox);
            formPanel.Controls.Add(emailTextBox);
            formPanel.Controls.Add(qualificationTextBox);
            formPanel.Controls.Add(statusComboBox);
            formPanel.Controls.Add(joiningDatePicker);

            Label noteLabel = new Label
            {
                Text = "Update the information and save your changes.",
                AutoSize = true,
                ForeColor = Color.Gray,
                Location = new Point(35, 380)
            };

            formPanel.Controls.Add(noteLabel);

            updateButton = CreateButton(
                "Update Doctor",
                Color.FromArgb(30, 135, 105));

            updateButton.Location = new Point(405, 585);
            updateButton.Click += UpdateButton_Click;

            cancelButton = CreateButton(
                "Cancel",
                Color.FromArgb(180, 65, 65));

            cancelButton.Location = new Point(555, 585);
            cancelButton.Click += (sender, e) => Close();

            Controls.Add(header);
            Controls.Add(formPanel);
            Controls.Add(updateButton);
            Controls.Add(cancelButton);
        }

        private TextBox CreateTextBox(int x, int y)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(160, 30),
                Font = new Font("Segoe UI", 9.5F),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private ComboBox CreateComboBox(int x, int y)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(160, 30),
                Font = new Font("Segoe UI", 9.5F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
        }

        private void AddLabel(
            Control parent,
            string text,
            int x,
            int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            });
        }

        private Button CreateButton(string text, Color color)
        {
            return new Button
            {
                Text = text,
                Size = new Size(130, 40),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void LoadDepartments()
        {
            departmentComboBox.Items.Clear();

            foreach (DepartmentForm.DepartmentRecord department
                in DepartmentForm.Departments)
            {
                departmentComboBox.Items.Add(department.Name);
            }
        }

        private void LoadDoctorInformation()
        {
            doctorIdLabel.Text = $"Doctor ID: {doctor.DoctorId}";

            nameTextBox.Text = doctor.FullName;
            phoneTextBox.Text = doctor.Phone;
            emailTextBox.Text = doctor.Email;
            qualificationTextBox.Text = doctor.Qualification;

            genderComboBox.SelectedItem = doctor.Gender;

            specializationComboBox.SelectedItem =
                doctor.Specialization;

            if (!departmentComboBox.Items.Contains(doctor.Department))
            {
                departmentComboBox.Items.Add(doctor.Department);
            }

            departmentComboBox.SelectedItem = doctor.Department;
            statusComboBox.SelectedItem = doctor.Status;

            joiningDatePicker.Value =
                doctor.JoiningDate <= DateTime.Today
                    ? doctor.JoiningDate
                    : DateTime.Today;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                ShowError("Doctor name is required.");
                return false;
            }

            if (genderComboBox.SelectedIndex < 0 ||
                specializationComboBox.SelectedIndex < 0 ||
                departmentComboBox.SelectedIndex < 0 ||
                statusComboBox.SelectedIndex < 0)
            {
                ShowError("Please complete all selection fields.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(phoneTextBox.Text))
            {
                ShowError("Phone number is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(qualificationTextBox.Text))
            {
                ShowError("Qualification is required.");
                return false;
            }

            string email = emailTextBox.Text.Trim();

            if (!email.Contains('@') || !email.Contains('.'))
            {
                ShowError("Enter a valid email address.");
                return false;
            }

            return true;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(
                message,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void UpdateButton_Click(
            object? sender,
            EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            string email = emailTextBox.Text.Trim();

            bool duplicateEmail = DoctorForm.Doctors.Any(
                item => item.DoctorId != doctor.DoctorId &&
                item.Email.Equals(
                    email,
                    StringComparison.OrdinalIgnoreCase));

            if (duplicateEmail)
            {
                ShowError("Another doctor already uses this email.");
                return;
            }

            doctor.FullName = nameTextBox.Text.Trim();
            doctor.Gender = genderComboBox.Text;
            doctor.Specialization = specializationComboBox.Text;
            doctor.Department = departmentComboBox.Text;
            doctor.Phone = phoneTextBox.Text.Trim();
            doctor.Email = email;
            doctor.Qualification = qualificationTextBox.Text.Trim();
            doctor.Status = statusComboBox.Text;
            doctor.JoiningDate = joiningDatePicker.Value.Date;

            MessageBox.Show(
                "Doctor information updated successfully.",
                "Update Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
