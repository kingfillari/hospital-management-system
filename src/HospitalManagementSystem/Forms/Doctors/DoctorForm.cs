
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Doctors
{
    public class DoctorForm : Form
    {
        public static BindingList<DoctorRecord> Doctors { get; } =
            new BindingList<DoctorRecord>();

        private Label titleLabel = null!;
        private Label subtitleLabel = null!;
        private Label totalDoctorsLabel = null!;
        private Label activeDoctorsLabel = null!;
        private Label informationLabel = null!;

        private Button addDoctorButton = null!;
        private Button viewDoctorsButton = null!;
        private Button refreshButton = null!;
        private Button closeButton = null!;

        private Panel headerPanel = null!;
        private Panel statisticsPanel = null!;
        private Panel actionPanel = null!;

        public DoctorForm()
        {
            InitializeComponent();
            UpdateStatistics();
        }

        private void InitializeComponent()
        {
            Text = "Doctor Management";
            Size = new Size(950, 620);
            MinimumSize = new Size(800, 500);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 115,
                BackColor = Color.White,
                Padding = new Padding(25)
            };

            titleLabel = new Label
            {
                Text = "Doctor Management",
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68),
                AutoSize = true,
                Location = new Point(25, 18)
            };

            subtitleLabel = new Label
            {
                Text = "Register, view and manage hospital doctors.",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(29, 67)
            };

            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(subtitleLabel);

            statisticsPanel = new Panel
            {
                Location = new Point(35, 150),
                Size = new Size(850, 145),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Label statisticsTitle = new Label
            {
                Text = "Doctor Overview",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 55, 75),
                AutoSize = true,
                Location = new Point(25, 18)
            };

            totalDoctorsLabel = new Label
            {
                Text = "Total Doctors: 0",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 110, 175),
                AutoSize = true,
                Location = new Point(30, 75)
            };

            activeDoctorsLabel = new Label
            {
                Text = "Available Doctors: 0",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 140, 100),
                AutoSize = true,
                Location = new Point(390, 75)
            };

            statisticsPanel.Controls.Add(statisticsTitle);
            statisticsPanel.Controls.Add(totalDoctorsLabel);
            statisticsPanel.Controls.Add(activeDoctorsLabel);

            actionPanel = new Panel
            {
                Location = new Point(35, 325),
                Size = new Size(850, 175),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Label actionTitle = new Label
            {
                Text = "Doctor Operations",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                ForeColor = Color.FromArgb(40, 55, 75),
                Location = new Point(25, 18)
            };

            addDoctorButton = CreateButton(
                "Register New Doctor",
                Color.FromArgb(35, 125, 190));

            addDoctorButton.Location = new Point(30, 75);
            addDoctorButton.Size = new Size(220, 45);
            addDoctorButton.Click += AddDoctorButton_Click;

            viewDoctorsButton = CreateButton(
                "View Doctor Records",
                Color.FromArgb(30, 135, 105));

            viewDoctorsButton.Location = new Point(275, 75);
            viewDoctorsButton.Size = new Size(220, 45);
            viewDoctorsButton.Click += ViewDoctorsButton_Click;

            refreshButton = CreateButton(
                "Refresh Statistics",
                Color.FromArgb(90, 100, 120));

            refreshButton.Location = new Point(520, 75);
            refreshButton.Size = new Size(220, 45);
            refreshButton.Click += RefreshButton_Click;

            actionPanel.Controls.Add(actionTitle);
            actionPanel.Controls.Add(addDoctorButton);
            actionPanel.Controls.Add(viewDoctorsButton);
            actionPanel.Controls.Add(refreshButton);

            informationLabel = new Label
            {
                Text = "Manage doctor information and hospital assignments.",
                AutoSize = true,
                ForeColor = Color.Gray,
                Location = new Point(38, 530),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            closeButton = CreateButton(
                "Close",
                Color.FromArgb(100, 105, 115));

            closeButton.Size = new Size(110, 38);
            closeButton.Location = new Point(775, 520);
            closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            closeButton.Click += (sender, e) => Close();

            Controls.Add(headerPanel);
            Controls.Add(statisticsPanel);
            Controls.Add(actionPanel);
            Controls.Add(informationLabel);
            Controls.Add(closeButton);
        }

        private Button CreateButton(string text, Color color)
        {
            return new Button
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void AddDoctorButton_Click(
            object? sender,
            EventArgs e)
        {
            using AddDoctorForm form = new AddDoctorForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                UpdateStatistics();
            }
        }

        private void ViewDoctorsButton_Click(
            object? sender,
            EventArgs e)
        {
            using DoctorListForm form = new DoctorListForm();

            form.ShowDialog(this);

            UpdateStatistics();
        }

        private void RefreshButton_Click(
            object? sender,
            EventArgs e)
        {
            UpdateStatistics();

            MessageBox.Show(
                "Doctor statistics have been refreshed.",
                "Refresh Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public void UpdateStatistics()
        {
            int total = Doctors.Count;
            int available = 0;

            foreach (DoctorRecord doctor in Doctors)
            {
                if (string.Equals(
                    doctor.Status,
                    "Available",
                    StringComparison.OrdinalIgnoreCase))
                {
                    available++;
                }
            }

            totalDoctorsLabel.Text = $"Total Doctors: {total}";

            activeDoctorsLabel.Text =
                $"Available Doctors: {available}";
        }

        public static int GenerateDoctorId()
        {
            int highestId = 1000;

            foreach (DoctorRecord doctor in Doctors)
            {
                if (doctor.DoctorId > highestId)
                {
                    highestId = doctor.DoctorId;
                }
            }

            return highestId + 1;
        }

        public class DoctorRecord
        {
            public int DoctorId { get; set; }

            public string FullName { get; set; } = string.Empty;

            public string Gender { get; set; } = string.Empty;

            public string Specialization { get; set; } = string.Empty;

            public string Department { get; set; } = string.Empty;

            public string Phone { get; set; } = string.Empty;

            public string Email { get; set; } = string.Empty;

            public string Qualification { get; set; } = string.Empty;

            public string Status { get; set; } = "Available";

            public DateTime JoiningDate { get; set; }

            public override string ToString()
            {
                return $"{DoctorId} - {FullName}";
            }
        }
    }
}
