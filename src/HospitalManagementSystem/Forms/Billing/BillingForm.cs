
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Billing
{
    public class BillingForm : Form
    {
        public static BindingList<InvoiceRecord> Invoices { get; } =
            new BindingList<InvoiceRecord>();

        private Label totalLabel = new Label();
        private Label paidLabel = new Label();
        private Label unpaidLabel = new Label();
        private Label revenueLabel = new Label();

        public BillingForm()
        {
            InitializeInterface();
            UpdateStatistics();
        }

        private void InitializeInterface()
        {
            Text = "Hospital Billing Management";
            Size = new Size(950, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label heading = new Label
            {
                Text = "Billing Management",
                Location = new Point(30, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 55, 80)
            };

            Label subtitle = new Label
            {
                Text = "Create invoices and manage patient payments.",
                Location = new Point(33, 72),
                AutoSize = true,
                ForeColor = Color.Gray
            };

            Controls.Add(heading);
            Controls.Add(subtitle);

            CreateCard("Total Invoices", totalLabel, 30, 130);
            CreateCard("Paid Invoices", paidLabel, 250, 130);
            CreateCard("Unpaid Invoices", unpaidLabel, 470, 130);
            CreateCard("Total Revenue", revenueLabel, 690, 130);

            Button invoiceButton = CreateButton(
                "Create Invoice", 30, 350,
                Color.FromArgb(30, 120, 190));

            Button paymentButton = CreateButton(
                "Record Payment", 250, 350,
                Color.FromArgb(40, 150, 110));

            Button listButton = CreateButton(
                "View Invoices", 470, 350,
                Color.FromArgb(100, 110, 130));

            Button refreshButton = CreateButton(
                "Refresh", 690, 350,
                Color.FromArgb(180, 100, 50));

            invoiceButton.Click += (s, e) =>
            {
                using (InvoiceForm form = new InvoiceForm())
                    form.ShowDialog(this);

                UpdateStatistics();
            };

            paymentButton.Click += (s, e) =>
            {
                using (PaymentForm form = new PaymentForm())
                    form.ShowDialog(this);

                UpdateStatistics();
            };

            listButton.Click += (s, e) =>
            {
                using (InvoiceForm form = new InvoiceForm())
                    form.ShowDialog(this);

                UpdateStatistics();
            };

            refreshButton.Click += (s, e) => UpdateStatistics();
        }

        private void CreateCard(string title, Label value, int x, int y)
        {
            Panel panel = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(200, 155),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label titleLabel = new Label
            {
                Text = title,
                Location = new Point(12, 20),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            value.Text = "0";
            value.Location = new Point(12, 70);
            value.AutoSize = true;
            value.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            value.ForeColor = Color.FromArgb(35, 75, 120);

            panel.Controls.Add(titleLabel);
            panel.Controls.Add(value);
            Controls.Add(panel);
        }

        private Button CreateButton(string text, int x, int y, Color color)
        {
            Button button = new Button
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

            Controls.Add(button);
            return button;
        }

        private void UpdateStatistics()
        {
            totalLabel.Text = Invoices.Count.ToString();

            paidLabel.Text = Invoices.Count(
                i => i.Status == "Paid").ToString();

            unpaidLabel.Text = Invoices.Count(
                i => i.Status != "Paid").ToString();

            decimal revenue = Invoices.Sum(i => i.AmountPaid);
            revenueLabel.Text = revenue.ToString("N2") + " ETB";
        }

        public static string GenerateInvoiceId()
        {
            int number = Invoices.Count + 1001;
            string id = "INV-" + number;

            while (Invoices.Any(i => i.InvoiceId == id))
            {
                number++;
                id = "INV-" + number;
            }

            return id;
        }

        public class InvoiceRecord
        {
            public string InvoiceId { get; set; } = "";
            public string PatientName { get; set; } = "";
            public string Description { get; set; } = "";
            public decimal TotalAmount { get; set; }
            public decimal AmountPaid { get; set; }
            public decimal Balance =>
                Math.Max(0, TotalAmount - AmountPaid);
            public string Status { get; set; } = "Unpaid";
            public DateTime InvoiceDate { get; set; } = DateTime.Today;
            public DateTime? DueDate { get; set; }
        }
    }
}
