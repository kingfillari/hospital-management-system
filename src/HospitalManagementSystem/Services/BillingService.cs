
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Data.Repositories;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public class BillingService
    {
        private readonly BillRepository billRepository;
        private readonly PaymentRepository paymentRepository;
        private readonly PatientRepository patientRepository;

        public BillingService()
        {
            billRepository = new BillRepository();
            paymentRepository = new PaymentRepository();
            patientRepository = new PatientRepository();
        }

        public int CreateBill(Bill bill)
        {
            ArgumentNullException.ThrowIfNull(bill);

            ValidateBill(bill);

            Patient? patient =
                patientRepository.GetById(bill.PatientId);

            if (patient == null || !patient.IsActive)
                throw new InvalidOperationException(
                    "Patient does not exist or is inactive.");

            bill.PatientName = patient.FullName;
            bill.InvoiceDate = DateTime.Today;
            bill.CreatedAt = DateTime.UtcNow;

            bill.CalculateTotal();

            return billRepository.CreateBill(bill);
        }

        public Bill? GetBill(int billId)
        {
            if (billId <= 0)
                return null;

            return billRepository.GetById(billId);
        }

        public Bill? GetBillByInvoiceNumber(string invoiceNumber)
        {
            return billRepository.GetByInvoiceNumber(invoiceNumber);
        }

        public List<Bill> GetAllBills()
        {
            return billRepository.GetAll();
        }

        public List<Bill> GetBillsByPatient(int patientId)
        {
            return billRepository.GetBillsByPatient(patientId);
        }

        public List<Bill> GetPaidBills()
        {
            return billRepository.GetPaidBills();
        }

        public List<Bill> GetUnpaidBills()
        {
            return billRepository.GetUnpaidBills();
        }

        public List<Bill> GetOverdueBills()
        {
            return billRepository.GetOverdueBills();
        }

        public List<Bill> SearchBills(string term)
        {
            return billRepository.SearchBills(term);
        }

        public bool UpdateBill(Bill bill)
        {
            ArgumentNullException.ThrowIfNull(bill);

            if (bill.Id <= 0 || !bill.IsValid())
                return false;

            bill.UpdatedAt = DateTime.UtcNow;

            return billRepository.UpdateBill(bill);
        }

        public int RecordPayment(Payment payment)
        {
            ArgumentNullException.ThrowIfNull(payment);

            if (!payment.IsValid())
                throw new ArgumentException(
                    "Payment information is invalid.");

            Bill? bill = billRepository.GetById(payment.BillId);

            if (bill == null)
                throw new InvalidOperationException(
                    "Invoice does not exist.");

            if (payment.Amount <= 0 || payment.Amount > bill.Balance)
                throw new InvalidOperationException(
                    "Payment amount must be positive and cannot exceed the balance.");

            payment.InvoiceNumber = bill.InvoiceNumber;
            payment.PatientId = bill.PatientId;
            payment.PatientName = bill.PatientName;
            payment.Status = "Completed";
            payment.PaymentDate = DateTime.UtcNow;

            int paymentId = paymentRepository.RecordPayment(payment);

            try
            {
                if (!billRepository.ApplyPayment(
                    bill.Id,
                    payment.Amount))
                {
                    paymentRepository.DeletePayment(paymentId);

                    throw new InvalidOperationException(
                        "Could not update invoice balance.");
                }

                return paymentId;
            }
            catch
            {
                paymentRepository.DeletePayment(paymentId);
                throw;
            }
        }

        public List<Payment> GetPaymentsByBill(int billId)
        {
            return paymentRepository.GetPaymentsByBill(billId);
        }

        public List<Payment> GetPaymentsByPatient(int patientId)
        {
            return paymentRepository.GetPaymentsByPatient(patientId);
        }

        public List<Payment> GetAllPayments()
        {
            return paymentRepository.GetAll();
        }

        public bool UpdateDueDate(int billId, DateTime dueDate)
        {
            if (dueDate.Date < DateTime.Today)
                throw new ArgumentException(
                    "Due date cannot be in the past.");

            return billRepository.UpdateBillDueDate(billId, dueDate);
        }

        public decimal GetTotalRevenue()
        {
            return billRepository.GetTotalRevenue();
        }

        public decimal GetOutstandingBalance()
        {
            return billRepository.GetOutstandingBalance();
        }

        public decimal GetTotalBilledAmount()
        {
            return billRepository.GetTotalBilledAmount();
        }

        public int GetBillCount()
        {
            return billRepository.GetBillCount();
        }

        public int GetPaidBillCount()
        {
            return billRepository.GetPaidBillCount();
        }

        public int GetUnpaidBillCount()
        {
            return billRepository.GetUnpaidBillCount();
        }

        public BillingStatistics GetStatistics()
        {
            return new BillingStatistics
            {
                TotalInvoices = GetBillCount(),
                PaidInvoices = GetPaidBillCount(),
                UnpaidInvoices = GetUnpaidBillCount(),
                TotalRevenue = GetTotalRevenue(),
                OutstandingBalance = GetOutstandingBalance(),
                TotalBilled = GetTotalBilledAmount(),
                OverdueInvoices = GetOverdueBills().Count
            };
        }

        private static void ValidateBill(Bill bill)
        {
            if (!bill.IsValid())
                throw new ArgumentException(
                    "Invoice information is invalid.");

            if (bill.PatientId <= 0)
                throw new ArgumentException(
                    "A valid patient is required.");

            if (bill.SubTotal < 0 || bill.Discount < 0 || bill.Tax < 0)
                throw new ArgumentException(
                    "Billing amounts cannot be negative.");

            if (bill.Discount > bill.SubTotal)
                throw new ArgumentException(
                    "Discount cannot exceed subtotal.");
        }
    }

    public class BillingStatistics
    {
        public int TotalInvoices { get; set; }
        public int PaidInvoices { get; set; }
        public int UnpaidInvoices { get; set; }
        public int OverdueInvoices { get; set; }

        public decimal TotalRevenue { get; set; }
        public decimal OutstandingBalance { get; set; }
        public decimal TotalBilled { get; set; }

        public decimal CollectionPercentage =>
            TotalBilled <= 0
                ? 0
                : TotalRevenue / TotalBilled * 100;
    }
}
