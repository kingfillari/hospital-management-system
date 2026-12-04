
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 1)]
        public string PaymentNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int BillId { get; set; }

        [StringLength(30)]
        public string InvoiceNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int PatientId { get; set; }

        [StringLength(150)]
        public string PatientName { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "100000000")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(40, MinimumLength = 1)]
        public string PaymentMethod { get; set; } = "Cash";

        [StringLength(100)]
        public string? TransactionReference { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Completed";

        [StringLength(150)]
        public string? ReceivedBy { get; set; }

        public int? ReceivedByUserId { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public Payment()
        {
        }

        public Payment(
            string paymentNumber,
            int billId,
            int patientId,
            decimal amount,
            string paymentMethod)
        {
            PaymentNumber = paymentNumber?.Trim() ?? string.Empty;
            BillId = billId;
            PatientId = patientId;
            Amount = amount;
            PaymentMethod = paymentMethod?.Trim() ?? string.Empty;

            PaymentDate = DateTime.Now;
            CreatedAt = DateTime.Now;
            Status = "Completed";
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
                BillId <= 0 ||
                PatientId <= 0 ||
                Amount <= 0 ||
                Amount > 100000000)
            {
                return false;
            }

            if (ReceivedByUserId.HasValue &&
                ReceivedByUserId.Value <= 0)
            {
                return false;
            }

            if (PaymentDate == default ||
                PaymentDate > DateTime.Now ||
                CreatedAt == default)
            {
                return false;
            }

            if (UpdatedAt.HasValue &&
                UpdatedAt.Value == default)
            {
                return false;
            }

            if (!IsSupportedStatus(Status))
                return false;

            return true;
        }

        public bool IsCompleted()
        {
            return string.Equals(
                Status,
                "Completed",
                StringComparison.OrdinalIgnoreCase);
        }

        public bool IsPending()
        {
            return string.Equals(
                Status,
                "Pending",
                StringComparison.OrdinalIgnoreCase);
        }

        public bool IsRefunded()
        {
            return string.Equals(
                Status,
                "Refunded",
                StringComparison.OrdinalIgnoreCase);
        }

        public void MarkCompleted()
        {
            if (IsRefunded())
            {
                throw new InvalidOperationException(
                    "A refunded payment cannot be completed again.");
            }

            Status = "Completed";
            UpdatedAt = DateTime.Now;
        }

        public void MarkPending()
        {
            if (IsRefunded())
            {
                throw new InvalidOperationException(
                    "A refunded payment cannot be marked pending.");
            }

            Status = "Pending";
            UpdatedAt = DateTime.Now;
        }

        public void MarkRefunded(string reason)
        {
            if (!IsCompleted())
            {
                throw new InvalidOperationException(
                    "Only completed payments can be refunded.");
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException(
                    "A refund reason is required.",
                    nameof(reason));
            }

            string trimmedReason = reason.Trim();

            if (trimmedReason.Length > 500)
            {
                throw new ArgumentException(
                    "Refund reason cannot exceed 500 characters.",
                    nameof(reason));
            }

            string refundNote = "Refund reason: " + trimmedReason;

            Notes = string.IsNullOrWhiteSpace(Notes)
                ? refundNote
                : Notes.Trim() + Environment.NewLine + refundNote;

            if (Notes.Length > 2000)
            {
                throw new InvalidOperationException(
                    "Adding this refund reason would exceed the notes limit.");
            }

            Status = "Refunded";
            UpdatedAt = DateTime.Now;
        }

        public void UpdateTransactionReference(string reference)
        {
            if (reference?.Trim().Length > 100)
            {
                throw new ArgumentException(
                    "Transaction reference cannot exceed 100 characters.",
                    nameof(reference));
            }

            TransactionReference = NormalizeOptional(reference);
            UpdatedAt = DateTime.Now;
        }

        public void UpdatePaymentMethod(string paymentMethod)
        {
            if (string.IsNullOrWhiteSpace(paymentMethod))
            {
                throw new ArgumentException(
                    "Payment method is required.",
                    nameof(paymentMethod));
            }

            string normalized = paymentMethod.Trim();

            if (normalized.Length > 40)
            {
                throw new ArgumentException(
                    "Payment method cannot exceed 40 characters.",
                    nameof(paymentMethod));
            }

            PaymentMethod = normalized;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateNotes(string? notes)
        {
            if (notes?.Length > 2000)
            {
                throw new ArgumentException(
                    "Notes cannot exceed 2000 characters.",
                    nameof(notes));
            }

            Notes = NormalizeOptional(notes);
            UpdatedAt = DateTime.Now;
        }

        public void AssignReceiver(
            string? receiverName,
            int? receiverUserId)
        {
            if (receiverName?.Trim().Length > 150)
            {
                throw new ArgumentException(
                    "Receiver name cannot exceed 150 characters.",
                    nameof(receiverName));
            }

            if (receiverUserId.HasValue &&
                receiverUserId.Value <= 0)
            {
                throw new ArgumentException(
                    "Receiver user ID must be greater than zero.",
                    nameof(receiverUserId));
            }

            ReceivedBy = NormalizeOptional(receiverName);
            ReceivedByUserId = receiverUserId;
            UpdatedAt = DateTime.Now;
        }

        public string GetPaymentSummary()
        {
            return $"{PaymentNumber} | {Amount:N2} ETB | " +
                   $"{PaymentMethod} | {Status}";
        }

        public override string ToString()
        {
            return PaymentNumber + " - " +
                   Amount.ToString("N2") + " ETB";
        }

        private void NormalizeFields()
        {
            PaymentNumber = PaymentNumber?.Trim() ?? string.Empty;
            InvoiceNumber = InvoiceNumber?.Trim() ?? string.Empty;
            PatientName = PatientName?.Trim() ?? string.Empty;
            PaymentMethod = PaymentMethod?.Trim() ?? string.Empty;
            Status = Status?.Trim() ?? string.Empty;

            TransactionReference = NormalizeOptional(TransactionReference);
            ReceivedBy = NormalizeOptional(ReceivedBy);
            Notes = NormalizeOptional(Notes);
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        private static bool IsSupportedStatus(string? status)
        {
            return string.Equals(
                       status,
                       "Completed",
                       StringComparison.OrdinalIgnoreCase)
                   ||
                   string.Equals(
                       status,
                       "Pending",
                       StringComparison.OrdinalIgnoreCase)
                   ||
                   string.Equals(
                       status,
                       "Refunded",
                       StringComparison.OrdinalIgnoreCase);
        }
    }
}
