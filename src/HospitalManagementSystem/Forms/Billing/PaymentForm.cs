
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HospitalManagementSystem.Forms.Billing
{
    public class PaymentForm : Form
    {
        private ComboBox invoiceCombo = new ComboBox();
        private Label patientLabel = new Label();
        private Label balanceLabel = new Label();
        private TextBox amountText = new TextBox();
        private ComboBox methodCombo = new ComboBox();
        private TextBox referenceText = new TextBox();
        private DateTimePicker paymentDate = new DateTimePicker();

        public PaymentForm()
        {
            InitializeInterface();
            LoadInvoices();
        }

        private void InitializeInterface()
        {
            Text = "Record Patient Payment";
            Size = new Size(650, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 10);

            Label heading = new Label
            {
                Text = "Record Payment",
                Location = new Point(30, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 21, FontStyle.Bold)
            };

            Controls.Add(heading);

            AddLabel("Select Invoice", 35, 90);
            invoiceCombo = AddCombo(35, 120, 550);
            invoiceCombo.SelectedIndexChanged +=
                (s, e) => UpdateInvoiceInformation();

            AddLabel("Patient", 35, 170);
            patientLabel = AddValueLabel(35, 200);

            AddLabel("Outstanding Balance", 35, 245);
            balanceLabel = AddValueLabel(35, 275);

            AddLabel("Payment Amount (ETB)", 35, 320);
            amountText = new TextBox
            {
                Location = new Point(35, 350),
                Size = new Size(550, 35),
                PlaceholderText = "Enter payment amount"
            };
            Controls.Add(amountText);

            AddLabel("Payment Method", 35, 400);
            methodCombo = AddCombo(35, 430, 550);
            methodCombo.Items.AddRange(new object[]
            {
                "Cash", "Bank Transfer", "Card"
            });
            methodCombo.SelectedIndex = 0;

            AddLabel("Transaction Reference (optional)", 35, 480);
            referenceText = new TextBox
            {
                Location = new Point(35, 510),
                Size = new Size(550, 35)
            };
            Controls.Add(referenceText);

            paymentDate = new DateTimePicker
            {
                Location = new Point(35, 555),
                Size = new Size(250, 30),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today
            };
            Controls.Add(paymentDate);

            Button saveButton = CreateButton(
                "Save Payment", 35, 595,
                Color.FromArgb(30, 120, 190));

            Button closeButton = CreateButton(
                "Close", 350, 595,
                Color.FromArgb(180, 70, 70));

            saveButton.Click += (s, e) => SavePayment();
            closeButton.Click += (s, e) => Close();
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
        }

        private Label AddValueLabel(int x, int y)
        {
            Label label = new Label
            {
                Text = "-",
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 75, 120)
            };

            Controls.Add(label);
            return label;
        }

        private ComboBox AddCombo(int x, int y, int width)
        {
            ComboBox combo = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 35),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            Controls.Add(combo);
            return combo;
        }

        private Button CreateButton(string text, int x, int y, Color color)
        {
            Button button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(235, 40),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Controls.Add(button);
            return button;
        }

        private void LoadInvoices()
        {
            invoiceCombo.Items.Clear();

            foreach (BillingForm.InvoiceRecord invoice
                     in BillingForm.Invoices)
            {
                if (invoice.Balance > 0)
                {
                    invoiceCombo.Items.Add(
                        invoice.InvoiceId + " - " +
                        invoice.PatientName + " - " +
                        invoice.Balance.ToString("N2") + " ETB");
                }
            }

            if (invoiceCombo.Items.Count > 0)
                invoiceCombo.SelectedIndex = 0;
            else
                UpdateInvoiceInformation();
        }

        private BillingForm.InvoiceRecord? GetSelectedInvoice()
        {
            if (invoiceCombo.SelectedIndex < 0)
                return null;

            string selectedId = BillingForm.Invoices
                .Where(i => i.Balance > 0)
                .ElementAt(invoiceCombo.SelectedIndex).InvoiceId;

            return BillingForm.Invoices.FirstOrDefault(
                i => i.InvoiceId == selectedId);
        }

        private void UpdateInvoiceInformation()
        {
            BillingForm.InvoiceRecord? invoice = GetSelectedInvoice();

            if (invoice == null)
            {
                patientLabel.Text = "No unpaid invoice selected";
                balanceLabel.Text = "0.00 ETB";
                return;
            }

            patientLabel.Text = invoice.PatientName;
            balanceLabel.Text = invoice.Balance.ToString("N2") + " ETB";
        }

        private void SavePayment()
        {
            BillingForm.InvoiceRecord? invoice = GetSelectedInvoice();

            if (invoice == null)
            {
                MessageBox.Show("Select an invoice with an outstanding balance.");
                return;
            }

            if (!decimal.TryParse(amountText.Text.Trim(), out decimal amount) ||
                amount <= 0)
            {
                MessageBox.Show("Enter a valid payment amount greater than zero.");
                amountText.Focus();
                return;
            }

            if (amount > invoice.Balance)
            {
                MessageBox.Show(
                    "Payment cannot exceed the outstanding balance of " +
                    invoice.Balance.ToString("N2") + " ETB.");
                return;
            }

            if (methodCombo.SelectedIndex < 0)
            {
                MessageBox.Show("Select a payment method.");
                return;
            }

            invoice.AmountPaid += amount;

            invoice.Status = invoice.Balance == 0
                ? "Paid"
                : "Partially Paid";

            PaymentRecord payment = new PaymentRecord
            {
                PaymentId = GeneratePaymentId(),
                InvoiceId = invoice.InvoiceId,
                PatientName = invoice.PatientName,
                Amount = amount,
                Method = methodCombo.Text,
                Reference = referenceText.Text.Trim(),
                PaymentDate = paymentDate.Value.Date
            };

            Payments.Add(payment);

            MessageBox.Show(
                "Payment recorded successfully.\nPayment ID: " +
                payment.PaymentId,
                "Payment Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        public static System.ComponentModel.BindingList<PaymentRecord>
            Payments { get; } =
            new System.ComponentModel.BindingList<PaymentRecord>();

        public static string GeneratePaymentId()
        {
            int number = Payments.Count + 1001;
            string id = "PAY-" + number;

            while (Payments.Any(p => p.PaymentId == id))
            {
                number++;
                id = "PAY-" + number;
            }

            return id;
        }

        public class PaymentRecord
        {
            public string PaymentId { get; set; } = "";
            public string InvoiceId { get; set; } = "";
            public string PatientName { get; set; } = "";
            public decimal Amount { get; set; }
            public string Method { get; set; } = "";
            public string Reference { get; set; } = "";
            public DateTime PaymentDate { get; set; }
        }
    }
}
