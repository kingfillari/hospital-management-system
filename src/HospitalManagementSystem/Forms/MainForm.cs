
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms;

public class MainForm : Form
{
    private readonly string _username;
    private Panel sidebar = null!;
    private Panel headerPanel = null!;
    private Panel contentPanel = null!;
    private Label pageTitle = null!;
    private Label userLabel = null!;

    private Button dashboardButton = null!;
    private Button patientsButton = null!;
    private Button doctorsButton = null!;
    private Button departmentsButton = null!;
    private Button appointmentsButton = null!;
    private Button admissionsButton = null!;
    private Button billingButton = null!;
    private Button reportsButton = null!;

    public MainForm(string username)
    {
        _username = username;
        InitializeComponent();
        ShowDashboard();
    }

    private void InitializeComponent()
    {
        Text = "HospitalPro | Hospital Management System";
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        MinimumSize = new Size(1050, 650);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10);

        sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 245,
            BackColor = Color.FromArgb(20, 43, 70)
        };

        headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 75,
            BackColor = Color.White
        };

        contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 247, 250),
            Padding = new Padding(20)
        };

        var brandLabel = new Label
        {
            Text = "HOSPITALPRO",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            Location = new Point(22, 24),
            AutoSize = true
        };

        var brandSubtitle = new Label
        {
            Text = "Hospital Management System",
            ForeColor = Color.LightGray,
            Font = new Font("Segoe UI", 8),
            Location = new Point(25, 60),
            AutoSize = true
        };

        sidebar.Controls.Add(brandLabel);
        sidebar.Controls.Add(brandSubtitle);

        dashboardButton = CreateNavigationButton("Dashboard", 115);
        patientsButton = CreateNavigationButton("Patients", 165);
        doctorsButton = CreateNavigationButton("Doctors", 215);
        departmentsButton = CreateNavigationButton("Departments", 265);
        appointmentsButton = CreateNavigationButton("Appointments", 315);
        admissionsButton = CreateNavigationButton("Admissions", 365);
        billingButton = CreateNavigationButton("Billing & Payments", 415);
        reportsButton = CreateNavigationButton("Reports", 465);

        dashboardButton.Click += (_, _) => ShowDashboard();

        patientsButton.Click += (_, _) => OpenPatients();

        doctorsButton.Click += (_, _) =>
            ShowComingSoon("Doctor Management");

        departmentsButton.Click += (_, _) =>
            ShowComingSoon("Department Management");

        appointmentsButton.Click += (_, _) =>
            ShowComingSoon("Appointment Management");

        admissionsButton.Click += (_, _) =>
            ShowComingSoon("Admission Management");

        billingButton.Click += (_, _) =>
            ShowComingSoon("Billing and Payments");

        reportsButton.Click += (_, _) =>
            ShowComingSoon("Reports");

        sidebar.Controls.AddRange(new Control[]
        {
            dashboardButton,
            patientsButton,
            doctorsButton,
            departmentsButton,
            appointmentsButton,
            admissionsButton,
            billingButton,
            reportsButton
        });

        pageTitle = new Label
        {
            Text = "Dashboard",
            Font = new Font("Segoe UI", 17, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 50, 75),
            Location = new Point(25, 22),
            AutoSize = true
        };

        userLabel = new Label
        {
            Text = $"Logged in as: {_username}",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(75, 85, 100),
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };

        var logoutButton = new Button
        {
            Text = "Logout",
            Size = new Size(100, 38),
            BackColor = Color.FromArgb(190, 55, 65),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Cursor = Cursors.Hand
        };

        logoutButton.FlatAppearance.BorderSize = 0;

        logoutButton.Click += (_, _) =>
        {
            var result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Close();
            }
        };

        headerPanel.Controls.Add(pageTitle);
        headerPanel.Controls.Add(userLabel);
        headerPanel.Controls.Add(logoutButton);

        headerPanel.Resize += (_, _) =>
        {
            logoutButton.Location = new Point(
                headerPanel.ClientSize.Width - 125, 18);

            userLabel.Location = new Point(
                logoutButton.Left - userLabel.Width - 20, 28);
        };

        Controls.Add(contentPanel);
        Controls.Add(headerPanel);
        Controls.Add(sidebar);
    }

    private Button CreateNavigationButton(string text, int top)
    {
        return new Button
        {
            Text = "   " + text,
            Location = new Point(12, top),
            Size = new Size(220, 43),
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(20, 43, 70),
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 9),
            Cursor = Cursors.Hand
        };
    }

    private void ShowDashboard()
    {
        pageTitle.Text = "Dashboard";
        contentPanel.Controls.Clear();

        var dashboard = new DashboardForm
        {
            Dock = DockStyle.Fill
        };

        contentPanel.Controls.Add(dashboard);
    }

    private void OpenPatients()
    {
        using var patientForm = new PatientForm();

        patientForm.ShowDialog(this);

        ShowDashboard();
    }

    private void ShowComingSoon(string module)
    {
        pageTitle.Text = module;
        contentPanel.Controls.Clear();

        var message = new Label
        {
            Text = $"{module}\n\nThis module will be implemented in a future development phase.",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 16),
            ForeColor = Color.FromArgb(75, 90, 110)
        };

        contentPanel.Controls.Add(message);
    }
}
