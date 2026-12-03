
using System;
using System.Drawing;
using System.Windows.Forms;

using HospitalManagementSystem.Forms.Doctors;
using HospitalManagementSystem.Forms.Departments;
using HospitalManagementSystem.Forms.Patients;
using HospitalManagementSystem.Forms.Appointments;
using HospitalManagementSystem.Forms.Admissions;
using HospitalManagementSystem.Forms.Billing;
using HospitalManagementSystem.Forms.Reports;

namespace HospitalManagementSystem.Forms
{
    public class MainForm : Form
    {
        private Panel sidebarPanel = null!;
        private Panel headerPanel = null!;
        private Panel contentPanel = null!;
        private Panel navigationPanel = null!;

        private Label applicationTitleLabel = null!;
        private Label pageTitleLabel = null!;
        private Label welcomeLabel = null!;
        private Label dateLabel = null!;

        private Button dashboardButton = null!;
        private Button patientsButton = null!;
        private Button doctorsButton = null!;
        private Button departmentsButton = null!;
        private Button appointmentsButton = null!;
        private Button admissionsButton = null!;
        private Button billingButton = null!;
        private Button staffButton = null!;
        private Button reportsButton = null!;
        private Button logoutButton = null!;

        private readonly string username;

        private readonly Color sidebarColor =
            Color.FromArgb(25, 42, 65);

        private readonly Color navigationColor =
            Color.FromArgb(35, 55, 80);

        private readonly Color accentColor =
            Color.FromArgb(35, 115, 175);

        private readonly Color backgroundColor =
            Color.FromArgb(245, 247, 250);

        private Button? activeButton;

        public MainForm(string username)
        {
            this.username = string.IsNullOrWhiteSpace(username)
                ? "User"
                : username.Trim();

            InitializeComponent();
            ShowDashboard();
        }

