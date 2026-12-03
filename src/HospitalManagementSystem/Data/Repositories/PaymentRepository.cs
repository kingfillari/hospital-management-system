
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories
{
    public class PaymentRepository : JsonRepository<Payment>
    {
        public PaymentRepository() : base("Payments")
        {
        }

        public int RecordPayment(Payment payment)
        {
            ArgumentNullException.ThrowIfNull(payment);

            if (!payment.IsValid())
                throw new ArgumentException(
                    "Payment information is invalid.");

            if (PaymentNumberExists(payment.PaymentNumber))
                throw new InvalidOperationException(
                    "Payment number already exists.");

            return Insert(payment);
        }

        public Payment? GetByPaymentNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return null;

            return FindFirst(payment =>
                string.Equals(
                    payment.PaymentNumber,
                    number.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool PaymentNumberExists(string number)
        {
            return GetByPaymentNumber(number) != null;
        }

        public List<Payment> GetPaymentsByBill(int billId)
        {
            return Find(payment => payment.BillId == billId);
        }

        public List<Payment> GetPaymentsByPatient(int patientId)
        {
            return Find(payment => payment.PatientId == patientId);
        }

        public List<Payment> GetPaymentsByMethod(string method)
        {
            if (string.IsNullOrWhiteSpace(method))
                return new List<Payment>();

            return Find(payment =>
                string.Equals(
                    payment.PaymentMethod,
                    method,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Payment> GetPaymentsByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return new List<Payment>();

            return Find(payment =>
                string.Equals(
                    payment.Status,
                    status,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Payment> GetPaymentsForDate(DateTime date)
        {
            return Find(payment =>
                payment.PaymentDate.Date == date.Date);
        }

        public List<Payment> SearchPayments(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();

            string search = term.Trim().ToLowerInvariant();

            return Find(payment =>
                (payment.PaymentNumber ?? "").ToLowerInvariant().Contains(search) ||
                (payment.InvoiceNumber ?? "").ToLowerInvariant().Contains(search) ||
                (payment.PatientName ?? "").ToLowerInvariant().Contains(search) ||
                (payment.PaymentMethod ?? "").ToLowerInvariant().Contains(search) ||
                (payment.TransactionReference ?? "").ToLowerInvariant().Contains(search));
        }

        public bool UpdatePayment(Payment payment)
        {
            ArgumentNullException.ThrowIfNull(payment);

            if (payment.Id <= 0 || !payment.IsValid())
                return false;

            var existing = GetByPaymentNumber(payment.PaymentNumber);

            if (existing != null && existing.Id != payment.Id)
                throw new InvalidOperationException(
                    "Payment number is already in use.");

            return Update(payment.Id, payment);
        }

        public bool CompletePayment(int paymentId)
        {
            var payment = GetById(paymentId);

            if (payment == null)
                return false;

            payment.MarkCompleted();

            return Update(paymentId, payment);
        }

        public bool MarkPaymentPending(int paymentId)
        {
            var payment = GetById(paymentId);

            if (payment == null)
                return false;

            payment.MarkPending();

            return Update(paymentId, payment);
        }

        public bool RefundPayment(
            int paymentId,
            string reason = "Refund processed")
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException(
                    "A refund reason is required.",
                    nameof(reason));

            var payment = GetById(paymentId);

            if (payment == null)
                return false;

            payment.MarkRefunded(reason.Trim());

            return Update(paymentId, payment);
        }

        public decimal GetTotalPayments()
        {
            return GetAll()
                .Where(payment => payment.IsCompleted())
                .Sum(payment => payment.Amount);
        }

        public decimal GetPaymentsForDateTotal(DateTime date)
        {
            return GetPaymentsForDate(date)
                .Where(payment => payment.IsCompleted())
                .Sum(payment => payment.Amount);
        }

        public int GetPaymentCount()
        {
            return Count();
        }

        public int GetCompletedPaymentCount()
        {
            return GetPaymentsByStatus("Completed").Count;
        }

        public bool DeletePayment(int paymentId)
        {
            return Delete(paymentId);
        }
    }
}
