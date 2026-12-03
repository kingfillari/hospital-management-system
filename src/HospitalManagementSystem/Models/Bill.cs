
using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Bill
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string InvoiceNumber { get; set; } = string.Empty;

        public int PatientId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public int? AdmissionId { get; set; }

        public string Description { get; set; } = string.Empty;

        public decimal SubTotal { get; set; }

        public decimal Discount { get; set; }

        public decimal Tax { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal AmountPaid { get; set; }

        public decimal Balance => Math.Max(0, TotalAmount - AmountPaid);

        public string Status { get; set; } = "Unpaid";

        public DateTime InvoiceDate { get; set; } = DateTime.Today;

        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(30);

        public DateTime? PaidDate { get; set; }

        public string? Notes { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public Bill()
        {
        }

        public Bill(string invoiceNumber, int patientId,
            string patientName, decimal subTotal)
        {
            InvoiceNumber = invoiceNumber;
            PatientId = patientId;
            PatientName = patientName;
            SubTotal = subTotal;
            TotalAmount = subTotal;
            AmountPaid = 0;
            Status = "Unpaid";
            InvoiceDate = DateTime.Today;
            DueDate = DateTime.Today.AddDays(30);
            CreatedAt = DateTime.Now;
        }

        public bool IsPaid()
        {
            return Balance == 0 && TotalAmount > 0;
        }

        public bool IsOverdue()
        {
            return Balance > 0 && DueDate.Date < DateTime.Today;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(InvoiceNumber) &&
                   PatientId > 0 &&
                   SubTotal >= 0 &&
                   Discount >= 0 &&
                   Tax >= 0 &&
                   AmountPaid >= 0 &&
                   AmountPaid <= TotalAmount &&
                   TotalAmount >= 0;
        }

        public void CalculateTotal()
        {
            if (Discount < 0 || Tax < 0 || SubTotal < 0)
                throw new ArgumentException(
                    "Invoice amounts cannot be negative.");

            TotalAmount = Math.Max(0, SubTotal - Discount + Tax);

            if (AmountPaid > TotalAmount)
                throw new InvalidOperationException(
                    "Existing payments exceed the new invoice total.");

            UpdateStatus();
            UpdatedAt = DateTime.Now;
        }

        public void ApplyPayment(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException(
                    "Payment must be greater than zero.");

            if (amount > Balance)
                throw new InvalidOperationException(
                    "Payment cannot exceed the invoice balance.");

            AmountPaid += amount;
            UpdateStatus();
            UpdatedAt = DateTime.Now;

            if (Balance == 0)
                PaidDate = DateTime.Now;
        }

        public void UpdateStatus()
        {
            if (AmountPaid <= 0)
                Status = "Unpaid";
            else if (AmountPaid < TotalAmount)
                Status = "Partially Paid";
            else
                Status = "Paid";
        }

        public void UpdateDueDate(DateTime dueDate)
        {
            if (dueDate.Date < InvoiceDate.Date)
                throw new ArgumentException(
                    "Due date cannot be earlier than invoice date.");

            DueDate = dueDate.Date;
            UpdatedAt = DateTime.Now;
        }

        public string GetBalanceDescription()
        {
            return Balance.ToString("N2") + " ETB remaining";
        }

        public override string ToString()
        {
            return $"{InvoiceNumber} - {PatientName} - {TotalAmount:N2} ETB";
        }
    }
}
