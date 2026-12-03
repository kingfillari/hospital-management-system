
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Appointments
{
    public class AppointmentForm : Form
    {
        public static BindingList<AppointmentRecord> Appointments { get; } =
            new BindingList<AppointmentRecord>();

        private Label totalLabel = new Label();
        private Label scheduledLabel = new Label();
        private Label completedLabel = new Label();
        private Label cancelledLabel = new Label();

        public AppointmentForm()
        {
            InitializeInterface();
            UpdateStatistics();
        }

        private void InitializeInterface()
        {
            Text = "Appointment Management";
            Size = new Size(950, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label heading = new Label
            {
                Text = "Appointment Management",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 80),
                Location = new Point(30, 25),
                AutoSize = true
            };

            Label subtitle = new Label
            {
                Text = "Schedule and manage hospital appointments.",
                Location = new Point(33, 72),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            Controls.Add(heading);
            Controls.Add(subtitle);

            CreateStatisticCard("Total Appointments", totalLabel, 30, 125);
            CreateStatisticCard("Scheduled", scheduledLabel, 250, 125);
            CreateStatisticCard("Completed", completedLabel, 470, 125);
            CreateStatisticCard("Cancelled", cancelledLabel, 690, 125);

            Button addButton = CreateButton(
                "Add Appointment", 30, 330,
                Color.FromArgb(30, 120, 190));

            Button listButton = CreateButton(
                "View Appointments", 250, 330,
                Color.FromArgb(40, 150, 110));

            Button refreshButton = CreateButton(
                "Refresh Statistics", 470, 330,
                Color.FromArgb(100, 110, 130));

            Button closeButton = CreateButton(
                "Close", 690, 330,
                Color.FromArgb(180, 70, 70));

            addButton.Click += (sender, e) =>
            {
                using (AddAppointmentForm form = new AddAppointmentForm())
                {
                    form.ShowDialog(this);
                }

                UpdateStatistics();
            };

            listButton.Click += (sender, e) =>
            {
                using (AppointmentListForm form = new AppointmentListForm())
                {
                    form.ShowDialog(this);
                }

                UpdateStatistics();
            };

            refreshButton.Click += (sender, e) => UpdateStatistics();
            closeButton.Click += (sender, e) => Close();
        }

        private void CreateStatisticCard(
            string title, Label valueLabel, int x, int y)
        {
            Panel card = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(200, 145),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(15, 20),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            valueLabel.Text = "0";
            valueLabel.Location = new Point(15, 65);
            valueLabel.AutoSize = true;
            valueLabel.Font = new Font("Segoe UI", 25, FontStyle.Bold);
            valueLabel.ForeColor = Color.FromArgb(35, 75, 120);

            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);
            Controls.Add(card);
        }

        private Button CreateButton(string text, int x, int y, Color color)
        {
            return new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(200, 55),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
        }

        private void UpdateStatistics()
        {
            totalLabel.Text = Appointments.Count.ToString();

            scheduledLabel.Text = Appointments.Count(
                a => a.Status == "Scheduled").ToString();

            completedLabel.Text = Appointments.Count(
                a => a.Status == "Completed").ToString();

            cancelledLabel.Text = Appointments.Count(
                a => a.Status == "Cancelled").ToString();
        }

        public static string GenerateAppointmentId()
        {
            int nextNumber = Appointments.Count + 1001;
            string id = "APT-" + nextNumber;

            while (Appointments.Any(a => a.AppointmentId == id))
            {
                nextNumber++;
                id = "APT-" + nextNumber;
            }

            return id;
        }

        public class AppointmentRecord
        {
            public string AppointmentId { get; set; } = "";
            public string PatientName { get; set; } = "";
            public string DoctorName { get; set; } = "";
            public string Department { get; set; } = "";
            public DateTime AppointmentDate { get; set; }
            public string AppointmentTime { get; set; } = "";
            public string Reason { get; set; } = "";
            public string Status { get; set; } = "Scheduled";
            public DateTime CreatedDate { get; set; } = DateTime.Now;
        }
    }
}
