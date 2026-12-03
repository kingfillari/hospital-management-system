
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Patients;

public class PatientListForm : PatientForm
{
    private DataGridView patientsGrid = null!;
    private TextBox searchTextBox = null!;
    private BindingSource patientBindingSource = new();

    public PatientListForm() : base("Patient Records")
    {
        Size = new Size(1150, 700);
        InitializeComponent();
        RefreshPatientList();
    }

    private void InitializeComponent()
    {
        var titleLabel = new Label
        {
            Text = "Patient Records",
            Location = new Point(25, 20),
            AutoSize = true,
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 55, 90)
        };

        var descriptionLabel = new Label
        {
            Text = "Search, view, update and manage registered patients.",
            Location = new Point(28, 65),
            AutoSize = true,
            ForeColor = Color.Gray
        };

        searchTextBox = new TextBox
        {
            Location = new Point(28, 115),
            Size = new Size(350, 35),
            Font = new Font("Segoe UI", 10),
            PlaceholderText = "Search by name, ID or phone...",
            BorderStyle = BorderStyle.FixedSingle
        };

        searchTextBox.TextChanged += (_, _) => RefreshPatientList();

        var searchLabel = new Label
        {
            Text = "Search Patients",
            Location = new Point(28, 90),
            AutoSize = true,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        patientsGrid = new DataGridView
        {
            Location = new Point(28, 175),
            Size = new Size(1060, 370),
            Anchor = AnchorStyles.Top |
                     AnchorStyles.Bottom |
                     AnchorStyles.Left |
                     AnchorStyles.Right,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false
        };

        patientsGrid.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(25, 55, 90);

        patientsGrid.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.White;

        patientsGrid.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 9, FontStyle.Bold);

        patientsGrid.DefaultCellStyle.Font =
            new Font("Segoe UI", 9);

        patientsGrid.RowTemplate.Height = 35;

        patientsGrid.DataSource = patientBindingSource;

        AddColumn("PatientId", "Patient ID");
        AddColumn("FullName", "Full Name");
        AddColumn("Gender", "Gender");
        AddColumn("Phone", "Phone");
        AddColumn("Email", "Email");
        AddColumn("BloodGroup", "Blood Group");
        AddColumn("Address", "Address");

        var editButton = CreateButton(
            "EDIT SELECTED",
            565,
            Color.FromArgb(30, 110, 190));

        var deleteButton = CreateButton(
            "DELETE SELECTED",
            565,
            Color.FromArgb(190, 55, 65));

        var refreshButton = CreateButton(
            "REFRESH",
            565,
            Color.FromArgb(30, 130, 95));

        var closeButton = CreateButton(
            "CLOSE",
            565,
            Color.FromArgb(95, 105, 125));

        editButton.Location = new Point(28, 565);
        deleteButton.Location = new Point(210, 565);
        refreshButton.Location = new Point(405, 565);
        closeButton.Location = new Point(580, 565);

        editButton.Click += EditSelectedPatient;
        deleteButton.Click += DeleteSelectedPatient;
        refreshButton.Click += (_, _) => RefreshPatientList();
        closeButton.Click += (_, _) => Close();

        Controls.AddRange(new Control[]
        {
            titleLabel,
            descriptionLabel,
            searchLabel,
            searchTextBox,
            patientsGrid,
            editButton,
            deleteButton,
            refreshButton,
            closeButton
        });
    }

    private void AddColumn(string propertyName, string header)
    {
        patientsGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = header,
            Name = propertyName
        });
    }

    private Button CreateButton(
        string text,
        int top,
        Color background)
    {
        return new Button
        {
            Text = text,
            Location = new Point(28, top),
            Size = new Size(155, 40),
            BackColor = background,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
    }

    private void RefreshPatientList()
    {
        string search = searchTextBox?.Text.Trim() ?? "";

        var filteredPatients = PatientForm.Patients
            .Where(patient =>
                patient.FullName.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase) ||
                patient.PatientId.ToString().Contains(search) ||
                patient.Phone.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();

        patientBindingSource.DataSource = new BindingList<PatientRecord>(
            filteredPatients);

        patientsGrid.Refresh();
    }

    private PatientRecord? GetSelectedPatient()
    {
        if (patientsGrid.CurrentRow?.DataBoundItem
            is PatientRecord patient)
        {
            return PatientForm.Patients.FirstOrDefault(
                p => p.PatientId == patient.PatientId);
        }

        return null;
    }

    private void EditSelectedPatient(object? sender, EventArgs e)
    {
        var patient = GetSelectedPatient();

        if (patient == null)
        {
            MessageBox.Show(
                "Please select a patient to edit.",
                "No Patient Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        using var editForm = new EditPatientForm(patient);

        if (editForm.ShowDialog(this) == DialogResult.OK)
        {
            RefreshPatientList();
        }
    }

    private void DeleteSelectedPatient(object? sender, EventArgs e)
    {
        var patient = GetSelectedPatient();

        if (patient == null)
        {
            MessageBox.Show(
                "Please select a patient to delete.",
                "No Patient Selected",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return;
        }

        var result = MessageBox.Show(
            $"Are you sure you want to delete {patient.FullName}?",
            "Confirm Patient Deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result != DialogResult.Yes)
        {
            return;
        }

        PatientForm.Patients.Remove(patient);

        RefreshPatientList();

        MessageBox.Show(
            "Patient record deleted successfully.",
            "Deletion Successful",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }
}
