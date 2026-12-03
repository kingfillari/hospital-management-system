
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Patients;

public class PatientForm : Form
{
    public static BindingList<PatientRecord> Patients { get; } = new();

    private static int _nextPatientId = 1001;

    private Label totalPatientsLabel = null!;

    public class PatientRecord
    {
        public int PatientId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string BloodGroup { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
    }

    public static int GeneratePatientId()
    {
        return _nextPatientId++;
    }

    public PatientForm() : this("Patient Management")
    {
        InitializeComponent();
    }

    protected PatientForm(string title)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(1000, 650);
        MinimumSize = new Size(800, 550);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10);
    }

    private void InitializeComponent()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 115,
            BackColor = Color.White
        };

        var titleLabel = new Label
        {
            Text = "Patient Management",
            Font = new Font("Segoe UI", 23, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 55, 90),
            Location = new Point(25, 18),
            AutoSize = true
        };

        var subtitleLabel = new Label
        {
            Text = "Register, search, view and manage patient information.",
            ForeColor = Color.Gray,
            Location = new Point(28, 65),
            AutoSize = true
        };

        header.Controls.Add(titleLabel);
        header.Controls.Add(subtitleLabel);

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(25)
        };

        var summaryCard = new Panel
        {
            Location = new Point(25, 25),
            Size = new Size(280, 110),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var summaryTitle = new Label
        {
            Text = "REGISTERED PATIENTS",
            Location = new Point(15, 18),
            AutoSize = true,
            ForeColor = Color.Gray,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };

        totalPatientsLabel = new Label
        {
            Text = "0",
            Location = new Point(15, 45),
            AutoSize = true,
            ForeColor = Color.FromArgb(30, 110, 190),
            Font = new Font("Segoe UI", 26, FontStyle.Bold)
        };

        summaryCard.Controls.Add(summaryTitle);
        summaryCard.Controls.Add(totalPatientsLabel);

        var addButton = CreateActionButton(
            "Register New Patient",
            25,
            Color.FromArgb(30, 130, 95));

        var listButton = CreateActionButton(
            "View All Patients",
            85,
            Color.FromArgb(30, 95, 155));

        var refreshButton = CreateActionButton(
            "Refresh Records",
            145,
            Color.FromArgb(95, 105, 125));

        addButton.Click += (_, _) => OpenAddPatient();
        listButton.Click += (_, _) => OpenPatientList();
        refreshButton.Click += (_, _) => RefreshPatientCount();

        content.Controls.Add(summaryCard);
        content.Controls.Add(addButton);
        content.Controls.Add(listButton);
        content.Controls.Add(refreshButton);

        Controls.Add(content);
        Controls.Add(header);

        RefreshPatientCount();
    }

    private Button CreateActionButton(
        string text,
        int top,
        Color background)
    {
        var button = new Button
        {
            Text = text,
            Location = new Point(350, 25 + top),
            Size = new Size(260, 45),
            BackColor = background,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        button.FlatAppearance.BorderSize = 0;

        return button;
    }

    private void OpenAddPatient()
    {
        using var form = new AddPatientForm();

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            RefreshPatientCount();
        }
    }

    private void OpenPatientList()
    {
        using var form = new PatientListForm();

        form.ShowDialog(this);

        RefreshPatientCount();
    }

    public void RefreshPatientCount()
    {
        totalPatientsLabel.Text = Patients.Count.ToString();
    }
}
