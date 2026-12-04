
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Bill
    {
        private const decimal MaximumAmount = 999999999999m;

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

        public decimal Balance => Math.Max(0m, TotalAmount - AmountPaid);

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
            AmountPaid = 0m;

            Status = "Unpaid";
            InvoiceDate = DateTime.Today;
            DueDate = DateTime.Today.AddDays(30);
            CreatedAt = DateTime.Now;
        }

        public bool IsPaid()
        {
            return TotalAmount > 0m &&
                   AmountPaid >= TotalAmount &&
                   Balance == 0m;
        }

        public bool IsOverdue()
        {
            return Balance > 0m &&
                   DueDate.Date < DateTime.Today;
        }

        public bool IsValid()
        {
            NormalizeFields();

            var validationContext = new ValidationContext(this);
            var validationResults = new List<ValidationResult>();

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

            if (!IsValidAmount(SubTotal) ||
                !IsValidAmount(Discount) ||
                !IsValidAmount(Tax) ||
                !IsValidAmount(TotalAmount) ||
                !IsValidAmount(AmountPaid))
            {
                return false;
            }

            if (Discount > SubTotal)
                return false;

            decimal expectedTotal;

            try
            {
                expectedTotal = SubTotal - Discount + Tax;
            }
            catch (OverflowException)
            {
                return false;
            }

            if (expectedTotal > MaximumAmount ||
                TotalAmount != expectedTotal ||
                AmountPaid > TotalAmount)
            {
                return false;
            }

            if (InvoiceDate == default ||
                DueDate == default ||
                DueDate.Date < InvoiceDate.Date)
            {
                return false;
            }

            if (CreatedAt == default ||
                (UpdatedAt.HasValue && UpdatedAt.Value == default))
            {
                return false;
            }

            if (PaidDate.HasValue)
            {
                if (PaidDate.Value == default ||
                    PaidDate.Value.Date < InvoiceDate.Date ||
                    PaidDate.Value > DateTime.Now.AddMinutes(5))
                {
                    return false;
                }
            }

            string expectedStatus = GetExpectedStatus();

            if (!string.Equals(
                    Status,
                    expectedStatus,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (IsPaid() != PaidDate.HasValue)
                return false;

            return true;
        }

        public void CalculateTotal()
        {
            if (!IsValidAmount(SubTotal) ||
                !IsValidAmount(Discount) ||
                !IsValidAmount(Tax))
            {
                throw new ArgumentException(
                    "Invoice amounts must be between zero and the maximum allowed amount.");
            }

            if (Discount > SubTotal)
            {
                throw new ArgumentException(
                    "Discount cannot exceed the subtotal.");
            }

            decimal calculatedTotal;

            try
            {
                calculatedTotal = SubTotal - Discount + Tax;
            }
            catch (OverflowException)
            {
                throw new ArgumentException(
                    "The calculated invoice total is too large.");
            }

            if (calculatedTotal > MaximumAmount)
            {
                throw new ArgumentException(
                    "The calculated invoice total exceeds the maximum allowed amount.");
            }

            if (AmountPaid > calculatedTotal)
            {
                throw new InvalidOperationException(
                    "Existing payments exceed the new invoice total.");
            }

            TotalAmount = calculatedTotal;

            UpdateStatus();
            UpdatedAt = DateTime.Now;
        }

        public void ApplyPayment(decimal amount)
        {
            if (!IsValidAmount(amount) || amount <= 0m)
            {
                throw new ArgumentException(
                    "Payment must be greater than zero and within the allowed limit.",
                    nameof(amount));
            }

            if (TotalAmount <= 0m)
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
            if (AmountPaid <= 0m)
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

            if (description.Trim().Length > 500)
            {
                throw new ArgumentException(
                    "Description cannot exceed 500 characters.");
            }

            if (notes?.Length > 2000)
            {
                throw new ArgumentException(
                    "Notes cannot exceed 2000 characters.");
            }

            Description = description.Trim();
            Notes = NormalizeOptional(notes);
            UpdatedAt = DateTime.Now;
        }

        public void UpdateInvoiceAmounts(
            decimal subTotal,
            decimal discount,
            decimal tax)
        {
            if (!IsValidAmount(subTotal) ||
                !IsValidAmount(discount) ||
                !IsValidAmount(tax))
            {
                throw new ArgumentException(
                    "Invoice amounts must be valid non-negative amounts.");
            }

            if (discount > subTotal)
            {
                throw new ArgumentException(
                    "Discount cannot exceed the subtotal.");
            }

            decimal newTotal;

            try
            {
                newTotal = subTotal - discount + tax;
            }
            catch (OverflowException)
            {
                throw new ArgumentException(
                    "The calculated invoice total is too large.");
            }

            if (newTotal > MaximumAmount)
            {
                throw new ArgumentException(
                    "The calculated invoice total exceeds the maximum allowed amount.");
            }

            if (AmountPaid > newTotal)
            {
                throw new InvalidOperationException(
                    "The new invoice total cannot be less than the amount already paid.");
            }

            SubTotal = subTotal;
            Discount = discount;
            Tax = tax;
            TotalAmount = newTotal;

            UpdateStatus();
            UpdatedAt = DateTime.Now;
        }

        public void UpdatePatientInformation(
            int patientId,
            string patientName)
        {
            if (patientId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(patientId),
                    "Patient ID must be positive.");
            }

            if (string.IsNullOrWhiteSpace(patientName) ||
                patientName.Trim().Length < 2 ||
                patientName.Trim().Length > 150)
            {
                throw new ArgumentException(
                    "Patient name must contain between 2 and 150 characters.",
                    nameof(patientName));
            }

            PatientId = patientId;
            PatientName = patientName.Trim();
            UpdatedAt = DateTime.Now;
        }

        public void UpdateAdmission(int? admissionId)
        {
            if (admissionId.HasValue && admissionId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(admissionId),
                    "Admission ID must be positive.");
            }

            AdmissionId = admissionId;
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
            if (AmountPaid <= 0m)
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

        private static bool IsValidAmount(decimal amount)
        {
            return amount >= 0m &&
                   amount <= MaximumAmount;
        }
    }
}
