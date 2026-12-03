
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HospitalManagementSystem.Forms.Patients;
using HospitalManagementSystem.Forms.Departments;

namespace HospitalManagementSystem.Forms.Admissions
{
    public class AddAdmissionForm : Form
    {
        private ComboBox patientCombo = new ComboBox();
        private ComboBox departmentCombo = new ComboBox();
        private TextBox bedNumberText = new TextBox();
        private TextBox reasonText = new TextBox();
        private DateTimePicker admissionDatePicker = new DateTimePicker();
        private ComboBox statusCombo = new ComboBox();

        public AddAdmissionForm()
        {
            InitializeInterface();
            LoadPatients();
            LoadDepartments();
        }

        private void InitializeInterface()
        {
            Text = "Register Patient Admission";
            Size = new Size(650, 700);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label heading = new Label
            {
                Text = "Register New Admission",
                Location = new Point(30, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 80)
            };

            Controls.Add(heading);

            AddLabel("Select Patient", 35, 85);
            patientCombo = AddComboBox(35, 115, 550);

            AddLabel("Select Department", 35, 165);
            departmentCombo = AddComboBox(35, 195, 550);

            AddLabel("Bed Number / Room Number", 35, 245);
            bedNumberText = new TextBox
            {
                Location = new Point(35, 275),
                Size = new Size(550, 35),
                PlaceholderText = "Example: B-101 or Room 12"
            };
            Controls.Add(bedNumberText);

            AddLabel("Admission Date", 35, 325);
            admissionDatePicker = new DateTimePicker
            {
                Location = new Point(35, 355),
                Size = new Size(550, 35),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today,
                Value = DateTime.Today
            };
            Controls.Add(admissionDatePicker);

            AddLabel("Admission Reason", 35, 405);
            reasonText = new TextBox
            {
                Location = new Point(35, 435),
                Size = new Size(550, 65),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            Controls.Add(reasonText);

            AddLabel("Admission Status", 35, 510);
            statusCombo = AddComboBox(35, 540, 300);
            statusCombo.Items.AddRange(
                new object[] { "Admitted", "Pending" });
            statusCombo.SelectedIndex = 0;

            Button saveButton = CreateButton(
                "Save Admission", 35, 600,
                Color.FromArgb(30, 120, 190));

            Button cancelButton = CreateButton(
                "Cancel", 350, 600,
                Color.FromArgb(180, 70, 70));

            saveButton.Click += (sender, e) => SaveAdmission();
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
                Size = new Size(235, 42),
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

        private void LoadDepartments()
        {
            departmentCombo.Items.Clear();

            foreach (DepartmentForm.DepartmentRecord department
                     in DepartmentForm.Departments)
            {
                departmentCombo.Items.Add(
                    department.DepartmentId + " - " + department.Name);
            }

            if (departmentCombo.Items.Count > 0)
                departmentCombo.SelectedIndex = 0;
        }

        private void SaveAdmission()
        {
            if (PatientForm.Patients.Count == 0)
            {
                MessageBox.Show(
                    "Register a patient before creating an admission.",
                    "Patient Required", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (DepartmentForm.Departments.Count == 0)
            {
                MessageBox.Show(
                    "Register a department before creating an admission.",
                    "Department Required", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (patientCombo.SelectedIndex < 0 ||
                departmentCombo.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a patient and department.");
                return;
            }

            if (string.IsNullOrWhiteSpace(bedNumberText.Text))
            {
                MessageBox.Show("Please enter a bed or room number.");
                bedNumberText.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(reasonText.Text))
            {
                MessageBox.Show("Please enter the admission reason.");
                reasonText.Focus();
                return;
            }

            PatientForm.PatientRecord patient =
                PatientForm.Patients[patientCombo.SelectedIndex];

            DepartmentForm.DepartmentRecord department =
                DepartmentForm.Departments[departmentCombo.SelectedIndex];

            string bedNumber = bedNumberText.Text.Trim();

            bool bedOccupied = AdmissionForm.Admissions.Any(a =>
                a.BedNumber.Equals(bedNumber,
                    StringComparison.OrdinalIgnoreCase) &&
                a.Department == department.Name &&
                a.Status == "Admitted");

            if (bedOccupied)
            {
                MessageBox.Show(
                    "This bed is already assigned to an admitted patient.",
                    "Bed Unavailable", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            bool alreadyAdmitted = AdmissionForm.Admissions.Any(a =>
                a.PatientName == patient.FullName &&
                a.Status == "Admitted");

            if (alreadyAdmitted && statusCombo.Text == "Admitted")
            {
                MessageBox.Show(
                    "This patient already has an active admission.",
                    "Existing Admission", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            AdmissionForm.AdmissionRecord admission =
                new AdmissionForm.AdmissionRecord
                {
                    AdmissionId = AdmissionForm.GenerateAdmissionId(),
                    PatientName = patient.FullName,
                    Department = department.Name,
                    BedNumber = bedNumber,
                    AdmissionDate = admissionDatePicker.Value.Date,
                    Reason = reasonText.Text.Trim(),
                    Status = statusCombo.Text,
                    CreatedDate = DateTime.Now
                };

            AdmissionForm.Admissions.Add(admission);

            MessageBox.Show(
                "Patient admission registered successfully.\nAdmission ID: " +
                admission.AdmissionId,
                "Success", MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
