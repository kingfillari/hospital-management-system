
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Admissions
{
    public class AdmissionForm : Form
    {
        public static BindingList<AdmissionRecord> Admissions { get; } =
            new BindingList<AdmissionRecord>();

        private Label totalLabel = new Label();
        private Label admittedLabel = new Label();
        private Label dischargedLabel = new Label();
        private Label pendingLabel = new Label();

        public AdmissionForm()
        {
            InitializeInterface();
            UpdateStatistics();
        }

        private void InitializeInterface()
        {
            Text = "Hospital Admission Management";
            Size = new Size(950, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label heading = new Label
            {
                Text = "Patient Admission Management",
                Location = new Point(30, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 21, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 80)
            };

            Label subtitle = new Label
            {
                Text = "Register hospital admissions and manage patient stays.",
                Location = new Point(33, 72),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            Controls.Add(heading);
            Controls.Add(subtitle);

            CreateStatisticCard("Total Admissions", totalLabel, 30, 130);
            CreateStatisticCard("Currently Admitted", admittedLabel, 250, 130);
            CreateStatisticCard("Discharged", dischargedLabel, 470, 130);
            CreateStatisticCard("Pending", pendingLabel, 690, 130);

            Button addButton = CreateButton(
                "Register Admission", 30, 340,
                Color.FromArgb(30, 120, 190));

            Button listButton = CreateButton(
                "View Admissions", 250, 340,
                Color.FromArgb(40, 150, 110));

            Button refreshButton = CreateButton(
                "Refresh Statistics", 470, 340,
                Color.FromArgb(100, 110, 130));

            Button closeButton = CreateButton(
                "Close", 690, 340,
                Color.FromArgb(180, 70, 70));

            addButton.Click += (sender, e) =>
            {
                using (AddAdmissionForm form = new AddAdmissionForm())
                {
                    form.ShowDialog(this);
                }

                UpdateStatistics();
            };

            listButton.Click += (sender, e) =>
            {
                using (AdmissionListForm form = new AdmissionListForm())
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
            totalLabel.Text = Admissions.Count.ToString();

            admittedLabel.Text = Admissions.Count(
                a => a.Status == "Admitted").ToString();

            dischargedLabel.Text = Admissions.Count(
                a => a.Status == "Discharged").ToString();

            pendingLabel.Text = Admissions.Count(
                a => a.Status == "Pending").ToString();
        }

        public static string GenerateAdmissionId()
        {
            int nextNumber = Admissions.Count + 1001;
            string id = "ADM-" + nextNumber;

            while (Admissions.Any(a => a.AdmissionId == id))
            {
                nextNumber++;
                id = "ADM-" + nextNumber;
            }

            return id;
        }

        public class AdmissionRecord
        {
            public string AdmissionId { get; set; } = "";
            public string PatientName { get; set; } = "";
            public string Department { get; set; } = "";
            public string BedNumber { get; set; } = "";
            public DateTime AdmissionDate { get; set; }
            public DateTime? DischargeDate { get; set; }
            public string Reason { get; set; } = "";
            public string Status { get; set; } = "Admitted";
            public DateTime CreatedDate { get; set; } = DateTime.Now;
        }
    }
}
