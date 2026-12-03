
using System;
using System.Drawing;
using System.Windows.Forms;

using HospitalManagementSystem.Forms.Doctors;
using HospitalManagementSystem.Forms.Departments;
using HospitalManagementSystem.Forms.Patients;

namespace HospitalManagementSystem.Forms
{
    public class MainForm : Form
    {
        private Panel sidebarPanel;
        private Panel headerPanel;
        private Panel contentPanel;

        private Label applicationTitleLabel;
        private Label pageTitleLabel;
        private Label welcomeLabel;

        private Button dashboardButton;
        private Button patientsButton;
        private Button doctorsButton;
        private Button departmentsButton;
        private Button appointmentsButton;
        private Button admissionsButton;
        private Button staffButton;
        private Button reportsButton;
        private Button logoutButton;

        private readonly string username;

        public MainForm(string username)
        {
            this.username = username;

            InitializeComponent();
            ShowDashboard();
        }

        private void InitializeComponent()
        {
            Text = "Hospital Management System";
            Size = new Size(1400, 850);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 250,
                BackColor = Color.FromArgb(25, 42, 65)
            };

            applicationTitleLabel = new Label
            {
                Text = "HOSPITAL\nMANAGEMENT",
                Location = new Point(20, 25),
                Size = new Size(210, 75),
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label navigationLabel = new Label
            {
                Text = "MAIN NAVIGATION",
                Location = new Point(22, 120),
                Size = new Size(200, 25),
                ForeColor = Color.FromArgb(165, 180, 200),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };

            dashboardButton = CreateNavigationButton(
                "Dashboard", 160);

            patientsButton = CreateNavigationButton(
                "Patients", 215);

            doctorsButton = CreateNavigationButton(
                "Doctors", 270);

            departmentsButton = CreateNavigationButton(
                "Departments", 325);

            appointmentsButton = CreateNavigationButton(
                "Appointments", 380);

            admissionsButton = CreateNavigationButton(
                "Admissions", 435);

            staffButton = CreateNavigationButton(
                "Staff Management", 490);

            reportsButton = CreateNavigationButton(
                "Reports", 545);

            dashboardButton.Click +=
                (sender, e) => ShowDashboard();

            patientsButton.Click +=
                (sender, e) => OpenPatients();

            doctorsButton.Click +=
                (sender, e) => OpenDoctors();

            departmentsButton.Click +=
                (sender, e) => OpenDepartments();

            appointmentsButton.Click +=
                (sender, e) => ShowComingSoon("Appointments");

            admissionsButton.Click +=
                (sender, e) => ShowComingSoon("Admissions");

            staffButton.Click +=
                (sender, e) => ShowComingSoon("Staff Management");

            reportsButton.Click +=
                (sender, e) => ShowComingSoon("Reports");

            logoutButton = CreateNavigationButton(
                "Logout", 745);

            logoutButton.BackColor =
                Color.FromArgb(155, 55, 65);

            logoutButton.Click += LogoutButton_Click;

            sidebarPanel.Controls.Add(applicationTitleLabel);
            sidebarPanel.Controls.Add(navigationLabel);
            sidebarPanel.Controls.Add(dashboardButton);
            sidebarPanel.Controls.Add(patientsButton);
            sidebarPanel.Controls.Add(doctorsButton);
            sidebarPanel.Controls.Add(departmentsButton);
            sidebarPanel.Controls.Add(appointmentsButton);
            sidebarPanel.Controls.Add(admissionsButton);
            sidebarPanel.Controls.Add(staffButton);
            sidebarPanel.Controls.Add(reportsButton);
            sidebarPanel.Controls.Add(logoutButton);

            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.White,
                Padding = new Padding(25)
            };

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
                Text = $"Welcome, {username}",
                Location = new Point(850, 30),
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 100, 150)
            };

            headerPanel.Controls.Add(pageTitleLabel);
            headerPanel.Controls.Add(welcomeLabel);

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(20)
            };

            Controls.Add(contentPanel);
            Controls.Add(headerPanel);
            Controls.Add(sidebarPanel);

            Resize += MainForm_Resize;
        }

        private Button CreateNavigationButton(
            string text,
            int top)
        {
            return new Button
            {
                Text = text,
                Location = new Point(15, top),
                Size = new Size(220, 43),
                BackColor = Color.FromArgb(35, 55, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Font = new Font("Segoe UI", 9.5F),
                Cursor = Cursors.Hand
            };
        }

        private void SetPageTitle(string title)
        {
            pageTitleLabel.Text = title;
        }

        private void ShowDashboard()
        {
            SetPageTitle("Dashboard");

            contentPanel.Controls.Clear();

            DashboardForm dashboard = new DashboardForm
            {
                Dock = DockStyle.Fill
            };

            contentPanel.Controls.Add(dashboard);
        }

        private void OpenPatients()
        {
            SetPageTitle("Patient Management");

            using PatientForm patientForm = new PatientForm();

            patientForm.ShowDialog(this);

            ShowDashboard();
        }

        private void OpenDoctors()
        {
            SetPageTitle("Doctor Management");

            using DoctorForm doctorForm = new DoctorForm();

            doctorForm.ShowDialog(this);

            ShowDashboard();
        }

        private void OpenDepartments()
        {
            SetPageTitle("Department Management");

            using DepartmentForm departmentForm =
                new DepartmentForm();

            departmentForm.ShowDialog(this);

            ShowDashboard();
        }

        private void ShowComingSoon(string moduleName)
        {
            SetPageTitle(moduleName);

            contentPanel.Controls.Clear();

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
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

            panel.Controls.Add(title);
            panel.Controls.Add(message);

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

        private void MainForm_Resize(
            object? sender,
            EventArgs e)
        {
            if (welcomeLabel != null && headerPanel != null)
            {
                welcomeLabel.Location = new Point(
                    Math.Max(400, headerPanel.ClientSize.Width - 230),
                    30);
            }
        }
    }
}
