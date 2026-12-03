
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Admissions
{
    public class AdmissionListForm : Form
    {
        private DataGridView admissionGrid = new DataGridView();
        private TextBox searchText = new TextBox();
        private ComboBox statusCombo = new ComboBox();

        public AdmissionListForm()
        {
            InitializeInterface();
            LoadAdmissions();
        }

        private void InitializeInterface()
        {
            Text = "Patient Admission Records";
            Size = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9);

            Label heading = new Label
            {
                Text = "Patient Admission Records",
                Location = new Point(25, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };

            Controls.Add(heading);

            searchText = new TextBox
            {
                Location = new Point(25, 80),
                Size = new Size(350, 35),
                PlaceholderText = "Search admission ID, patient or department..."
            };

            searchText.TextChanged += (sender, e) => LoadAdmissions();
            Controls.Add(searchText);

            statusCombo = new ComboBox
            {
                Location = new Point(390, 80),
                Size = new Size(180, 35),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            statusCombo.Items.AddRange(new object[]
            {
                "All", "Admitted", "Pending", "Discharged"
            });

            statusCombo.SelectedIndex = 0;
            statusCombo.SelectedIndexChanged +=
                (sender, e) => LoadAdmissions();

            Controls.Add(statusCombo);

            admissionGrid = new DataGridView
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

            Controls.Add(admissionGrid);

            Button refreshButton = CreateButton("Refresh", 25, 545);
            Button dischargeButton = CreateButton("Discharge Patient", 190, 545);
            Button pendingButton = CreateButton("Mark Pending", 355, 545);
            Button deleteButton = CreateButton("Delete", 520, 545);
            Button closeButton = CreateButton("Close", 685, 545);

            refreshButton.Click += (sender, e) => LoadAdmissions();
            dischargeButton.Click += (sender, e) => DischargeSelectedPatient();
            pendingButton.Click += (sender, e) => MarkSelectedPending();
            deleteButton.Click += (sender, e) => DeleteSelectedAdmission();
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

        private void LoadAdmissions()
        {
            string search = searchText.Text.Trim().ToLower();
            string selectedStatus = statusCombo.Text;

            var records = AdmissionForm.Admissions
                .Where(a =>
                    (selectedStatus == "All" ||
                     a.Status == selectedStatus) &&
                    (a.AdmissionId.ToLower().Contains(search) ||
                     a.PatientName.ToLower().Contains(search) ||
                     a.Department.ToLower().Contains(search) ||
                     a.BedNumber.ToLower().Contains(search)))
                .Select(a => new
                {
                    a.AdmissionId,
                    a.PatientName,
                    a.Department,
                    a.BedNumber,
                    AdmissionDate = a.AdmissionDate.ToShortDateString(),
                    DischargeDate = a.DischargeDate.HasValue
                        ? a.DischargeDate.Value.ToShortDateString()
                        : "Not discharged",
                    a.Reason,
                    a.Status
                })
                .ToList();

            admissionGrid.DataSource = null;
            admissionGrid.DataSource = records;
        }

        private string? GetSelectedAdmissionId()
        {
            if (admissionGrid.SelectedRows.Count == 0)
                return null;

            object? value = admissionGrid.SelectedRows[0]
                .Cells["AdmissionId"].Value;

            return value?.ToString();
        }

        private AdmissionForm.AdmissionRecord? GetSelectedAdmission()
        {
            string? id = GetSelectedAdmissionId();

            if (id == null)
                return null;

            return AdmissionForm.Admissions.FirstOrDefault(
                a => a.AdmissionId == id);
        }

        private void DischargeSelectedPatient()
        {
            AdmissionForm.AdmissionRecord? admission =
                GetSelectedAdmission();

            if (admission == null)
            {
                MessageBox.Show("Please select an admission record first.");
                return;
            }

            if (admission.Status == "Discharged")
            {
                MessageBox.Show("This patient has already been discharged.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Confirm discharge for " + admission.PatientName + "?",
                "Confirm Patient Discharge",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                admission.Status = "Discharged";
                admission.DischargeDate = DateTime.Today;

                LoadAdmissions();

                MessageBox.Show(
                    "Patient discharged successfully.",
                    "Discharge Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void MarkSelectedPending()
        {
            AdmissionForm.AdmissionRecord? admission =
                GetSelectedAdmission();

            if (admission == null)
            {
                MessageBox.Show("Please select an admission record first.");
                return;
            }

            if (admission.Status == "Discharged")
            {
                MessageBox.Show(
                    "A discharged admission cannot be marked as pending.");
                return;
            }

            admission.Status = "Pending";
            admission.DischargeDate = null;

            LoadAdmissions();
            MessageBox.Show("Admission status changed to Pending.");
        }

        private void DeleteSelectedAdmission()
        {
            AdmissionForm.AdmissionRecord? admission =
                GetSelectedAdmission();

            if (admission == null)
            {
                MessageBox.Show("Please select an admission record to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete admission " +
                admission.AdmissionId + "?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                AdmissionForm.Admissions.Remove(admission);
                LoadAdmissions();

                MessageBox.Show("Admission record deleted successfully.");
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadAdmissions();
        }
    }
}
