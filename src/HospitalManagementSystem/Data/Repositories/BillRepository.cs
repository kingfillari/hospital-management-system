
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

            return Find(bill => bill.PatientId == patientId);
        }

        public List<Bill> GetBillsByAdmission(int admissionId)
        {
            if (admissionId <= 0)
                return new List<Bill>();

            return Find(bill => bill.AdmissionId == admissionId);
        }

        public List<Bill> GetPaidBills()
        {
            return Find(bill => bill.IsPaid())
                .OrderByDescending(bill => bill.DueDate)
                .ToList();
        }

        public List<Bill> GetUnpaidBills()
        {
            return Find(bill =>
                !bill.IsPaid() &&
                bill.Balance > 0)
                .OrderBy(bill => bill.DueDate)
                .ToList();
        }

        public List<Bill> GetOverdueBills()
        {
            return Find(bill =>
                bill.IsOverdue() &&
                bill.Balance > 0)
                .OrderBy(bill => bill.DueDate)
                .ToList();
        }

        public List<Bill> SearchBills(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();

            string search = term.Trim();

            return Find(bill =>
                ContainsText(bill.InvoiceNumber, search) ||
                ContainsText(bill.PatientName, search) ||
                ContainsText(bill.Description, search) ||
                ContainsText(bill.Status, search));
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

            return Update(bill.Id, bill);
        }

        public bool ApplyPayment(int billId, decimal amount)
        {
            if (billId <= 0 || amount <= 0)
                return false;

            Bill? bill = GetById(billId);

            if (bill == null || bill.IsPaid() || bill.Balance <= 0)
                return false;

            if (amount > bill.Balance)
                return false;

            bill.ApplyPayment(amount);

            return Update(billId, bill);
        }

        public bool UpdateBillDueDate(int billId, DateTime dueDate)
        {
            if (billId <= 0)
                return false;

            Bill? bill = GetById(billId);

            if (bill == null)
                return false;

            bill.UpdateDueDate(dueDate);

            return Update(billId, bill);
        }

        public decimal GetTotalRevenue()
        {
            return GetAll().Sum(bill => bill.AmountPaid);
        }

        public decimal GetOutstandingBalance()
        {
            return GetAll().Sum(bill => bill.Balance);
        }

        public decimal GetTotalBilledAmount()
        {
            return GetAll().Sum(bill => bill.TotalAmount);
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

        public bool DeleteBill(int billId)
        {
            if (billId <= 0)
                return false;

            Bill? bill = GetById(billId);

            if (bill == null)
                return false;

            if (bill.AmountPaid > 0)
            {
                throw new InvalidOperationException(
                    "Cannot delete a bill that has recorded payments.");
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
