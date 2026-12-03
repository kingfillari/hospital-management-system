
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
                throw new ArgumentException(
                    "Bill information is invalid.");

            if (InvoiceNumberExists(bill.InvoiceNumber))
                throw new InvalidOperationException(
                    "Invoice number already exists.");

            return Insert(bill);
        }

        public Bill? GetByInvoiceNumber(string invoiceNumber)
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber))
                return null;

            return FindFirst(bill =>
                string.Equals(
                    bill.InvoiceNumber,
                    invoiceNumber.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool InvoiceNumberExists(string invoiceNumber)
        {
            return GetByInvoiceNumber(invoiceNumber) != null;
        }

        public List<Bill> GetBillsByPatient(int patientId)
        {
            return Find(bill => bill.PatientId == patientId);
        }

        public List<Bill> GetBillsByAdmission(int admissionId)
        {
            return Find(bill => bill.AdmissionId == admissionId);
        }

        public List<Bill> GetPaidBills()
        {
            return Find(bill => bill.IsPaid());
        }

        public List<Bill> GetUnpaidBills()
        {
            return Find(bill =>
                !bill.IsPaid() && bill.Balance > 0);
        }

        public List<Bill> GetOverdueBills()
        {
            return Find(bill =>
                bill.IsOverdue() && bill.Balance > 0);
        }

        public List<Bill> SearchBills(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();

            string search = term.Trim().ToLowerInvariant();

            return Find(bill =>
                (bill.InvoiceNumber ?? "").ToLowerInvariant().Contains(search) ||
                (bill.PatientName ?? "").ToLowerInvariant().Contains(search) ||
                (bill.Description ?? "").ToLowerInvariant().Contains(search) ||
                (bill.Status ?? "").ToLowerInvariant().Contains(search));
        }

        public bool UpdateBill(Bill bill)
        {
            ArgumentNullException.ThrowIfNull(bill);

            if (bill.Id <= 0 || !bill.IsValid())
                return false;

            var existing = GetByInvoiceNumber(bill.InvoiceNumber);

            if (existing != null && existing.Id != bill.Id)
                throw new InvalidOperationException(
                    "Invoice number is already in use.");

            return Update(bill.Id, bill);
        }

        public bool ApplyPayment(int billId, decimal amount)
        {
            var bill = GetById(billId);

            if (bill == null || amount <= 0)
                return false;

            bill.ApplyPayment(amount);

            return Update(billId, bill);
        }

        public bool UpdateBillDueDate(int billId, DateTime dueDate)
        {
            var bill = GetById(billId);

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
            return Delete(billId);
        }
    }
}
