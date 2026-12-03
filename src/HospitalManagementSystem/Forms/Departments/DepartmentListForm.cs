
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Departments
{
    public class DepartmentListForm : Form
    {
        private DataGridView departmentsGridView = null!;
        private TextBox searchTextBox = null!;

        private Label titleLabel = null!;
        private Label totalLabel = null!;

        private Button searchButton = null!;
        private Button refreshButton = null!;
        private Button editButton = null!;
        private Button deleteButton = null!;
        private Button closeButton = null!;

        private readonly BindingSource departmentBindingSource;

        public DepartmentListForm()
        {
            departmentBindingSource = new BindingSource();

            InitializeComponent();
            LoadDepartments();
        }

        private void InitializeComponent()
        {
            Text = "Department Records";
            Size = new Size(1050, 650);
            MinimumSize = new Size(850, 520);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            // Header
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.White
            };

            titleLabel = new Label
            {
                Text = "Department Records",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68),
                AutoSize = true,
                Location = new Point(25, 18)
            };

            totalLabel = new Label
            {
                Text = "Total Departments: 0",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 115, 175),
                AutoSize = true,
                Location = new Point(770, 35),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            header.Controls.Add(titleLabel);
            header.Controls.Add(totalLabel);

            // Search panel
            Panel searchPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            Label searchLabel = new Label
            {
                Text = "Search by department ID, name or location",
                AutoSize = true,
                Location = new Point(25, 8),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            searchTextBox = new TextBox
            {
                Location = new Point(25, 35),
                Size = new Size(360, 30),
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "Enter department information..."
            };

            searchTextBox.TextChanged +=
                (sender, e) => ApplySearch();

            searchButton = CreateButton(
                "Search",
                Color.FromArgb(35, 115, 180)
            );

            searchButton.Location = new Point(400, 33);
            searchButton.Click += (sender, e) => ApplySearch();

            refreshButton = CreateButton(
                "Refresh",
                Color.FromArgb(85, 100, 120)
            );

            refreshButton.Location = new Point(515, 33);
            refreshButton.Click += RefreshButton_Click;

            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(searchTextBox);
            searchPanel.Controls.Add(searchButton);
            searchPanel.Controls.Add(refreshButton);

            // Department grid
            departmentsGridView = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(225, 230, 235),
                Font = new Font("Segoe UI", 9.5F)
            };

            departmentsGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 55, 80);

            departmentsGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            departmentsGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            departmentsGridView.ColumnHeadersHeight = 42;
            departmentsGridView.RowTemplate.Height = 40;

            departmentsGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 248);

            departmentsGridView.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 45, 60);

            departmentsGridView.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 249, 252);

            ConfigureColumns();

            departmentsGridView.CellDoubleClick +=
                DepartmentsGridView_CellDoubleClick;

            // Footer
            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 75,
                BackColor = Color.White
            };

            editButton = CreateButton(
                "Edit Department",
                Color.FromArgb(30, 135, 105)
            );

            editButton.Size = new Size(150, 40);
            editButton.Location = new Point(25, 17);
            editButton.Click += EditButton_Click;

            deleteButton = CreateButton(
                "Delete Department",
                Color.FromArgb(190, 65, 65)
            );

            deleteButton.Size = new Size(160, 40);
            deleteButton.Location = new Point(190, 17);
            deleteButton.Click += DeleteButton_Click;

            closeButton = CreateButton(
                "Close",
                Color.FromArgb(90, 100, 115)
            );

            closeButton.Size = new Size(110, 40);
            closeButton.Location = new Point(900, 17);
            closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeButton.Click += (sender, e) => Close();

            footer.Controls.Add(editButton);
            footer.Controls.Add(deleteButton);
            footer.Controls.Add(closeButton);

            // Add controls in docking order
            Controls.Add(departmentsGridView);
            Controls.Add(footer);
            Controls.Add(searchPanel);
            Controls.Add(header);

            Resize += DepartmentListForm_Resize;
        }

        private void ConfigureColumns()
        {
            AddColumn("DepartmentId", "Department ID", 90);
            AddColumn("Name", "Department Name", 150);
            AddColumn("Location", "Location", 120);
            AddColumn("Description", "Description", 250);
            AddColumn("CreatedDate", "Created Date", 110);
        }

        private void AddColumn(
            string propertyName,
            string heading,
            float weight)
        {
            DataGridViewTextBoxColumn column =
                new DataGridViewTextBoxColumn
                {
                    Name = propertyName,
                    DataPropertyName = propertyName,
                    HeaderText = heading,
                    FillWeight = weight,
                    SortMode = DataGridViewColumnSortMode.Automatic
                };

            if (propertyName == "CreatedDate")
            {
                column.DefaultCellStyle.Format = "dd MMM yyyy";
            }

            departmentsGridView.Columns.Add(column);
        }

        private Button CreateButton(string text, Color color)
        {
            return new Button
            {
                Text = text,
                Size = new Size(110, 36),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void LoadDepartments()
        {
            departmentBindingSource.DataSource =
                DepartmentForm.Departments;

            departmentsGridView.DataSource =
                departmentBindingSource;

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            totalLabel.Text =
                $"Total Departments: {DepartmentForm.Departments.Count}";
        }

        private void ApplySearch()
        {
            string value = searchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                departmentBindingSource.DataSource =
                    DepartmentForm.Departments;

                departmentBindingSource.ResetBindings(false);
                return;
            }

            var filtered = DepartmentForm.Departments
                .Where(department =>
                    department.DepartmentId.ToString().Contains(
                        value,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    department.Name.Contains(
                        value,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    department.Location.Contains(
                        value,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            departmentBindingSource.DataSource =
                new BindingList<DepartmentForm.DepartmentRecord>(
                    filtered
                );

            departmentBindingSource.ResetBindings(false);
        }

        private void RefreshButton_Click(
            object? sender,
            EventArgs e)
        {
            searchTextBox.Clear();
            LoadDepartments();

            MessageBox.Show(
                "Department records refreshed successfully.",
                "Refresh Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private DepartmentForm.DepartmentRecord?
            GetSelectedDepartment()
        {
            return departmentsGridView.CurrentRow?.DataBoundItem
                as DepartmentForm.DepartmentRecord;
        }

        private void EditButton_Click(
            object? sender,
            EventArgs e)
        {
            DepartmentForm.DepartmentRecord? department =
                GetSelectedDepartment();

            if (department == null)
            {
                MessageBox.Show(
                    "Please select a department to edit.",
                    "Selection Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            using Form editForm =
                CreateEditForm(department);

            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                ApplySearch();
                UpdateTotal();
            }
        }

        private Form CreateEditForm(
            DepartmentForm.DepartmentRecord department)
        {
            return new DepartmentEditDialog(department);
        }

        private void DeleteButton_Click(
            object? sender,
            EventArgs e)
        {
            DepartmentForm.DepartmentRecord? department =
                GetSelectedDepartment();

            if (department == null)
            {
                MessageBox.Show(
                    "Please select a department to delete.",
                    "Selection Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete {department.Name}?",
                "Confirm Department Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            DepartmentForm.Departments.Remove(department);

            ApplySearch();
            UpdateTotal();

            MessageBox.Show(
                "Department deleted successfully.",
                "Deletion Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void DepartmentsGridView_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditButton_Click(sender, EventArgs.Empty);
            }
        }

        private void DepartmentListForm_Resize(
            object? sender,
            EventArgs e)
        {
            if (closeButton != null)
            {
                closeButton.Location = new Point(
                    Math.Max(700, ClientSize.Width - 145),
                    17
                );
            }

            if (totalLabel != null)
            {
                totalLabel.Location = new Point(
                    Math.Max(600, ClientSize.Width - 275),
                    35
                );
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                departmentBindingSource.Dispose();
            }

            base.Dispose(disposing);
        }

        // Department editing dialog
        private class DepartmentEditDialog : Form
        {
            private readonly DepartmentForm.DepartmentRecord department;

            private TextBox nameTextBox = null!;
            private TextBox locationTextBox = null!;
            private TextBox descriptionTextBox = null!;

            public DepartmentEditDialog(
                DepartmentForm.DepartmentRecord department)
            {
                this.department = department;

                InitializeEditForm();
                LoadDepartment();
            }

            private void InitializeEditForm()
            {
                Text = "Edit Department";
                Size = new Size(530, 430);
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                BackColor = Color.FromArgb(245, 247, 250);
                Font = new Font("Segoe UI", 9F);

                Label title = new Label
                {
                    Text = "Update Department",
                    Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(25, 20)
                };

                Label nameLabel =
                    CreateLabel("Department Name:", 30, 90);

                Label locationLabel =
                    CreateLabel("Location:", 30, 150);

                Label descriptionLabel =
                    CreateLabel("Description:", 30, 210);

                nameTextBox = new TextBox
                {
                    Location = new Point(175, 85),
                    Size = new Size(290, 30)
                };

                locationTextBox = new TextBox
                {
                    Location = new Point(175, 145),
                    Size = new Size(290, 30)
                };

                descriptionTextBox = new TextBox
                {
                    Location = new Point(175, 205),
                    Size = new Size(290, 75),
                    Multiline = true,
                    ScrollBars = ScrollBars.Vertical
                };

                Button saveButton = new Button
                {
                    Text = "Save Changes",
                    Location = new Point(175, 320),
                    Size = new Size(140, 40),
                    BackColor = Color.FromArgb(30, 135, 105),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };

                saveButton.Click += SaveChanges_Click;

                Button cancelButton = new Button
                {
                    Text = "Cancel",
                    Location = new Point(325, 320),
                    Size = new Size(100, 40),
                    BackColor = Color.FromArgb(180, 65, 65),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };

                cancelButton.Click += (sender, e) => Close();

                Controls.Add(title);
                Controls.Add(nameLabel);
                Controls.Add(locationLabel);
                Controls.Add(descriptionLabel);
                Controls.Add(nameTextBox);
                Controls.Add(locationTextBox);
                Controls.Add(descriptionTextBox);
                Controls.Add(saveButton);
                Controls.Add(cancelButton);
            }

            private Label CreateLabel(string text, int x, int y)
            {
                return new Label
                {
                    Text = text,
                    Location = new Point(x, y),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                };
            }

            private void LoadDepartment()
            {
                nameTextBox.Text = department.Name;
                locationTextBox.Text = department.Location;
                descriptionTextBox.Text = department.Description;
            }

            private void SaveChanges_Click(
                object? sender,
                EventArgs e)
            {
                string name = nameTextBox.Text.Trim();
                string location = locationTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(name) ||
                    string.IsNullOrWhiteSpace(location))
                {
                    MessageBox.Show(
                        "Department name and location are required.",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                bool duplicate = DepartmentForm.Departments.Any(
                    item =>
                        item.DepartmentId != department.DepartmentId
                        &&
                        item.Name.Equals(
                            name,
                            StringComparison.OrdinalIgnoreCase
                        )
                );

                if (duplicate)
                {
                    MessageBox.Show(
                        "Another department already uses this name.",
                        "Duplicate Department",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                department.Name = name;
                department.Location = location;
                department.Description =
                    descriptionTextBox.Text.Trim();

                MessageBox.Show(
                    "Department updated successfully.",
                    "Update Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
