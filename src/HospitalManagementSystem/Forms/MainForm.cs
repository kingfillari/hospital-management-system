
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

            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(850, 550);

            BackColor = backgroundColor;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.Sizable;
            AutoScaleMode = AutoScaleMode.Dpi;

            sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = sidebarColor
            };

            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.White,
                Padding = new Padding(20, 10, 20, 10)
            };

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = backgroundColor,
                Padding = new Padding(20),
                AutoScroll = true
            };

            CreateSidebar();
            CreateHeader();

            Controls.Add(contentPanel);
            Controls.Add(headerPanel);
            Controls.Add(sidebarPanel);

            Resize += MainForm_Resize;
            headerPanel.Resize += (sender, e) =>
                PositionHeaderLabels();
        }

        private void CreateSidebar()
        {
            applicationTitleLabel = new Label
            {
                Text = "HOSPITAL\nMANAGEMENT",
                Location = new Point(15, 20),
                Size = new Size(200, 80),
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                UseCompatibleTextRendering = true
            };

            Label navigationLabel = new Label
            {
                Text = "MAIN NAVIGATION",
                Location = new Point(20, 115),
                Size = new Size(190, 25),
                ForeColor = Color.FromArgb(165, 180, 200),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            navigationPanel = new Panel
            {
                Location = new Point(0, 150),
                Width = sidebarPanel.ClientSize.Width,
                Height = Math.Max(
                    100,
                    sidebarPanel.ClientSize.Height - 220),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                AutoScroll = true,
                BackColor = sidebarColor
            };

            int top = 10;

            dashboardButton = CreateNavigationButton("Dashboard", top);
            top += 52;

            patientsButton = CreateNavigationButton("Patients", top);
            top += 52;

            doctorsButton = CreateNavigationButton("Doctors", top);
            top += 52;

            departmentsButton = CreateNavigationButton("Departments", top);
            top += 52;

            appointmentsButton = CreateNavigationButton("Appointments", top);
            top += 52;

            admissionsButton = CreateNavigationButton("Admissions", top);
            top += 52;

            billingButton = CreateNavigationButton("Billing", top);
            top += 52;

            staffButton = CreateNavigationButton("Staff Management", top);
            top += 52;

            reportsButton = CreateNavigationButton("Reports", top);

            dashboardButton.Click += (sender, e) => ShowDashboard();
            patientsButton.Click += (sender, e) => OpenPatients();
            doctorsButton.Click += (sender, e) => OpenDoctors();
            departmentsButton.Click += (sender, e) => OpenDepartments();
            appointmentsButton.Click += (sender, e) => OpenAppointments();
            admissionsButton.Click += (sender, e) => OpenAdmissions();
            billingButton.Click += (sender, e) => OpenBilling();
            staffButton.Click += (sender, e) => ShowComingSoon("Staff Management");
            reportsButton.Click += (sender, e) => OpenReports();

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

            logoutButton = CreateNavigationButton("Logout", 0);
            logoutButton.BackColor = Color.FromArgb(155, 55, 65);
            logoutButton.Anchor = AnchorStyles.Bottom |
                                  AnchorStyles.Left |
                                  AnchorStyles.Right;

            logoutButton.Click += LogoutButton_Click;

            sidebarPanel.Controls.Add(applicationTitleLabel);
            sidebarPanel.Controls.Add(navigationLabel);
            sidebarPanel.Controls.Add(navigationPanel);
            sidebarPanel.Controls.Add(logoutButton);

            sidebarPanel.Resize += (sender, e) =>
                LayoutSidebar();

            LayoutSidebar();
        }

        private void LayoutSidebar()
        {
            if (sidebarPanel == null ||
                navigationPanel == null ||
                logoutButton == null)
            {
                return;
            }

            int sidebarWidth = sidebarPanel.ClientSize.Width;
            int sidebarHeight = sidebarPanel.ClientSize.Height;

            applicationTitleLabel.Width = Math.Max(150, sidebarWidth - 30);

            navigationPanel.Location = new Point(0, 150);
            navigationPanel.Size = new Size(
                sidebarWidth,
                Math.Max(100, sidebarHeight - 220));

            logoutButton.Size = new Size(
                Math.Max(150, sidebarWidth - 30),
                43);

            logoutButton.Location = new Point(
                15,
                Math.Max(155, sidebarHeight - 58));

            foreach (Control control in navigationPanel.Controls)
            {
                if (control is Button button)
                {
                    button.Width = Math.Max(150, sidebarWidth - 30);
                }
            }
        }

        private Button CreateNavigationButton(string text, int top)
        {
            Button button = new Button
            {
                Text = "   " + text,
                Location = new Point(15, top),
                Size = new Size(200, 43),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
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
                Location = new Point(25, 15),
                Size = new Size(300, 55),
                AutoSize = false,
                AutoEllipsis = true,
                Font = new Font("Segoe UI", 19F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68),
                TextAlign = ContentAlignment.MiddleLeft,
                UseCompatibleTextRendering = true
            };

            welcomeLabel = new Label
            {
                Text = "Welcome, " + username,
                AutoSize = false,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 100, 150),
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true,
                UseCompatibleTextRendering = true
            };

            dateLabel = new Label
            {
                Text = DateTime.Now.ToString("dd MMM yyyy"),
                AutoSize = false,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleRight,
                UseCompatibleTextRendering = true
            };

            headerPanel.Controls.Add(pageTitleLabel);
            headerPanel.Controls.Add(welcomeLabel);
            headerPanel.Controls.Add(dateLabel);

            PositionHeaderLabels();
        }

        private void PositionHeaderLabels()
        {
            if (pageTitleLabel == null ||
                welcomeLabel == null ||
                dateLabel == null ||
                headerPanel == null)
            {
                return;
            }

            int headerWidth = headerPanel.ClientSize.Width;
            int rightMargin = 25;
            int leftMargin = 25;

            int rightSectionWidth = Math.Max(
                220,
                Math.Max(
                    welcomeLabel.PreferredWidth,
                    dateLabel.PreferredWidth));

            rightSectionWidth = Math.Min(
                rightSectionWidth,
                Math.Max(180, headerWidth - 260));

            int rightPosition = Math.Max(
                leftMargin + 180,
                headerWidth - rightMargin - rightSectionWidth);

            welcomeLabel.Location = new Point(
                rightPosition,
                10);

            welcomeLabel.Size = new Size(
                Math.Max(160, headerWidth - rightPosition - rightMargin),
                30);

            dateLabel.Location = new Point(
                rightPosition,
                40);

            dateLabel.Size = new Size(
                Math.Max(160, headerWidth - rightPosition - rightMargin),
                25);

            pageTitleLabel.Location = new Point(
                leftMargin,
                12);

            pageTitleLabel.Size = new Size(
                Math.Max(120, rightPosition - leftMargin - 20),
                55);
        }

        private void MainForm_Resize(object? sender, EventArgs e)
        {
            PositionHeaderLabels();
            LayoutSidebar();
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

        private void ClearContent()
        {
            while (contentPanel.Controls.Count > 0)
            {
                Control oldControl = contentPanel.Controls[0];

                contentPanel.Controls.RemoveAt(0);
                oldControl.Dispose();
            }
        }

        private void DisplayPage(Control page, string title)
        {
            SetPageTitle(title);
            ClearContent();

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
            ClearContent();

            Panel panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(40),
                AutoScroll = true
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
            dashboardAction.Click += (sender, e) => ShowDashboard();

            panel.Controls.Add(title);
            panel.Controls.Add(message);
            panel.Controls.Add(dashboardAction);

            contentPanel.Controls.Add(panel);
        }

        private void LogoutButton_Click(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                this,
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