        private void InitializeComponent()
        {
            Text = "HospitalPro | Hospital Management System";
            Size = new Size(1400, 850);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = backgroundColor;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.Sizable;

            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = sidebarColor
            };

            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.White,
                Padding = new Padding(25)
            };

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backgroundColor,
                Padding = new Padding(20)
            };

            CreateSidebar();
            CreateHeader();

            Controls.Add(contentPanel);
            Controls.Add(headerPanel);
            Controls.Add(sidebarPanel);

            Resize += MainForm_Resize;
        }

        private void CreateSidebar()
        {
            applicationTitleLabel = new Label
            {
                Text = "HOSPITAL\nMANAGEMENT",
                Location = new Point(20, 20),
                Size = new Size(210, 80),
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label navigationLabel = new Label
            {
                Text = "MAIN NAVIGATION",
                Location = new Point(22, 115),
                Size = new Size(200, 25),
                ForeColor = Color.FromArgb(165, 180, 200),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };

            navigationPanel = new Panel
            {
                Location = new Point(0, 150),
                Width = sidebarPanel.Width,
                Height = 600,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left,
                AutoScroll = true,
                BackColor = sidebarColor
            };

            int top = 10;

            dashboardButton = CreateNavigationButton(
                "Dashboard", top);
            top += 52;

            patientsButton = CreateNavigationButton(
                "Patients", top);
            top += 52;

            doctorsButton = CreateNavigationButton(
                "Doctors", top);
            top += 52;

            departmentsButton = CreateNavigationButton(
                "Departments", top);
            top += 52;

            appointmentsButton = CreateNavigationButton(
                "Appointments", top);
            top += 52;

            admissionsButton = CreateNavigationButton(
                "Admissions", top);
            top += 52;

            billingButton = CreateNavigationButton(
                "Billing", top);
            top += 52;

            staffButton = CreateNavigationButton(
                "Staff Management", top);
            top += 52;

            reportsButton = CreateNavigationButton(
                "Reports", top);

            dashboardButton.Click +=
                (sender, e) => ShowDashboard();

            patientsButton.Click +=
                (sender, e) => OpenPatients();

            doctorsButton.Click +=
                (sender, e) => OpenDoctors();

            departmentsButton.Click +=
                (sender, e) => OpenDepartments();

            appointmentsButton.Click +=
                (sender, e) => OpenAppointments();

            admissionsButton.Click +=
                (sender, e) => OpenAdmissions();

            billingButton.Click +=
                (sender, e) => OpenBilling();

            staffButton.Click +=
                (sender, e) => ShowComingSoon("Staff Management");

            reportsButton.Click +=
                (sender, e) => OpenReports();

            navigationPanel.Controls.AddRange(new Control[]
            {
                dashboardButton,
                patientsButton,
                doctorsButton,
                departmentsButton,
                appointmentsButton,
                admissionsButton,
                billingButton,
                staffButton,
                reportsButton
            });

            logoutButton = CreateNavigationButton(
                "Logout", 0);

            logoutButton.BackColor = Color.FromArgb(155, 55, 65);
            logoutButton.Anchor =
                AnchorStyles.Bottom | AnchorStyles.Left;

            logoutButton.Location = new Point(15, 0);
            logoutButton.Click += LogoutButton_Click;

            sidebarPanel.Controls.Add(applicationTitleLabel);
            sidebarPanel.Controls.Add(navigationLabel);
            sidebarPanel.Controls.Add(navigationPanel);
            sidebarPanel.Controls.Add(logoutButton);

            sidebarPanel.Resize += (sender, e) =>
            {
                navigationPanel.Width = sidebarPanel.ClientSize.Width;
                navigationPanel.Height =
                    Math.Max(100, sidebarPanel.ClientSize.Height - 225);

                logoutButton.Location = new Point(
                    15,
                    sidebarPanel.ClientSize.Height - 60);
            };
        }

        private Button CreateNavigationButton(
            string text,
            int top)
        {
            Button button = new Button
            {
                Text = "   " + text,
                Location = new Point(15, top),
                Size = new Size(220, 43),
                BackColor = navigationColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Font = new Font("Segoe UI", 9.5F),
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(50, 80, 110);

            return button;
        }

        private void CreateHeader()
        {
            pageTitleLabel = new Label
            {
                Text = "Dashboard",
                Location = new Point(25, 22),
                AutoSize = true,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68)
            };

            welcomeLabel = new Label
            {
                Text = "Welcome, " + username,
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 100, 150)
            };

            dateLabel = new Label
            {
                Text = DateTime.Now.ToString("dd MMM yyyy"),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray
            };

            headerPanel.Controls.Add(pageTitleLabel);
            headerPanel.Controls.Add(welcomeLabel);
            headerPanel.Controls.Add(dateLabel);

            PositionHeaderLabels();
        }

        private void PositionHeaderLabels()
        {
            if (welcomeLabel == null || dateLabel == null ||
                headerPanel == null)
            {
                return;
            }

            welcomeLabel.Location = new Point(
                Math.Max(400, headerPanel.ClientSize.Width -
                    welcomeLabel.Width - 30),
                18);

            dateLabel.Location = new Point(
                Math.Max(400, headerPanel.ClientSize.Width -
                    dateLabel.Width - 30),
                43);
        }

        private void MainForm_Resize(object? sender, EventArgs e)
        {
            PositionHeaderLabels();
        }

        private void SetPageTitle(string title)
        {
            pageTitleLabel.Text = title;
        }

        private void SetActiveButton(Button button)
        {
            if (activeButton != null)
            {
                activeButton.BackColor = navigationColor;
            }

            activeButton = button;
            activeButton.BackColor = accentColor;
        }

        private void DisplayPage(Control page, string title)
        {
            SetPageTitle(title);
            contentPanel.Controls.Clear();

            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);
            page.BringToFront();
        }

        private void ShowDashboard()
        {
            SetActiveButton(dashboardButton);

            DashboardForm dashboard = new DashboardForm();

            DisplayPage(dashboard, "Dashboard");
        }

        private void OpenPatients()
        {
            SetActiveButton(patientsButton);
            SetPageTitle("Patient Management");

            using PatientForm form = new PatientForm();
            form.ShowDialog(this);

            ShowDashboard();
        }

        private void OpenDoctors()
        {
            SetActiveButton(doctorsButton);
            SetPageTitle("Doctor Management");

            using DoctorForm form = new DoctorForm();
            form.ShowDialog(this);

            ShowDashboard();
        }

        private void OpenDepartments()
        {
            SetActiveButton(departmentsButton);
            SetPageTitle("Department Management");

            using DepartmentForm form = new DepartmentForm();
            form.ShowDialog(this);

            ShowDashboard();
        }

        private void OpenAppointments()
        {
            SetActiveButton(appointmentsButton);
            SetPageTitle("Appointment Management");

            using AppointmentForm form = new AppointmentForm();
            form.ShowDialog(this);

            ShowDashboard();
        }

        private void OpenAdmissions()
        {
            SetActiveButton(admissionsButton);
            SetPageTitle("Admission Management");

            using AdmissionForm form = new AdmissionForm();
            form.ShowDialog(this);

            ShowDashboard();
        }

        private void OpenBilling()
        {
            SetActiveButton(billingButton);
            SetPageTitle("Billing Management");

            using BillingForm form = new BillingForm();
            form.ShowDialog(this);

            ShowDashboard();
        }

        private void OpenReports()
        {
            SetActiveButton(reportsButton);
            SetPageTitle("Hospital Reports");

            using ReportsForm form = new ReportsForm();
            form.ShowDialog(this);

            ShowDashboard();
        }

        private void ShowComingSoon(string moduleName)
        {
            SetActiveButton(staffButton);
            SetPageTitle(moduleName);

            contentPanel.Controls.Clear();

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(40)
            };

            Label title = new Label
            {
                Text = moduleName,
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68),
                AutoSize = true,
                Location = new Point(40, 50)
            };

            Label message = new Label
            {
                Text = "This module is currently under development.",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(45, 110)
            };

            Button dashboardAction = new Button
            {
                Text = "Return to Dashboard",
                Location = new Point(45, 165),
                Size = new Size(190, 42),
                BackColor = accentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            dashboardAction.FlatAppearance.BorderSize = 0;
            dashboardAction.Click +=
                (sender, e) => ShowDashboard();

            panel.Controls.Add(title);
            panel.Controls.Add(message);
            panel.Controls.Add(dashboardAction);

            contentPanel.Controls.Add(panel);
        }

        private void LogoutButton_Click(
            object? sender,
            EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
