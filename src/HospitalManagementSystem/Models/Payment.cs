
using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string PaymentNumber { get; set; } = string.Empty;

        public int BillId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public int PatientId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        [Range(0.01, 100000000)]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(40)]
        public string PaymentMethod { get; set; } = "Cash";

        [StringLength(100)]
        public string? TransactionReference { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Completed";

        public string? ReceivedBy { get; set; }

        public int? ReceivedByUserId { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public Payment()
        {
        }

        public Payment(string paymentNumber, int billId,
            int patientId, decimal amount, string paymentMethod)
        {
            PaymentNumber = paymentNumber;
            BillId = billId;
            PatientId = patientId;
            Amount = amount;
            PaymentMethod = paymentMethod;
            PaymentDate = DateTime.Now;
            CreatedAt = DateTime.Now;
            Status = "Completed";
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(PaymentNumber) &&
                   BillId > 0 &&
                   PatientId > 0 &&
                   Amount > 0 &&
                   !string.IsNullOrWhiteSpace(PaymentMethod) &&
                   PaymentDate <= DateTime.Now;
        }

        public bool IsCompleted()
        {
            return Status.Equals(
                "Completed", StringComparison.OrdinalIgnoreCase);
        }

        public bool IsPending()
        {
            return Status.Equals(
                "Pending", StringComparison.OrdinalIgnoreCase);
        }

        public bool IsRefunded()
        {
            return Status.Equals(
                "Refunded", StringComparison.OrdinalIgnoreCase);
        }

        public void MarkCompleted()
        {
            if (Status == "Refunded")
                throw new InvalidOperationException(
                    "A refunded payment cannot be completed again.");

            Status = "Completed";
            UpdatedAt = DateTime.Now;
        }

        public void MarkPending()
        {
            if (Status == "Refunded")
                throw new InvalidOperationException(
                    "A refunded payment cannot be marked pending.");

            Status = "Pending";
            UpdatedAt = DateTime.Now;
        }

        public void MarkRefunded(string reason)
        {
            if (Status != "Completed")
                throw new InvalidOperationException(
                    "Only completed payments can be refunded.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException(
                    "A refund reason is required.");

            Status = "Refunded";
            Notes = "Refund reason: " + reason.Trim();
            UpdatedAt = DateTime.Now;
        }

        public void UpdateTransactionReference(string reference)
        {
            TransactionReference = reference?.Trim();
            UpdatedAt = DateTime.Now;
        }

        public string GetPaymentSummary()
        {
            return $"{PaymentNumber} | {Amount:N2} ETB | {PaymentMethod} | {Status}";
        }

        public override string ToString()
        {
            return PaymentNumber + " - " +
                   Amount.ToString("N2") + " ETB";
        }
    }
}
