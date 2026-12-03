
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Doctors
{
    public class DoctorListForm : Form
    {
        private DataGridView doctorsGridView = null!;
        private TextBox searchTextBox = null!;
        private Label titleLabel = null!;
        private Label totalLabel = null!;

        private Button searchButton = null!;
        private Button refreshButton = null!;
        private Button editButton = null!;
        private Button deleteButton = null!;
        private Button closeButton = null!;

        private readonly BindingSource doctorBindingSource;

        public DoctorListForm()
        {
            doctorBindingSource = new BindingSource();

            InitializeComponent();
            LoadDoctors();
        }

        private void InitializeComponent()
        {
            Text = "Doctor Records";
            Size = new Size(1150, 680);
            MinimumSize = new Size(900, 550);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10F);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100,
                BackColor = Color.White
            };

            titleLabel = new Label
            {
                Text = "Doctor Records",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 48, 68),
                AutoSize = true,
                Location = new Point(25, 18)
            };

            totalLabel = new Label
            {
                Text = "Total Doctors: 0",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 115, 175),
                AutoSize = true,
                Location = new Point(850, 35),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            header.Controls.Add(titleLabel);
            header.Controls.Add(totalLabel);

            Panel searchPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 85,
                BackColor = Color.FromArgb(245, 247, 250)
            };

            Label searchLabel = new Label
            {
                Text = "Search by doctor ID, name, specialization or phone",
                Location = new Point(25, 8),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            searchTextBox = new TextBox
            {
                Location = new Point(25, 35),
                Size = new Size(390, 30),
                Font = new Font("Segoe UI", 10F),
                PlaceholderText = "Enter search information..."
            };

            searchTextBox.TextChanged +=
                (sender, e) => ApplySearch();

            searchButton = CreateButton(
                "Search",
                Color.FromArgb(35, 115, 180));

            searchButton.Location = new Point(430, 33);
            searchButton.Click += (sender, e) => ApplySearch();

            refreshButton = CreateButton(
                "Refresh",
                Color.FromArgb(85, 100, 120));

            refreshButton.Location = new Point(545, 33);
            refreshButton.Click += RefreshButton_Click;

            searchPanel.Controls.Add(searchLabel);
            searchPanel.Controls.Add(searchTextBox);
            searchPanel.Controls.Add(searchButton);
            searchPanel.Controls.Add(refreshButton);

            doctorsGridView = new DataGridView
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
                GridColor = Color.FromArgb(225, 230, 235)
            };

            doctorsGridView.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(35, 55, 80);

            doctorsGridView.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            doctorsGridView.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);

            doctorsGridView.ColumnHeadersHeight = 42;
            doctorsGridView.RowTemplate.Height = 38;

            doctorsGridView.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(210, 230, 248);

            doctorsGridView.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(30, 45, 60);

            doctorsGridView.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(247, 249, 252);

            ConfigureColumns();

            doctorsGridView.CellDoubleClick +=
                DoctorsGridView_CellDoubleClick;

            Panel footer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 75,
                BackColor = Color.White
            };

            editButton = CreateButton(
                "Edit Doctor",
                Color.FromArgb(30, 135, 105));

            editButton.Size = new Size(135, 40);
            editButton.Location = new Point(25, 17);
            editButton.Click += EditButton_Click;

            deleteButton = CreateButton(
                "Delete Doctor",
                Color.FromArgb(190, 65, 65));

            deleteButton.Size = new Size(135, 40);
            deleteButton.Location = new Point(175, 17);
            deleteButton.Click += DeleteButton_Click;

            closeButton = CreateButton(
                "Close",
                Color.FromArgb(90, 100, 115));

            closeButton.Size = new Size(110, 40);
            closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            closeButton.Location = new Point(1000, 17);
            closeButton.Click += (sender, e) => Close();

            footer.Controls.Add(editButton);
            footer.Controls.Add(deleteButton);
            footer.Controls.Add(closeButton);

            Controls.Add(doctorsGridView);
            Controls.Add(footer);
            Controls.Add(searchPanel);
            Controls.Add(header);

            Resize += DoctorListForm_Resize;
        }

        private void ConfigureColumns()
        {
            AddColumn("DoctorId", "Doctor ID", 75);
            AddColumn("FullName", "Full Name", 150);
            AddColumn("Gender", "Gender", 65);
            AddColumn("Specialization", "Specialization", 120);
            AddColumn("Department", "Department", 110);
            AddColumn("Phone", "Phone", 105);
            AddColumn("Email", "Email", 145);
            AddColumn("Status", "Status", 80);
            AddColumn("JoiningDate", "Joining Date", 95);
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

            if (propertyName == "JoiningDate")
            {
                column.DefaultCellStyle.Format = "dd MMM yyyy";
            }

            doctorsGridView.Columns.Add(column);
        }

        private Button CreateButton(string text, Color color)
        {
            return new Button
            {
                Text = text,
                Size = new Size(100, 36),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void LoadDoctors()
        {
            doctorBindingSource.DataSource = DoctorForm.Doctors;
            doctorsGridView.DataSource = doctorBindingSource;

            UpdateTotal();
        }

        private void UpdateTotal()
        {
            totalLabel.Text =
                $"Total Doctors: {DoctorForm.Doctors.Count}";
        }

        private void ApplySearch()
        {
            string value = searchTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(value))
            {
                doctorBindingSource.DataSource = DoctorForm.Doctors;
                doctorBindingSource.ResetBindings(false);
                UpdateTotal();
                return;
            }

            var filtered = DoctorForm.Doctors
                .Where(doctor =>
                    doctor.DoctorId.ToString().Contains(
                        value,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    doctor.FullName.Contains(
                        value,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    doctor.Specialization.Contains(
                        value,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    doctor.Department.Contains(
                        value,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    doctor.Phone.Contains(
                        value,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            doctorBindingSource.DataSource =
                new BindingList<DoctorForm.DoctorRecord>(filtered);

            doctorBindingSource.ResetBindings(false);
        }

        private void RefreshButton_Click(
            object? sender,
            EventArgs e)
        {
            searchTextBox.Clear();
            LoadDoctors();

            MessageBox.Show(
                "Doctor records refreshed successfully.",
                "Refresh",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private DoctorForm.DoctorRecord? GetSelectedDoctor()
        {
            return doctorsGridView.CurrentRow?.DataBoundItem
                as DoctorForm.DoctorRecord;
        }

        private void EditButton_Click(
            object? sender,
            EventArgs e)
        {
            DoctorForm.DoctorRecord? doctor = GetSelectedDoctor();

            if (doctor == null)
            {
                MessageBox.Show(
                    "Please select a doctor to edit.",
                    "Selection Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            using EditDoctorForm form = new EditDoctorForm(doctor);

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                ApplySearch();
                UpdateTotal();
            }
        }

        private void DeleteButton_Click(
            object? sender,
            EventArgs e)
        {
            DoctorForm.DoctorRecord? doctor = GetSelectedDoctor();

            if (doctor == null)
            {
                MessageBox.Show(
                    "Please select a doctor to delete.",
                    "Selection Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                $"Delete doctor {doctor.FullName} " +
                $"(ID: {doctor.DoctorId})?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            DoctorForm.Doctors.Remove(doctor);

            ApplySearch();
            UpdateTotal();

            MessageBox.Show(
                "Doctor record deleted successfully.",
                "Deletion Complete",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void DoctorsGridView_CellDoubleClick(
            object? sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                EditButton_Click(sender, EventArgs.Empty);
            }
        }

        private void DoctorListForm_Resize(
            object? sender,
            EventArgs e)
        {
            if (closeButton != null)
            {
                closeButton.Location = new Point(
                    Math.Max(700, ClientSize.Width - 145),
                    17);
            }

            if (totalLabel != null)
            {
                totalLabel.Location = new Point(
                    Math.Max(600, ClientSize.Width - 270),
                    35);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                doctorBindingSource.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
