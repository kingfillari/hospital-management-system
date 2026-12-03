
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HospitalManagementSystem.Forms.Patients;

namespace HospitalManagementSystem.Forms.Billing
{
    public class InvoiceForm : Form
    {
        private DataGridView invoiceGrid = new DataGridView();
        private TextBox searchText = new TextBox();

        public InvoiceForm()
        {
            InitializeInterface();
            LoadInvoices();
        }

        private void InitializeInterface()
        {
            Text = "Hospital Invoice Management";
            Size = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;

            Label heading = new Label
            {
                Text = "Invoice Management",
                Location = new Point(25, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };
            Controls.Add(heading);

            searchText = new TextBox
            {
                Location = new Point(25, 80),
                Size = new Size(400, 35),
                PlaceholderText = "Search invoice ID or patient..."
            };
            searchText.TextChanged += (s, e) => LoadInvoices();
            Controls.Add(searchText);

            invoiceGrid = new DataGridView
            {
                Location = new Point(25, 135),
                Size = new Size(1030, 390),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White
            };
            Controls.Add(invoiceGrid);

            Button createButton = CreateButton("Create Invoice", 25, 550);
            Button detailsButton = CreateButton("View Details", 190, 550);
            Button deleteButton = CreateButton("Delete Invoice", 355, 550);
            Button refreshButton = CreateButton("Refresh", 520, 550);
            Button closeButton = CreateButton("Close", 685, 550);

            createButton.Click += (s, e) => CreateInvoice();
            detailsButton.Click += (s, e) => ShowInvoiceDetails();
            deleteButton.Click += (s, e) => DeleteInvoice();
            refreshButton.Click += (s, e) => LoadInvoices();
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

        private void LoadInvoices()
        {
            string search = searchText.Text.Trim().ToLower();

            var records = BillingForm.Invoices
                .Where(i =>
                    i.InvoiceId.ToLower().Contains(search) ||
                    i.PatientName.ToLower().Contains(search))
                .Select(i => new
                {
                    i.InvoiceId,
                    i.PatientName,
                    i.Description,
                    Total = i.TotalAmount.ToString("N2"),
                    Paid = i.AmountPaid.ToString("N2"),
                    Balance = i.Balance.ToString("N2"),
                    i.Status,
                    Date = i.InvoiceDate.ToShortDateString()
                })
                .ToList();

            invoiceGrid.DataSource = null;
            invoiceGrid.DataSource = records;
        }

        private BillingForm.InvoiceRecord? GetSelectedInvoice()
        {
            if (invoiceGrid.SelectedRows.Count == 0)
                return null;

            string? id = invoiceGrid.SelectedRows[0]
                .Cells["InvoiceId"].Value?.ToString();

            if (id == null)
                return null;

            return BillingForm.Invoices.FirstOrDefault(
                i => i.InvoiceId == id);
        }

        private void CreateInvoice()
        {
            using (Form form = new Form())
            {
                form.Text = "Create New Invoice";
                form.Size = new Size(450, 430);
                form.StartPosition = FormStartPosition.CenterParent;

                ComboBox patientCombo = new ComboBox
                {
                    Location = new Point(25, 65),
                    Width = 370,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };

                foreach (PatientForm.PatientRecord patient in PatientForm.Patients)
                    patientCombo.Items.Add(patient.FullName);

                TextBox description = new TextBox
                {
                    Location = new Point(25, 145),
                    Width = 370,
                    PlaceholderText = "Service or treatment description"
                };

                TextBox amount = new TextBox
                {
                    Location = new Point(25, 225),
                    Width = 370,
                    PlaceholderText = "Total amount in ETB"
                };

                DateTimePicker dueDate = new DateTimePicker
                {
                    Location = new Point(25, 285),
                    Width = 370,
                    Format = DateTimePickerFormat.Short,
                    MinDate = DateTime.Today
                };

                form.Controls.Add(new Label
                {
                    Text = "Patient",
                    Location = new Point(25, 35),
                    AutoSize = true
                });
                form.Controls.Add(patientCombo);

                form.Controls.Add(new Label
                {
                    Text = "Description",
                    Location = new Point(25, 115),
                    AutoSize = true
                });
                form.Controls.Add(description);

                form.Controls.Add(new Label
                {
                    Text = "Amount",
                    Location = new Point(25, 195),
                    AutoSize = true
                });
                form.Controls.Add(amount);

                form.Controls.Add(new Label
                {
                    Text = "Due Date",
                    Location = new Point(25, 255),
                    AutoSize = true
                });
                form.Controls.Add(dueDate);

                Button save = new Button
                {
                    Text = "Save Invoice",
                    Location = new Point(25, 335),
                    Size = new Size(170, 35)
                };
                form.Controls.Add(save);

                save.Click += (s, e) =>
                {
                    if (patientCombo.SelectedIndex < 0 ||
                        string.IsNullOrWhiteSpace(description.Text) ||
                        !decimal.TryParse(amount.Text, out decimal total) ||
                        total <= 0)
                    {
                        MessageBox.Show(
                            "Select a patient, enter a description, and enter a valid amount.");
                        return;
                    }

                    BillingForm.InvoiceRecord invoice =
                        new BillingForm.InvoiceRecord
                        {
                            InvoiceId = BillingForm.GenerateInvoiceId(),
                            PatientName = patientCombo.Text,
                            Description = description.Text.Trim(),
                            TotalAmount = total,
                            AmountPaid = 0,
                            Status = "Unpaid",
                            InvoiceDate = DateTime.Today,
                            DueDate = dueDate.Value.Date
                        };

                    BillingForm.Invoices.Add(invoice);
                    MessageBox.Show("Invoice created: " + invoice.InvoiceId);
                    form.DialogResult = DialogResult.OK;
                    form.Close();
                };

                if (PatientForm.Patients.Count == 0)
                {
                    MessageBox.Show("Register a patient before creating an invoice.");
                    return;
                }

                form.ShowDialog(this);
            }

            LoadInvoices();
        }

        private void ShowInvoiceDetails()
        {
            BillingForm.InvoiceRecord? invoice = GetSelectedInvoice();

            if (invoice == null)
            {
                MessageBox.Show("Select an invoice first.");
                return;
            }

            string details =
                "Invoice: " + invoice.InvoiceId + "\n" +
                "Patient: " + invoice.PatientName + "\n" +
                "Description: " + invoice.Description + "\n" +
                "Total: " + invoice.TotalAmount.ToString("N2") + " ETB\n" +
                "Paid: " + invoice.AmountPaid.ToString("N2") + " ETB\n" +
                "Balance: " + invoice.Balance.ToString("N2") + " ETB\n" +
                "Status: " + invoice.Status;

            MessageBox.Show(details, "Invoice Details",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DeleteInvoice()
        {
            BillingForm.InvoiceRecord? invoice = GetSelectedInvoice();

            if (invoice == null)
            {
                MessageBox.Show("Select an invoice first.");
                return;
            }

            if (PaymentForm.Payments.Any(p => p.InvoiceId == invoice.InvoiceId))
            {
                MessageBox.Show(
                    "This invoice has payment records and cannot be deleted.");
                return;
            }

            if (MessageBox.Show("Delete this invoice?",
                "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                BillingForm.Invoices.Remove(invoice);
                LoadInvoices();
            }
        }
    }
}
