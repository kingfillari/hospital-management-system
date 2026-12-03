
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HospitalManagementSystem.Forms.Billing;

namespace HospitalManagementSystem.Forms.Reports
{
    public class PaymentReportForm : Form
    {
        private DataGridView reportGrid = new DataGridView();
        private TextBox searchText = new TextBox();
        private ComboBox methodCombo = new ComboBox();
        private Label countLabel = new Label();
        private Label revenueLabel = new Label();

        public PaymentReportForm()
        {
            InitializeInterface();
            LoadReport();
        }

        private void InitializeInterface()
        {
            Text = "Payment Report";
            Size = new Size(1100, 680);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            Label heading = new Label
            {
                Text = "Hospital Payment Report",
                Location = new Point(25, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };
            Controls.Add(heading);

            searchText = new TextBox
            {
                Location = new Point(25, 80),
                Size = new Size(350, 35),
                PlaceholderText = "Search payment ID, patient or invoice..."
            };
            searchText.TextChanged += (s, e) => LoadReport();
            Controls.Add(searchText);

            methodCombo = new ComboBox
            {
                Location = new Point(390, 80),
                Size = new Size(180, 35),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            methodCombo.Items.AddRange(new object[]
            {
                "All", "Cash", "Bank Transfer", "Card"
            });
            methodCombo.SelectedIndex = 0;
            methodCombo.SelectedIndexChanged +=
                (s, e) => LoadReport();
            Controls.Add(methodCombo);

            countLabel = new Label
            {
                Location = new Point(600, 87),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            Controls.Add(countLabel);

            revenueLabel = new Label
            {
                Location = new Point(25, 125),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 130, 90)
            };
            Controls.Add(revenueLabel);

            reportGrid = new DataGridView
            {
                Location = new Point(25, 165),
                Size = new Size(1030, 350),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            Controls.Add(reportGrid);

            Button refreshButton = CreateButton("Refresh", 25, 545);
            Button exportButton = CreateButton("Export CSV", 190, 545);
            Button closeButton = CreateButton("Close", 355, 545);

            refreshButton.Click += (s, e) => LoadReport();
            exportButton.Click += (s, e) => ExportReport();
            closeButton.Click += (s, e) => Close();
        }

        private Button CreateButton(string text, int x, int y)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(150, 42),
                BackColor = Color.FromArgb(35, 105, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Controls.Add(button);
            return button;
        }

        private void LoadReport()
        {
            string search = searchText.Text.Trim().ToLower();
            string method = methodCombo.Text;

            var payments = PaymentForm.Payments
                .Where(p =>
                    (method == "All" || p.Method == method) &&
                    (p.PaymentId.ToLower().Contains(search) ||
                     p.InvoiceId.ToLower().Contains(search) ||
                     p.PatientName.ToLower().Contains(search) ||
                     p.Reference.ToLower().Contains(search)))
                .Select(p => new
                {
                    p.PaymentId,
                    p.InvoiceId,
                    p.PatientName,
                    Amount = p.Amount.ToString("N2"),
                    p.Method,
                    p.Reference,
                    PaymentDate = p.PaymentDate.ToShortDateString()
                })
                .ToList();

            reportGrid.DataSource = null;
            reportGrid.DataSource = payments;

            countLabel.Text = "Matching payments: " + payments.Count;

            decimal totalRevenue = payments.Sum(p =>
                decimal.Parse(p.Amount));

            revenueLabel.Text =
                "Revenue in current filter: " +
                totalRevenue.ToString("N2") + " ETB";
        }

        private void ExportReport()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = "PaymentReport.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder csv = new StringBuilder();

                csv.AppendLine(
                    "Payment ID,Invoice ID,Patient,Amount,Method,Reference,Payment Date");

                foreach (PaymentForm.PaymentRecord p
                         in PaymentForm.Payments)
                {
                    string[] values =
                    {
                        p.PaymentId,
                        p.InvoiceId,
                        p.PatientName,
                        p.Amount.ToString("0.00"),
                        p.Method,
                        p.Reference,
                        p.PaymentDate.ToShortDateString()
                    };

                    csv.AppendLine(string.Join(",",
                        values.Select(EscapeCsv)));
                }

                File.WriteAllText(dialog.FileName, csv.ToString(),
                    Encoding.UTF8);

                MessageBox.Show(
                    "Payment report exported successfully.",
                    "Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private string EscapeCsv(string value)
        {
            return "\"" + (value ?? "").Replace("\"", "\"\"") + "\"";
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadReport();
        }
    }
}
