
using System;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Data.Repositories;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    /// <summary>
    /// Coordinates payment and bill operations so financial records
    /// are updated atomically within a single database transaction.
    /// </summary>
    public class PaymentService
    {
        private readonly PaymentRepository _paymentRepository;
        private readonly BillRepository _billRepository;

        public PaymentService()
            : this(new PaymentRepository(), new BillRepository())
        {
        }

        public PaymentService(
            PaymentRepository paymentRepository,
            BillRepository billRepository)
        {
            _paymentRepository =
                paymentRepository ??
                throw new ArgumentNullException(nameof(paymentRepository));

            _billRepository =
                billRepository ??
                throw new ArgumentNullException(nameof(billRepository));
        }

        /// <summary>
        /// Records a new completed or pending payment.
        /// Completed payments also update the associated bill.
        /// Pending payments do not change the bill balance.
        /// </summary>
        public int RecordPayment(Payment payment)
        {
            ArgumentNullException.ThrowIfNull(payment);

            if (payment.Id != 0)
            {
                throw new ArgumentException(
                    "A new payment cannot already have an ID.",
                    nameof(payment));
            }

            if (payment.IsRefunded())
            {
                throw new InvalidOperationException(
                    "A new payment cannot have Refunded status.");
            }

            if (!payment.IsPending() && !payment.IsCompleted())
            {
                throw new InvalidOperationException(
                    "Only Pending or Completed payments can be recorded.");
            }

            if (!payment.IsValid())
            {
                throw new ArgumentException(
                    "Payment information is invalid.",
                    nameof(payment));
            }

            if (_paymentRepository.PaymentNumberExists(
                    payment.PaymentNumber))
            {
                throw new InvalidOperationException(
                    "Payment number already exists.");
            }

            return DatabaseConnection.ExecuteInTransaction(
                (connection, transaction) =>
                {
                    Bill? bill = _billRepository.GetById(
                        connection,
                        transaction,
                        payment.BillId);

                    if (bill == null)
                    {
                        throw new InvalidOperationException(
                            "The associated bill does not exist.");
                    }

                    ValidateBill(bill);

                    if (payment.PatientId != bill.PatientId)
                    {
                        throw new InvalidOperationException(
                            "The payment patient does not match the bill patient.");
                    }

                    if (payment.Amount > bill.Balance)
                    {
                        throw new InvalidOperationException(
                            "Payment amount cannot exceed the outstanding bill balance.");
                    }

                    payment.UpdateLinkedRecords(
                        bill.Id,
                        bill.PatientId,
                        bill.InvoiceNumber,
                        bill.PatientName);

                    if (!payment.IsValid())
                    {
                        throw new ArgumentException(
                            "Payment information is invalid.");
                    }

                    int paymentId = _paymentRepository.Insert(
                        connection,
                        transaction,
                        payment);

                    if (payment.IsCompleted())
                    {
                        bill.ApplyPayment(payment.Amount);
                        bill.UpdatedAt = DateTime.Now;

                        if (!bill.IsValid())
                        {
                            throw new InvalidOperationException(
                                "The updated bill is invalid.");
                        }

                        bool billUpdated = _billRepository.Update(
                            connection,
                            transaction,
                            bill.Id,
                            bill);

                        if (!billUpdated)
                        {
                            throw new InvalidOperationException(
                                "Could not update the bill after recording payment.");
                        }
                    }

                    return paymentId;
                });
        }

        /// <summary>
        /// Completes a pending payment and applies its amount
        /// to the associated bill exactly once.
        /// </summary>
        public bool CompletePayment(int paymentId)
        {
            if (paymentId <= 0)
                return false;

            return DatabaseConnection.ExecuteInTransaction(
                (connection, transaction) =>
                {
                    Payment? payment = _paymentRepository.GetById(
                        connection,
                        transaction,
                        paymentId);

                    if (payment == null || !payment.IsPending())
                        return false;

                    Bill? bill = _billRepository.GetById(
                        connection,
                        transaction,
                        payment.BillId);

                    if (bill == null)
                    {
                        throw new InvalidOperationException(
                            "The bill associated with this payment does not exist.");
                    }

                    ValidateBill(bill);
                    ValidatePaymentBillLink(payment, bill);

                    if (payment.Amount > bill.Balance)
                    {
                        throw new InvalidOperationException(
                            "The payment exceeds the remaining bill balance.");
                    }

                    payment.MarkCompleted();

                    bill.ApplyPayment(payment.Amount);
                    bill.UpdatedAt = DateTime.Now;

                    if (!payment.IsValid() || !bill.IsValid())
                    {
                        throw new InvalidOperationException(
                            "The completed payment or updated bill is invalid.");
                    }

                    bool paymentUpdated = _paymentRepository.Update(
                        connection,
                        transaction,
                        payment.Id,
                        payment);

                    if (!paymentUpdated)
                    {
                        throw new InvalidOperationException(
                            "Could not update the payment.");
                    }

                    bool billUpdated = _billRepository.Update(
                        connection,
                        transaction,
                        bill.Id,
                        bill);

                    if (!billUpdated)
                    {
                        throw new InvalidOperationException(
                            "Could not update the bill.");
                    }

                    return true;
                });
        }

        /// <summary>
        /// Refunds a completed payment and reverses its amount
        /// from the associated bill within the same transaction.
        /// </summary>
        public bool RefundPayment(
            int paymentId,
            string reason)
        {
            if (paymentId <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException(
                    "A refund reason is required.",
                    nameof(reason));
            }

            return DatabaseConnection.ExecuteInTransaction(
                (connection, transaction) =>
                {
                    Payment? payment = _paymentRepository.GetById(
                        connection,
                        transaction,
                        paymentId);

                    if (payment == null || !payment.IsCompleted())
                        return false;

                    Bill? bill = _billRepository.GetById(
                        connection,
                        transaction,
                        payment.BillId);

                    if (bill == null)
                    {
                        throw new InvalidOperationException(
                            "The bill associated with this payment does not exist.");
                    }

                    ValidateBill(bill);
                    ValidatePaymentBillLink(payment, bill);

                    if (bill.AmountPaid < payment.Amount)
                    {
                        throw new InvalidOperationException(
                            "The bill's recorded paid amount is smaller than this payment.");
                    }

                    payment.MarkRefunded(reason.Trim());

                    bill.AmountPaid -= payment.Amount;
                    bill.UpdateStatus();
                    bill.UpdatedAt = DateTime.Now;

                    if (!payment.IsValid() || !bill.IsValid())
                    {
                        throw new InvalidOperationException(
                            "The refunded payment or updated bill is invalid.");
                    }

                    bool paymentUpdated = _paymentRepository.Update(
                        connection,
                        transaction,
                        payment.Id,
                        payment);

                    if (!paymentUpdated)
                    {
                        throw new InvalidOperationException(
                            "Could not update the refunded payment.");
                    }

                    bool billUpdated = _billRepository.Update(
                        connection,
                        transaction,
                        bill.Id,
                        bill);

                    if (!billUpdated)
                    {
                        throw new InvalidOperationException(
                            "Could not update the bill after refund.");
                    }

                    return true;
                });
        }

        private static void ValidateBill(Bill bill)
        {
            if (!bill.IsValid())
            {
                throw new InvalidOperationException(
                    "The associated bill contains invalid information.");
            }
        }

        private static void ValidatePaymentBillLink(
            Payment payment,
            Bill bill)
        {
            if (payment.BillId != bill.Id ||
                payment.PatientId != bill.PatientId)
            {
                throw new InvalidOperationException(
                    "Payment and bill references do not match.");
            }

            if (!string.IsNullOrWhiteSpace(payment.InvoiceNumber) &&
                !string.Equals(
                    payment.InvoiceNumber,
                    bill.InvoiceNumber,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Payment invoice number does not match the bill.");
            }
        }
    }
}
