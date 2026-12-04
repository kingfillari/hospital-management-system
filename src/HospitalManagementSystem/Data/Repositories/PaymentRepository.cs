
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
            {
                throw new ArgumentException(
                    "Payment information is invalid.",
                    nameof(payment));
            }

            if (PaymentNumberExists(payment.PaymentNumber))
            {
                throw new InvalidOperationException(
                    "Payment number already exists.");
            }

            return Insert(payment);
        }

        public Payment? GetByPaymentNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return null;

            string normalizedNumber = number.Trim();

            return FindFirst(payment =>
                string.Equals(
                    payment.PaymentNumber,
                    normalizedNumber,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool PaymentNumberExists(string number)
        {
            return GetByPaymentNumber(number) != null;
        }

        public List<Payment> GetPaymentsByBill(int billId)
        {
            if (billId <= 0)
                return new List<Payment>();

            return Find(payment => payment.BillId == billId)
                .OrderByDescending(payment => payment.PaymentDate)
                .ToList();
        }

        public List<Payment> GetPaymentsByPatient(int patientId)
        {
            if (patientId <= 0)
                return new List<Payment>();

            return Find(payment => payment.PatientId == patientId)
                .OrderByDescending(payment => payment.PaymentDate)
                .ToList();
        }

        public List<Payment> GetPaymentsByMethod(string method)
        {
            if (string.IsNullOrWhiteSpace(method))
                return new List<Payment>();

            string normalizedMethod = method.Trim();

            return Find(payment =>
                string.Equals(
                    payment.PaymentMethod,
                    normalizedMethod,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Payment> GetPaymentsByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return new List<Payment>();

            string normalizedStatus = status.Trim();

            return Find(payment =>
                string.Equals(
                    payment.Status,
                    normalizedStatus,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Payment> GetPaymentsForDate(DateTime date)
        {
            return Find(payment =>
                payment.PaymentDate.Date == date.Date)
                .OrderByDescending(payment => payment.PaymentDate)
                .ToList();
        }

        public List<Payment> SearchPayments(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();

            string search = term.Trim();

            return Find(payment =>
                ContainsText(payment.PaymentNumber, search) ||
                ContainsText(payment.InvoiceNumber, search) ||
                ContainsText(payment.PatientName, search) ||
                ContainsText(payment.PaymentMethod, search) ||
                ContainsText(payment.TransactionReference, search) ||
                ContainsText(payment.Status, search));
        }

        public bool UpdatePayment(Payment payment)
        {
            ArgumentNullException.ThrowIfNull(payment);

            if (payment.Id <= 0 || !payment.IsValid())
                return false;

            Payment? existingPayment = GetById(payment.Id);

            if (existingPayment == null)
                return false;

            Payment? duplicate =
                GetByPaymentNumber(payment.PaymentNumber);

            if (duplicate != null && duplicate.Id != payment.Id)
            {
                throw new InvalidOperationException(
                    "Payment number is already in use.");
            }

            return Update(payment.Id, payment);
        }

        public bool CompletePayment(int paymentId)
        {
            if (paymentId <= 0)
                return false;

            Payment? payment = GetById(paymentId);

            if (payment == null ||
                payment.IsCompleted())
            {
                return false;
            }

            payment.MarkCompleted();

            return Update(paymentId, payment);
        }

        public bool MarkPaymentPending(int paymentId)
        {
            if (paymentId <= 0)
                return false;

            Payment? payment = GetById(paymentId);

            if (payment == null ||
                payment.IsCompleted())
            {
                return false;
            }

            payment.MarkPending();

            return Update(paymentId, payment);
        }

        public bool RefundPayment(
            int paymentId,
            string reason = "Refund processed")
        {
            if (paymentId <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException(
                    "A refund reason is required.",
                    nameof(reason));
            }

            Payment? payment = GetById(paymentId);

            if (payment == null || !payment.IsCompleted())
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
            if (paymentId <= 0)
                return false;

            Payment? payment = GetById(paymentId);

            if (payment == null)
                return false;

            if (payment.IsCompleted())
            {
                throw new InvalidOperationException(
                    "Cannot delete a completed payment. " +
                    "Use the refund process to reverse a completed payment.");
            }

            return Delete(paymentId);
        }

        private static bool ContainsText(
            string? source,
            string searchTerm)
        {
            return !string.IsNullOrEmpty(source) &&
                   source.Contains(
                       searchTerm,
                       StringComparison.OrdinalIgnoreCase);
        }
    }
}
