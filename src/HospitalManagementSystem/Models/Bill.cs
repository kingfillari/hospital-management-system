
using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Bill
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 1)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int PatientId { get; set; }

        [Required]
        [StringLength(150, MinimumLength = 2)]
        public string PatientName { get; set; } = string.Empty;

        public int? AdmissionId { get; set; }

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "999999999999")]
        public decimal SubTotal { get; set; }

        [Range(typeof(decimal), "0", "999999999999")]
        public decimal Discount { get; set; }

        [Range(typeof(decimal), "0", "999999999999")]
        public decimal Tax { get; set; }

        [Range(typeof(decimal), "0", "999999999999")]
        public decimal TotalAmount { get; set; }

        [Range(typeof(decimal), "0", "999999999999")]
        public decimal AmountPaid { get; set; }

        public decimal Balance => Math.Max(0, TotalAmount - AmountPaid);

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Unpaid";

        public DateTime InvoiceDate { get; set; } = DateTime.Today;

        public DateTime DueDate { get; set; } = DateTime.Today.AddDays(30);

        public DateTime? PaidDate { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        public int? CreatedByUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public Bill()
        {
        }

        public Bill(
            string invoiceNumber,
            int patientId,
            string patientName,
            decimal subTotal)
        {
            InvoiceNumber = invoiceNumber?.Trim() ?? string.Empty;
            PatientId = patientId;
            PatientName = patientName?.Trim() ?? string.Empty;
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
            return TotalAmount > 0 &&
                   AmountPaid >= TotalAmount &&
                   Balance == 0;
        }

        public bool IsOverdue()
        {
            return Balance > 0 &&
                   DueDate.Date < DateTime.Today;
        }

        public bool IsValid()
        {
            NormalizeFields();

            var validationContext = new ValidationContext(this);
            var validationResults = new System.Collections.Generic.List<ValidationResult>();

            bool annotationsValid = Validator.TryValidateObject(
                this,
                validationContext,
                validationResults,
                validateAllProperties: true);

            if (!annotationsValid)
                return false;

            if (Id < 0 ||
                PatientId <= 0 ||
                (AdmissionId.HasValue && AdmissionId.Value <= 0) ||
                (CreatedByUserId.HasValue && CreatedByUserId.Value <= 0))
            {
                return false;
            }

            if (SubTotal < 0 ||
                Discount < 0 ||
                Tax < 0 ||
                TotalAmount < 0 ||
                AmountPaid < 0)
            {
                return false;
            }

            if (Discount > SubTotal)
                return false;

            decimal expectedTotal = SubTotal - Discount + Tax;

            if (TotalAmount != expectedTotal)
                return false;

            if (AmountPaid > TotalAmount)
                return false;

            if (InvoiceDate == default ||
                DueDate == default ||
                DueDate.Date < InvoiceDate.Date)
            {
                return false;
            }

            if (CreatedAt == default)
                return false;

            if (PaidDate.HasValue && PaidDate.Value == default)
                return false;

            string expectedStatus = GetExpectedStatus();

            if (!string.Equals(
                    Status,
                    expectedStatus,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return true;
        }

        public void CalculateTotal()
        {
            if (SubTotal < 0 || Discount < 0 || Tax < 0)
            {
                throw new ArgumentException(
                    "Invoice amounts cannot be negative.");
            }

            if (Discount > SubTotal)
            {
                throw new ArgumentException(
                    "Discount cannot exceed the subtotal.");
            }

            decimal calculatedTotal = SubTotal - Discount + Tax;

            if (AmountPaid > calculatedTotal)
            {
                throw new InvalidOperationException(
                    "Existing payments exceed the new invoice total.");
            }

            // Change the total only after all checks pass.
            TotalAmount = calculatedTotal;

            UpdateStatus();
            UpdatedAt = DateTime.Now;
        }

        public void ApplyPayment(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException(
                    "Payment must be greater than zero.",
                    nameof(amount));
            }

            if (TotalAmount <= 0)
            {
                throw new InvalidOperationException(
                    "A payment cannot be applied to a zero-value invoice.");
            }

            if (amount > Balance)
            {
                throw new InvalidOperationException(
                    "Payment cannot exceed the invoice balance.");
            }

            AmountPaid += amount;

            UpdateStatus();
            UpdatedAt = DateTime.Now;
        }

        public void UpdateStatus()
        {
            if (AmountPaid <= 0)
            {
                Status = "Unpaid";
                PaidDate = null;
            }
            else if (AmountPaid < TotalAmount)
            {
                Status = "Partially Paid";
                PaidDate = null;
            }
            else
            {
                Status = "Paid";

                if (!PaidDate.HasValue)
                    PaidDate = DateTime.Now;
            }
        }

        public void UpdateDueDate(DateTime dueDate)
        {
            if (dueDate == default)
            {
                throw new ArgumentException(
                    "Due date is required.",
                    nameof(dueDate));
            }

            if (InvoiceDate == default ||
                dueDate.Date < InvoiceDate.Date)
            {
                throw new ArgumentException(
                    "Due date cannot be earlier than invoice date.");
            }

            DueDate = dueDate.Date;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateInvoiceDetails(
            string description,
            string? notes)
        {
            if (description == null)
                throw new ArgumentNullException(nameof(description));

            if (description.Length > 500)
                throw new ArgumentException(
                    "Description cannot exceed 500 characters.");

            if (notes?.Length > 2000)
                throw new ArgumentException(
                    "Notes cannot exceed 2000 characters.");

            Description = description.Trim();
            Notes = NormalizeOptional(notes);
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

        private string GetExpectedStatus()
        {
            if (AmountPaid <= 0)
                return "Unpaid";

            if (AmountPaid < TotalAmount)
                return "Partially Paid";

            return "Paid";
        }

        private void NormalizeFields()
        {
            InvoiceNumber = InvoiceNumber?.Trim() ?? string.Empty;
            PatientName = PatientName?.Trim() ?? string.Empty;
            Description = Description?.Trim() ?? string.Empty;
            Status = Status?.Trim() ?? string.Empty;
            Notes = NormalizeOptional(Notes);
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }
    }
}
