
using HospitalManagementSystem.Forms.Patients;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms;

public class DashboardForm : UserControl
{
    private Label patientCountLabel = null!;
    private Label doctorCountLabel = null!;
    private Label appointmentCountLabel = null!;
    private Label admissionCountLabel = null!;
    private DataGridView recentPatientsGrid = null!;

    public DashboardForm()
    {
        InitializeComponent();
        RefreshDashboard();
    }

    private void InitializeComponent()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(245, 247, 250);
        AutoScroll = true;
        AutoScaleMode = AutoScaleMode.Dpi;

        // Main dashboard heading
        var welcomeLabel = new Label
        {
            Text = "Welcome to Hospital Pro",
            Font = new Font("Segoe UI", 21, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 55, 90),
            Location = new Point(10, 12),
            Size = new Size(1000, 48),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Anchor = AnchorStyles.Top |
                     AnchorStyles.Left |
                     AnchorStyles.Right,
            UseCompatibleTextRendering = true
        };

        // Dashboard subtitle
        var descriptionLabel = new Label
        {
            Text = "Hospital overview and statistics",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.Gray,
            Location = new Point(12, 62),
            Size = new Size(1000, 30),
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Anchor = AnchorStyles.Top |
                     AnchorStyles.Left |
                     AnchorStyles.Right,
            UseCompatibleTextRendering = true
        };

        Controls.Add(welcomeLabel);
        Controls.Add(descriptionLabel);

        patientCountLabel = CreateStatisticCard(
            "Total Patients", "0",
            Color.FromArgb(30, 110, 190), 10);

        doctorCountLabel = CreateStatisticCard(
            "Total Doctors", "0",
            Color.FromArgb(30, 145, 110), 270);

        appointmentCountLabel = CreateStatisticCard(
            "Appointments", "0",
            Color.FromArgb(220, 145, 45), 530);

        admissionCountLabel = CreateStatisticCard(
            "Admissions", "0",
            Color.FromArgb(130, 90, 180), 790);

        var sectionLabel = new Label
        {
            Text = "Recent Patient Registrations",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 50, 70),
            Location = new Point(12, 185),
            AutoSize = true
        };

        recentPatientsGrid = new DataGridView
        {
            Location = new Point(12, 225),
            Size = new Size(1000, 270),
            Anchor = AnchorStyles.Top |
                     AnchorStyles.Left |
                     AnchorStyles.Right,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false,
            EnableHeadersVisualStyles = false
        };

        recentPatientsGrid.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(25, 55, 90);

        recentPatientsGrid.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.White;

        recentPatientsGrid.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 9, FontStyle.Bold);

        recentPatientsGrid.DefaultCellStyle.Font =
            new Font("Segoe UI", 9);

        recentPatientsGrid.RowTemplate.Height = 35;

        recentPatientsGrid.Columns.Add("Id", "Patient ID");
        recentPatientsGrid.Columns.Add("Name", "Full Name");
        recentPatientsGrid.Columns.Add("Gender", "Gender");
        recentPatientsGrid.Columns.Add("Phone", "Phone");
        recentPatientsGrid.Columns.Add("Date", "Registration Date");

        Controls.Add(sectionLabel);
        Controls.Add(recentPatientsGrid);

        var refreshButton = new Button
        {
            Text = "Refresh Dashboard",
            Location = new Point(12, 515),
            Size = new Size(170, 38),
            BackColor = Color.FromArgb(25, 75, 125),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };

        refreshButton.FlatAppearance.BorderSize = 0;
        refreshButton.Click += (_, _) => RefreshDashboard();

        Controls.Add(refreshButton);
    }

    private Label CreateStatisticCard(
        string title,
        string value,
        Color accent,
        int left)
    {
        var card = new Panel
        {
            Location = new Point(left, 100),
            Size = new Size(235, 65),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var titleLabel = new Label
        {
            Text = title,
            Location = new Point(12, 8),
            AutoSize = true,
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 9)
        };

        var valueLabel = new Label
        {
            Text = value,
            Location = new Point(12, 28),
            AutoSize = true,
            ForeColor = accent,
            Font = new Font("Segoe UI", 18, FontStyle.Bold)
        };

        card.Controls.Add(titleLabel);
        card.Controls.Add(valueLabel);
        Controls.Add(card);

        return valueLabel;
    }

    public void RefreshDashboard()
    {
        patientCountLabel.Text =
            PatientForm.Patients.Count.ToString();

        // These modules will be connected later.
        doctorCountLabel.Text = "0";
        appointmentCountLabel.Text = "0";
        admissionCountLabel.Text = "0";

        recentPatientsGrid.Rows.Clear();

        foreach (var patient in PatientForm.Patients
                     .OrderByDescending(p => p.PatientId)
                     .Take(10))
        {
            recentPatientsGrid.Rows.Add(
                patient.PatientId,
                patient.FullName,
                patient.Gender,
                patient.Phone,
                patient.RegistrationDate.ToShortDateString()
            );
        }
    }
}
