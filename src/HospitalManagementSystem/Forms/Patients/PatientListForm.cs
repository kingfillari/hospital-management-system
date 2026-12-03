
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Patients
{
    public class PatientListForm : Form
    {
        // Controls are initialized inside InitializeComponent().
        // null! tells the compiler that initialization happens
        // before these controls are accessed.
        private Label titleLabel = null!;
        private Label subtitleLabel = null!;
        private Label totalPatientsLabel = null!;
        private Label searchLabel = null!;

        private TextBox searchTextBox = null!;

        private Button searchButton = null!;
        private Button refreshButton = null!;
        private Button editButton = null!;
        private Button deleteButton = null!;
        private Button closeButton = null!;

        private DataGridView patientsGridView = null!;

        private Panel headerPanel = null!;
        private Panel searchPanel = null!;
        private Panel footerPanel = null!;

        private readonly BindingSource patientBindingSource;

        public PatientListForm()
        {
            patientBindingSource = new BindingSource();

            InitializeComponent();
            LoadPatients();
        }

        private void InitializeComponent()
        {
            Text = "Patient Records";
            Size = new Size(1150, 700);
            MinimumSize = new Size(900, 550);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            // Header panel
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 105,
                BackColor = Color.White,
                Padding = new Padding(25, 15, 25, 10)
            };

            titleLabel = new Label
            {
                Text = "Patient Records",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68),
                AutoSize = true,
                Location = new Point(25, 15)
            };

            subtitleLabel = new Label
            {
                Text = "View, search, update and manage registered patients.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(28, 58)
            };

            totalPatientsLabel = new Label
            {
                Text = "Total Patients: 0",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 110, 170),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(900, 35)
            };

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subtitleLabel);
            headerPanel.Controls.Add(totalPatientsLabel);

            // Search panel
            searchPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(25, 15, 25, 10)
            };

            searchLabel = new Label
            {
                Text = "Search patients",
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Location = new Point(25, 8)
            };

            searchTextBox = new TextBox
            {
                Location = new Point(25, 35),
                Size = new Size(380, 32),
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "Enter patient ID, name or phone..."
            };

            searchTextBox.TextChanged += SearchTextBox_TextChanged;

            searchButton = CreateButton(
                "Search",
                Color.FromArgb(38, 112, 180)
            );

            searchButton.Location = new Point(420, 33);
            searchButton.Click += SearchButton_Click;

            refreshButton = CreateButton(
                "Refresh",
                Color.FromArgb(80, 100, 120)
            );

            refreshButton.Location = new Point(535, 33);
            refreshButton.Click += RefreshButton_Click;

            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(searchTextBox);
            searchPanel.Controls.Add(searchButton);
            searchPanel.Controls.Add(refreshButton);

            // Patient data grid
            patientsGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9.5F),
                GridColor = Color.FromArgb(230, 235, 240)
            };

            patientsGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 55, 80);

            patientsGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            patientsGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9.5F, FontStyle.Bold);

            patientsGridView.ColumnHeadersHeight = 45;
            patientsGridView.RowTemplate.Height = 38;

            patientsGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 248);

            patientsGridView.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 45, 60);

            patientsGridView.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 249, 252);

            ConfigureGridColumns();

            patientsGridView.CellDoubleClick +=
                PatientsGridView_CellDoubleClick;

            // Footer panel
            footerPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                BackColor = Color.White,
                Padding = new Padding(25, 15, 25, 15)
            };

            editButton = CreateButton(
                "Edit Patient",
                Color.FromArgb(30, 135, 105)
            );

            editButton.Size = new Size(145, 40);
            editButton.Location = new Point(25, 18);
            editButton.Click += EditButton_Click;

            deleteButton = CreateButton(
                "Delete Patient",
                Color.FromArgb(190, 65, 65)
            );

            deleteButton.Size = new Size(145, 40);
            deleteButton.Location = new Point(185, 18);
            deleteButton.Click += DeleteButton_Click;

            closeButton = CreateButton(
                "Close",
                Color.FromArgb(90, 100, 115)
            );

            closeButton.Size = new Size(110, 40);
            closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeButton.Location = new Point(980, 18);
            closeButton.Click += (sender, e) => Close();

            footerPanel.Controls.Add(editButton);
            footerPanel.Controls.Add(deleteButton);
            footerPanel.Controls.Add(closeButton);

            // Add controls in docking order
            Controls.Add(patientsGridView);
            Controls.Add(footerPanel);
            Controls.Add(searchPanel);
            Controls.Add(headerPanel);

            Resize += PatientListForm_Resize;
        }

        private void ConfigureGridColumns()
        {
            AddColumn("PatientId", "Patient ID", 90);
            AddColumn("FullName", "Full Name", 180);
            AddColumn("Gender", "Gender", 80);
            AddColumn("DateOfBirth", "Date of Birth", 110);
            AddColumn("Phone", "Phone Number", 120);
            AddColumn("Email", "Email Address", 180);
            AddColumn("BloodGroup", "Blood Group", 90);
            AddColumn("RegistrationDate", "Registration Date", 130);
        }

        private void AddColumn(
            string propertyName,
            string headerText,
            float fillWeight)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn
                {
                    DataPropertyName = propertyName,
                    HeaderText = headerText,
                    Name = propertyName,
                    FillWeight = fillWeight,
                    SortMode = DataGridViewColumnSortMode.Automatic
                };

            if (propertyName == "DateOfBirth" ||
                propertyName == "RegistrationDate")
            {
                column.DefaultCellStyle.Format = "dd MMM yyyy";
            }

            patientsGridView.Columns.Add(column);
        }

        private Button CreateButton(string text, Color background)
        {
            return new Button
            {
                Text = text,
                Size = new Size(100, 36),
                BackColor = background,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void LoadPatients()
        {
            patientBindingSource.DataSource = PatientForm.Patients;
            patientsGridView.DataSource = patientBindingSource;

            UpdatePatientCount();
        }

        private void UpdatePatientCount()
        {
            int total = PatientForm.Patients.Count;
            totalPatientsLabel.Text = $"Total Patients: {total}";
        }

        private void SearchTextBox_TextChanged(
            object? sender,
            EventArgs e)
        {
            ApplySearchFilter();
        }

        private void SearchButton_Click(
            object? sender,
            EventArgs e)
        {
            ApplySearchFilter();
        }

        private void ApplySearchFilter()
        {
            string searchValue = searchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchValue))
            {
                patientBindingSource.DataSource = PatientForm.Patients;
                patientBindingSource.ResetBindings(false);
                return;
            }

            var filteredPatients = PatientForm.Patients
                .Where(patient =>
                    patient.PatientId.ToString().Contains(
                        searchValue,
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    patient.FullName.Contains(
                        searchValue,
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    patient.Phone.Contains(
                        searchValue,
                        StringComparison.OrdinalIgnoreCase
                    ))
                .ToList();

            patientBindingSource.DataSource =
                new BindingList<PatientForm.PatientRecord>(
                    filteredPatients
                );

            patientBindingSource.ResetBindings(false);
        }

        private void RefreshButton_Click(
            object? sender,
            EventArgs e)
        {
            searchTextBox.Clear();

            LoadPatients();

            MessageBox.Show(
                "Patient records have been refreshed.",
                "Refresh Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private PatientForm.PatientRecord? GetSelectedPatient()
        {
            if (patientsGridView.CurrentRow?.DataBoundItem
                is PatientForm.PatientRecord patient)
            {
                return patient;
            }

            return null;
        }

        private void EditButton_Click(
            object? sender,
            EventArgs e)
        {
            PatientForm.PatientRecord? patient =
                GetSelectedPatient();

            if (patient == null)
            {
                MessageBox.Show(
                    "Please select a patient to edit.",
                    "No Patient Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using EditPatientForm editForm =
                new EditPatientForm(patient);

            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                ApplySearchFilter();
                UpdatePatientCount();
            }
        }

        private void DeleteButton_Click(
            object? sender,
            EventArgs e)
        {
            PatientForm.PatientRecord? patient =
                GetSelectedPatient();

            if (patient == null)
            {
                MessageBox.Show(
                    "Please select a patient to delete.",
                    "No Patient Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete patient " +
                $"{patient.FullName} (ID: {patient.PatientId})?",
                "Confirm Patient Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            PatientForm.Patients.Remove(patient);

            ApplySearchFilter();
            UpdatePatientCount();

            MessageBox.Show(
                "The patient record has been deleted successfully.",
                "Patient Deleted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void PatientsGridView_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditButton_Click(sender, EventArgs.Empty);
            }
        }

        private void PatientListForm_Resize(
            object? sender,
            EventArgs e)
        {
            if (totalPatientsLabel != null)
            {
                totalPatientsLabel.Location = new Point(
                    Math.Max(600, ClientSize.Width - 250),
                    35
                );
            }

            if (closeButton != null && footerPanel != null)
            {
                closeButton.Location = new Point(
                    Math.Max(700, footerPanel.ClientSize.Width - 135),
                    18
                );
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                patientBindingSource.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
