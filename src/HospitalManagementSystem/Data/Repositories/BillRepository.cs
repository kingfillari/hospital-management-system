
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories
{
    public class BillRepository : JsonRepository<Bill>
    {
        public BillRepository() : base("Bills")
        {
        }

        public int CreateBill(Bill bill)
        {
            ArgumentNullException.ThrowIfNull(bill);

            if (!bill.IsValid())
            {
                throw new ArgumentException(
                    "Bill information is invalid.",
                    nameof(bill));
            }

            if (InvoiceNumberExists(bill.InvoiceNumber))
            {
                throw new InvalidOperationException(
                    "Invoice number already exists.");
            }

            if (bill.AmountPaid > 0)
            {
                throw new InvalidOperationException(
                    "A new bill cannot contain previously recorded payments. " +
                    "Record payments through the payment workflow.");
            }

            return Insert(bill);
        }

        public Bill? GetByInvoiceNumber(string invoiceNumber)
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber))
                return null;

            string normalizedNumber = invoiceNumber.Trim();

            return FindFirst(bill =>
                string.Equals(
                    bill.InvoiceNumber,
                    normalizedNumber,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool InvoiceNumberExists(string invoiceNumber)
        {
            return GetByInvoiceNumber(invoiceNumber) != null;
        }

        public List<Bill> GetBillsByPatient(int patientId)
        {
            if (patientId <= 0)
                return new List<Bill>();

            return Find(bill => bill.PatientId == patientId)
                .OrderByDescending(bill => bill.InvoiceDate)
                .ThenByDescending(bill => bill.Id)
                .ToList();
        }

        public List<Bill> GetBillsByAdmission(int admissionId)
        {
            if (admissionId <= 0)
                return new List<Bill>();

            return Find(bill => bill.AdmissionId == admissionId)
                .OrderByDescending(bill => bill.InvoiceDate)
                .ToList();
        }

        public List<Bill> GetPaidBills()
        {
            return Find(bill => bill.IsPaid())
                .OrderByDescending(bill => bill.PaidDate)
                .ToList();
        }

        public List<Bill> GetUnpaidBills()
        {
            return Find(bill =>
                    !bill.IsPaid() &&
                    bill.Balance > 0m)
                .OrderBy(bill => bill.DueDate)
                .ToList();
        }

        public List<Bill> GetOverdueBills()
        {
            return Find(bill =>
                    bill.IsOverdue() &&
                    bill.Balance > 0m)
                .OrderBy(bill => bill.DueDate)
                .ToList();
        }

        public List<Bill> SearchBills(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return GetAll()
                    .OrderByDescending(bill => bill.InvoiceDate)
                    .ToList();
            }

            string search = term.Trim();

            return Find(bill =>
                    ContainsText(bill.InvoiceNumber, search) ||
                    ContainsText(bill.PatientName, search) ||
                    ContainsText(bill.Description, search) ||
                    ContainsText(bill.Status, search) ||
                    ContainsText(bill.Notes, search))
                .OrderByDescending(bill => bill.InvoiceDate)
                .ToList();
        }

        public List<Bill> GetBillsBetweenDates(
            DateTime startDate,
            DateTime endDate)
        {
            if (startDate == default || endDate == default)
                return new List<Bill>();

            if (startDate.Date > endDate.Date)
            {
                throw new ArgumentException(
                    "Start date cannot be later than end date.");
            }

            DateTime start = startDate.Date;
            DateTime endExclusive = endDate.Date.AddDays(1);

            return Find(bill =>
                    bill.InvoiceDate >= start &&
                    bill.InvoiceDate < endExclusive)
                .OrderByDescending(bill => bill.InvoiceDate)
                .ToList();
        }

        public bool UpdateBill(Bill bill)
        {
            ArgumentNullException.ThrowIfNull(bill);

            if (bill.Id <= 0 || !bill.IsValid())
                return false;

            Bill? existingBill = GetById(bill.Id);

            if (existingBill == null)
                return false;

            Bill? duplicate =
                GetByInvoiceNumber(bill.InvoiceNumber);

            if (duplicate != null && duplicate.Id != bill.Id)
            {
                throw new InvalidOperationException(
                    "Invoice number is already in use.");
            }

            // Ordinary bill updates must not alter the payment ledger.
            if (bill.AmountPaid != existingBill.AmountPaid)
            {
                throw new InvalidOperationException(
                    "Recorded payments cannot be changed through UpdateBill. " +
                    "Use the payment workflow.");
            }

            // Preserve invoice and patient references once payments exist.
            if (existingBill.AmountPaid > 0m)
            {
                bool invoiceChanged = !string.Equals(
                    existingBill.InvoiceNumber,
                    bill.InvoiceNumber,
                    StringComparison.OrdinalIgnoreCase);

                bool patientChanged =
                    existingBill.PatientId != bill.PatientId;

                bool admissionChanged =
                    existingBill.AdmissionId != bill.AdmissionId;

                if (invoiceChanged || patientChanged || admissionChanged)
                {
                    throw new InvalidOperationException(
                        "Invoice number, patient, and admission references " +
                        "cannot be changed after payments have been recorded.");
                }
            }

            bill.UpdatedAt = DateTime.Now;

            return Update(bill.Id, bill);
        }

        public bool ApplyPayment(int billId, decimal amount)
        {
            if (billId <= 0 || amount <= 0m)
                return false;

            Bill? bill = GetById(billId);

            if (bill == null ||
                bill.IsPaid() ||
                bill.Balance <= 0m)
            {
                return false;
            }

            if (amount > bill.Balance)
                return false;

            bill.ApplyPayment(amount);

            if (!bill.IsValid())
                return false;

            return Update(billId, bill);
        }

        public bool UpdateBillDueDate(int billId, DateTime dueDate)
        {
            if (billId <= 0 || dueDate == default)
                return false;

            Bill? bill = GetById(billId);

            if (bill == null)
                return false;

            bill.UpdateDueDate(dueDate);

            if (!bill.IsValid())
                return false;

            return Update(billId, bill);
        }

        public decimal GetTotalRevenue()
        {
            return GetAll()
                .Sum(bill => bill.AmountPaid);
        }

        public decimal GetOutstandingBalance()
        {
            return GetAll()
                .Sum(bill => bill.Balance);
        }

        public decimal GetTotalBilledAmount()
        {
            return GetAll()
                .Sum(bill => bill.TotalAmount);
        }

        public decimal GetTotalPaidAmount()
        {
            return GetAll()
                .Where(bill => bill.IsPaid())
                .Sum(bill => bill.TotalAmount);
        }

        public decimal GetTotalDiscount()
        {
            return GetAll()
                .Sum(bill => bill.Discount);
        }

        public decimal GetTotalTax()
        {
            return GetAll()
                .Sum(bill => bill.Tax);
        }

        public decimal GetOverdueBalance()
        {
            return GetOverdueBills()
                .Sum(bill => bill.Balance);
        }

        public int GetBillCount()
        {
            return Count();
        }

        public int GetPaidBillCount()
        {
            return GetPaidBills().Count;
        }

        public int GetUnpaidBillCount()
        {
            return GetUnpaidBills().Count;
        }

        public int GetOverdueBillCount()
        {
            return GetOverdueBills().Count;
        }

        public bool DeleteBill(int billId)
        {
            if (billId <= 0)
                return false;

            Bill? bill = GetById(billId);

            if (bill == null)
                return false;

            if (bill.AmountPaid > 0m)
            {
                throw new InvalidOperationException(
                    "Cannot delete a bill that has recorded payments. " +
                    "Financial history must be preserved.");
            }

            return Delete(billId);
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
