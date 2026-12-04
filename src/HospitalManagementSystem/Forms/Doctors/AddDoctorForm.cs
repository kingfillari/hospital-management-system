
using System;
using System.Drawing;
using System.Linq;
using System.Text.RegularExpressions;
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

        private Label doctorIdLabel = null!;

        private Panel contentPanel = null!;
        private Panel formPanel = null!;

        public AddDoctorForm()
        {
            InitializeComponent();
            LoadDepartments();
            UpdateDoctorId();
        }

        private void InitializeComponent()
        {
            Text = "Register New Doctor";
            Size = new Size(850, 760);
            MinimumSize = new Size(820, 700);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = false;

            AcceptButton = null;
            CancelButton = null;

            // Header
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 105,
                BackColor = Color.White,
                Padding = new Padding(25, 15, 25, 10)
            };

            Label titleLabel = new Label
            {
                Text = "Register New Doctor",
                Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68),
                AutoSize = true,
                Location = new Point(25, 15)
            };

            doctorIdLabel = new Label
            {
                Text = "Doctor ID: Generating...",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 115, 175),
                AutoSize = true,
                Location = new Point(29, 62)
            };

            header.Controls.Add(titleLabel);
            header.Controls.Add(doctorIdLabel);

            // Scrollable content area
            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(20)
            };

            formPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(750, 455),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            contentPanel.Controls.Add(formPanel);

            contentPanel.Resize += (sender, e) =>
            {
                formPanel.Width = Math.Max(
                    750,
                    contentPanel.ClientSize.Width - 45);
            };

            // Left column
            nameTextBox = CreateTextBox(175, 35);
            genderComboBox = CreateComboBox(175, 90);
            specializationComboBox = CreateComboBox(175, 145);
            departmentComboBox = CreateComboBox(175, 200);
            phoneTextBox = CreateTextBox(175, 255);
            emailTextBox = CreateTextBox(175, 310);

            // Right column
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
            AddLabel(formPanel, "Joining Date:", 355, 205);

            genderComboBox.Items.AddRange(new object[]
            {
                "Male",
                "Female",
                "Other"
            });

            specializationComboBox.Items.AddRange(new object[]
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
                "Emergency Medicine",
                "Dentistry",
                "Ophthalmology",
                "Other"
            });

            statusComboBox.Items.AddRange(new object[]
            {
                "Available",
                "Unavailable"
            });

            genderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            specializationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            departmentComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

            joiningDatePicker = new DateTimePicker
            {
                Location = new Point(495, 200),
                Size = new Size(160, 30),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today,
                Value = DateTime.Today,
                Font = new Font("Segoe UI", 9.5F)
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
                Text = "All fields are required. Please verify the information before saving.",
                AutoSize = true,
                ForeColor = Color.Gray,
                Location = new Point(35, 390),
                Font = new Font("Segoe UI", 9F)
            };

            formPanel.Controls.Add(noteLabel);

            // Bottom action bar
            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 75,
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            FlowLayoutPanel buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(0, 2, 0, 0)
            };

            saveButton = CreateButton(
                "Save Doctor",
                Color.FromArgb(30, 135, 105));

            clearButton = CreateButton(
                "Clear",
                Color.FromArgb(85, 105, 125));

            cancelButton = CreateButton(
                "Cancel",
                Color.FromArgb(180, 65, 65));

            saveButton.Click += SaveButton_Click;
            clearButton.Click += ClearButton_Click;
            cancelButton.Click += (sender, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            buttonPanel.Controls.Add(saveButton);
            buttonPanel.Controls.Add(clearButton);
            buttonPanel.Controls.Add(cancelButton);

            footer.Controls.Add(buttonPanel);

            Controls.Add(contentPanel);
            Controls.Add(footer);
            Controls.Add(header);

            AcceptButton = saveButton;
            CancelButton = cancelButton;

            statusComboBox.SelectedIndex = 0;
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
                Cursor = Cursors.Hand,
                Margin = new Padding(6, 3, 6, 3),
                UseVisualStyleBackColor = false
            };
        }

        private void LoadDepartments()
        {
            departmentComboBox.Items.Clear();

            // Prefer departments registered in DepartmentForm.
            foreach (DepartmentForm.DepartmentRecord department
                in DepartmentForm.Departments)
            {
                if (!string.IsNullOrWhiteSpace(department.Name) &&
                    !departmentComboBox.Items.Contains(department.Name))
                {
                    departmentComboBox.Items.Add(department.Name);
                }
            }

            // Provide standard choices if no departments have been registered.
            if (departmentComboBox.Items.Count == 0)
            {
                departmentComboBox.Items.AddRange(new object[]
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
                    "Emergency",
                    "Dentistry",
                    "Ophthalmology"
                });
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
                ShowValidation("Please select a department.");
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

            // Correct: a literal dot is represented by \. in this verbatim string.
            if (string.IsNullOrWhiteSpace(email) ||
                !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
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
                this,
                message,
                "Validation Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void SaveButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateForm())
            {
                return;
            }

            string email = emailTextBox.Text.Trim();

            bool duplicateEmail = DoctorForm.Doctors.Any(
                doctor => string.Equals(
                    doctor.Email,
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
                this,
                $"Doctor registered successfully.\nDoctor ID: {doctor.DoctorId}",
                "Registration Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ClearButton_Click(object? sender, EventArgs e)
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

            statusComboBox.SelectedIndex = 0;
            joiningDatePicker.Value = DateTime.Today;

            nameTextBox.Focus();
            UpdateDoctorId();
        }
    }
}
