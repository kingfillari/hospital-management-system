
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Departments
{
    public class DepartmentForm : Form
    {
        public static BindingList<DepartmentRecord> Departments { get; }
            = new BindingList<DepartmentRecord>();

        // Controls are initialized inside InitializeComponent().
        private Label titleLabel = null!;
        private Label totalLabel = null!;
        private Label descriptionLabel = null!;

        private TextBox departmentNameTextBox = null!;
        private TextBox locationTextBox = null!;
        private TextBox descriptionTextBox = null!;

        private Button addButton = null!;
        private Button viewButton = null!;
        private Button refreshButton = null!;
        private Button closeButton = null!;

        public DepartmentForm()
        {
            InitializeComponent();
            UpdateStatistics();
        }

        private void InitializeComponent()
        {
            Text = "Department Management";
            Size = new Size(900, 620);
            MinimumSize = new Size(750, 520);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 105,
                BackColor = Color.White
            };

            titleLabel = new Label
            {
                Text = "Department Management",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68),
                AutoSize = true,
                Location = new Point(25, 18)
            };

            descriptionLabel = new Label
            {
                Text = "Create and manage hospital departments.",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(29, 65)
            };

            header.Controls.Add(titleLabel);
            header.Controls.Add(descriptionLabel);

            Panel formPanel = new Panel
            {
                Location = new Point(30, 130),
                Size = new Size(820, 235),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Label formTitle = new Label
            {
                Text = "Register Department",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, 18),
                ForeColor = Color.FromArgb(40, 55, 75)
            };

            Label nameLabel = CreateLabel("Department Name:", 30, 75);
            Label locationLabel = CreateLabel("Location:", 30, 125);
            Label detailsLabel = CreateLabel("Description:", 430, 75);

            departmentNameTextBox = new TextBox
            {
                Location = new Point(175, 72),
                Size = new Size(210, 30),
                Font = new Font("Segoe UI", 10F)
            };

            locationTextBox = new TextBox
            {
                Location = new Point(175, 122),
                Size = new Size(210, 30),
                Font = new Font("Segoe UI", 10F)
            };

            descriptionTextBox = new TextBox
            {
                Location = new Point(550, 72),
                Size = new Size(235, 85),
                Multiline = true,
                Font = new Font("Segoe UI", 9.5F),
                ScrollBars = ScrollBars.Vertical
            };

            addButton = CreateButton(
                "Add Department",
                Color.FromArgb(30, 135, 105));

            addButton.Location = new Point(175, 175);
            addButton.Size = new Size(160, 38);
            addButton.Click += AddButton_Click;

            formPanel.Controls.Add(formTitle);
            formPanel.Controls.Add(nameLabel);
            formPanel.Controls.Add(locationLabel);
            formPanel.Controls.Add(detailsLabel);
            formPanel.Controls.Add(departmentNameTextBox);
            formPanel.Controls.Add(locationTextBox);
            formPanel.Controls.Add(descriptionTextBox);
            formPanel.Controls.Add(addButton);

            Panel overviewPanel = new Panel
            {
                Location = new Point(30, 390),
                Size = new Size(820, 115),
                BackColor = Color.White,
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Label overviewTitle = new Label
            {
                Text = "Department Overview",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Location = new Point(25, 15),
                AutoSize = true
            };

            totalLabel = new Label
            {
                Text = "Total Departments: 0",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 115, 175),
                Location = new Point(30, 65),
                AutoSize = true
            };

            viewButton = CreateButton(
                "View Departments",
                Color.FromArgb(35, 115, 180));

            viewButton.Size = new Size(175, 40);
            viewButton.Location = new Point(390, 55);
            viewButton.Click += ViewButton_Click;

            refreshButton = CreateButton(
                "Refresh",
                Color.FromArgb(90, 100, 120));

            refreshButton.Size = new Size(120, 40);
            refreshButton.Location = new Point(590, 55);
            refreshButton.Click += RefreshButton_Click;

            overviewPanel.Controls.Add(overviewTitle);
            overviewPanel.Controls.Add(totalLabel);
            overviewPanel.Controls.Add(viewButton);
            overviewPanel.Controls.Add(refreshButton);

            closeButton = CreateButton(
                "Close",
                Color.FromArgb(100, 105, 115));

            closeButton.Location = new Point(720, 525);
            closeButton.Size = new Size(120, 38);
            closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            closeButton.Click += (sender, e) => Close();

            Controls.Add(header);
            Controls.Add(formPanel);
            Controls.Add(overviewPanel);
            Controls.Add(closeButton);
        }

        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 80)
            };
        }

        private Button CreateButton(string text, Color color)
        {
            return new Button
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void AddButton_Click(object? sender, EventArgs e)
        {
            string name = departmentNameTextBox.Text.Trim();
            string location = locationTextBox.Text.Trim();
            string description = descriptionTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(
                    "Please enter a department name.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                departmentNameTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(location))
            {
                MessageBox.Show(
                    "Please enter the department location.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                locationTextBox.Focus();
                return;
            }

            bool exists = Departments.Any(
                department => department.Name.Equals(
                    name,
                    StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                MessageBox.Show(
                    "This department already exists.",
                    "Duplicate Department",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DepartmentRecord department = new DepartmentRecord
            {
                DepartmentId = GenerateDepartmentId(),
                Name = name,
                Location = location,
                Description = description,
                CreatedDate = DateTime.Today
            };

            Departments.Add(department);

            ClearFields();
            UpdateStatistics();

            MessageBox.Show(
                "Department registered successfully.",
                "Registration Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public static int GenerateDepartmentId()
        {
            int highestId = 2000;

            foreach (DepartmentRecord department in Departments)
            {
                if (department.DepartmentId > highestId)
                {
                    highestId = department.DepartmentId;
                }
            }

            return highestId + 1;
        }

        private void ClearFields()
        {
            departmentNameTextBox.Clear();
            locationTextBox.Clear();
            descriptionTextBox.Clear();

            departmentNameTextBox.Focus();
        }

        public void UpdateStatistics()
        {
            totalLabel.Text =
                $"Total Departments: {Departments.Count}";
        }

        private void ViewButton_Click(object? sender, EventArgs e)
        {
            using DepartmentListForm form = new DepartmentListForm();

            form.ShowDialog(this);

            UpdateStatistics();
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            UpdateStatistics();

            MessageBox.Show(
                "Department statistics refreshed.",
                "Refresh Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        public class DepartmentRecord
        {
            public int DepartmentId { get; set; }

            public string Name { get; set; } = string.Empty;

            public string Location { get; set; } = string.Empty;

            public string Description { get; set; } = string.Empty;

            public DateTime CreatedDate { get; set; }

            public override string ToString()
            {
                return $"{DepartmentId} - {Name}";
            }
        }
    }
}
