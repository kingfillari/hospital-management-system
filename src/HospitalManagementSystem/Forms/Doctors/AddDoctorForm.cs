
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HospitalManagementSystem.Forms.Departments;

namespace HospitalManagementSystem.Forms.Doctors
{
    public class AddDoctorForm : Form
    {
        private TextBox nameTextBox = null!;
        private TextBox phoneTextBox = null!;
        private TextBox emailTextBox = null!;
        private TextBox qualificationTextBox = null!;

        private ComboBox genderComboBox = null!;
        private ComboBox specializationComboBox = null!;
        private ComboBox departmentComboBox = null!;
        private ComboBox statusComboBox = null!;

        private DateTimePicker joiningDatePicker = null!;

        private Button saveButton = null!;
        private Button clearButton = null!;
        private Button cancelButton = null!;

        private Label titleLabel = null!;
        private Label doctorIdLabel = null!;

        public AddDoctorForm()
        {
            InitializeComponent();
            LoadDepartments();
            UpdateDoctorId();
        }

        private void InitializeComponent()
        {
            Text = "Register New Doctor";
            Size = new Size(750, 700);
            MinimumSize = new Size(650, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.White
            };

            titleLabel = new Label
            {
                Text = "Register New Doctor",
                Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68),
                AutoSize = true,
                Location = new Point(25, 20)
            };

            doctorIdLabel = new Label
            {
                Text = "Doctor ID: Generating...",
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
                Size = new Size(680, 455),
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

            genderComboBox.DropDownStyle =
                ComboBoxStyle.DropDownList;

            specializationComboBox.DropDownStyle =
                ComboBoxStyle.DropDownList;

            departmentComboBox.DropDownStyle =
                ComboBoxStyle.DropDownList;

            statusComboBox.DropDownStyle =
                ComboBoxStyle.DropDownList;

            joiningDatePicker = new DateTimePicker
            {
                Location = new Point(495, 200),
                Size = new Size(160, 30),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today,
                Value = DateTime.Today
            };

            AddLabel(formPanel, "Joining Date:", 355, 205);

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
                Text = "All fields are required. Please verify the information before saving.",
                AutoSize = true,
                ForeColor = Color.Gray,
                Location = new Point(35, 390)
            };

            formPanel.Controls.Add(noteLabel);

            saveButton = CreateButton(
                "Save Doctor",
                Color.FromArgb(30, 135, 105));

            saveButton.Location = new Point(285, 595);
            saveButton.Click += SaveButton_Click;

            clearButton = CreateButton(
                "Clear",
                Color.FromArgb(85, 105, 125));

            clearButton.Location = new Point(430, 595);
            clearButton.Click += ClearButton_Click;

            cancelButton = CreateButton(
                "Cancel",
                Color.FromArgb(180, 65, 65));

            cancelButton.Location = new Point(555, 595);
            cancelButton.Click += (sender, e) => Close();

            Controls.Add(header);
            Controls.Add(formPanel);
            Controls.Add(saveButton);
            Controls.Add(clearButton);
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
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 80)
            });
        }

        private Button CreateButton(string text, Color color)
        {
            return new Button
            {
                Text = text,
                Size = new Size(120, 40),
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

            if (departmentComboBox.Items.Count > 0)
            {
                departmentComboBox.SelectedIndex = 0;
            }
        }

        private void UpdateDoctorId()
        {
            doctorIdLabel.Text =
                $"Doctor ID: {DoctorForm.GenerateDoctorId()}";
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                ShowValidation("Please enter the doctor's full name.");
                nameTextBox.Focus();
                return false;
            }

            if (genderComboBox.SelectedIndex < 0)
            {
                ShowValidation("Please select the doctor's gender.");
                genderComboBox.Focus();
                return false;
            }

            if (specializationComboBox.SelectedIndex < 0)
            {
                ShowValidation("Please select a specialization.");
                specializationComboBox.Focus();
                return false;
            }

            if (departmentComboBox.SelectedIndex < 0)
            {
                ShowValidation(
                    "Please create and select a department before registering a doctor.");

                departmentComboBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(phoneTextBox.Text))
            {
                ShowValidation("Please enter a phone number.");
                phoneTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(qualificationTextBox.Text))
            {
                ShowValidation("Please enter the doctor's qualification.");
                qualificationTextBox.Focus();
                return false;
            }

            string email = emailTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowValidation("Please enter a valid email address.");
                emailTextBox.Focus();
                return false;
            }

            if (joiningDatePicker.Value.Date > DateTime.Today)
            {
                ShowValidation("Joining date cannot be in the future.");
                joiningDatePicker.Focus();
                return false;
            }

            return true;
        }

        private void ShowValidation(string message)
        {
            MessageBox.Show(
                message,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void SaveButton_Click(
            object? sender,
            EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            string email = emailTextBox.Text.Trim();

            bool duplicateEmail = DoctorForm.Doctors.Any(
                doctor => doctor.Email.Equals(
                    email,
                    StringComparison.OrdinalIgnoreCase));

            if (duplicateEmail)
            {
                ShowValidation(
                    "A doctor with this email already exists.");

                emailTextBox.Focus();
                return;
            }

            DoctorForm.DoctorRecord doctor =
                new DoctorForm.DoctorRecord
                {
                    DoctorId = DoctorForm.GenerateDoctorId(),
                    FullName = nameTextBox.Text.Trim(),
                    Gender = genderComboBox.Text,
                    Specialization = specializationComboBox.Text,
                    Department = departmentComboBox.Text,
                    Phone = phoneTextBox.Text.Trim(),
                    Email = email,
                    Qualification = qualificationTextBox.Text.Trim(),
                    Status = statusComboBox.Text,
                    JoiningDate = joiningDatePicker.Value.Date
                };

            DoctorForm.Doctors.Add(doctor);

            MessageBox.Show(
                $"Doctor registered successfully.\nDoctor ID: {doctor.DoctorId}",
                "Registration Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ClearButton_Click(
            object? sender,
            EventArgs e)
        {
            nameTextBox.Clear();
            phoneTextBox.Clear();
            emailTextBox.Clear();
            qualificationTextBox.Clear();

            genderComboBox.SelectedIndex = -1;
            specializationComboBox.SelectedIndex = -1;

            if (departmentComboBox.Items.Count > 0)
            {
                departmentComboBox.SelectedIndex = 0;
            }
            else
            {
                departmentComboBox.SelectedIndex = -1;
            }

            statusComboBox.SelectedIndex = 0;
            joiningDatePicker.Value = DateTime.Today;

            nameTextBox.Focus();
            UpdateDoctorId();
        }
    }
}
