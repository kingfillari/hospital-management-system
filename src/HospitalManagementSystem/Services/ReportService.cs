
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Data.Repositories;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public class ReportService
    {
        private readonly PatientRepository patientRepository;
        private readonly DoctorRepository doctorRepository;
        private readonly DepartmentRepository departmentRepository;
        private readonly AppointmentRepository appointmentRepository;
        private readonly AdmissionRepository admissionRepository;
        private readonly BillRepository billRepository;
        private readonly PaymentRepository paymentRepository;

        public ReportService()
        {
            patientRepository = new PatientRepository();
            doctorRepository = new DoctorRepository();
            departmentRepository = new DepartmentRepository();
            appointmentRepository = new AppointmentRepository();
            admissionRepository = new AdmissionRepository();
            billRepository = new BillRepository();
            paymentRepository = new PaymentRepository();
        }

        public HospitalDashboardReport GetDashboardReport()
        {
            return new HospitalDashboardReport
            {
                TotalPatients = patientRepository.GetPatientCount(),
                ActivePatients = patientRepository.GetActivePatientCount(),
                TotalDoctors = doctorRepository.GetDoctorCount(),
                AvailableDoctors =
                    doctorRepository.GetAvailableDoctorCount(),
                TotalDepartments =
                    departmentRepository.GetDepartmentCount(),
                TotalAppointments =
                    appointmentRepository.GetAppointmentCount(),
                TodayAppointments =
                    appointmentRepository.GetTodayAppointmentCount(),
                CurrentAdmissions =
                    admissionRepository.GetCurrentAdmissionCount(),
                TotalInvoices = billRepository.GetBillCount(),
                PaidInvoices = billRepository.GetPaidBillCount(),
                UnpaidInvoices = billRepository.GetUnpaidBillCount(),
                TotalRevenue = billRepository.GetTotalRevenue(),
                OutstandingBalance =
                    billRepository.GetOutstandingBalance()
            };
        }

        public List<Patient> GetPatientReport()
        {
            return patientRepository.GetAll()
                .OrderBy(patient => patient.LastName)
                .ThenBy(patient => patient.FirstName)
                .ToList();
        }

        public List<Patient> GetNewPatientsReport(
            DateTime startDate,
            DateTime endDate)
        {
            ValidateDateRange(startDate, endDate);

            return patientRepository.GetPatientsRegisteredBetween(
                startDate,
                endDate);
        }

        public List<Doctor> GetDoctorReport()
        {
            return doctorRepository.GetAll()
                .OrderBy(doctor => doctor.DepartmentName)
                .ThenBy(doctor => doctor.LastName)
                .ToList();
        }

        public List<Department> GetDepartmentReport()
        {
            return departmentRepository.GetAll()
                .OrderBy(department => department.Name)
                .ToList();
        }

        public List<Appointment> GetAppointmentReport(
            DateTime startDate,
            DateTime endDate)
        {
            ValidateDateRange(startDate, endDate);

            return appointmentRepository.GetAll()
                .Where(appointment =>
                    appointment.AppointmentDate.Date >= startDate.Date &&
                    appointment.AppointmentDate.Date <= endDate.Date)
                .OrderBy(appointment => appointment.AppointmentDate)
                .ThenBy(appointment => appointment.AppointmentTime)
                .ToList();
        }

        public List<Admission> GetAdmissionReport(
            DateTime startDate,
            DateTime endDate)
        {
            ValidateDateRange(startDate, endDate);

            return admissionRepository.GetAdmissionsBetween(
                startDate,
                endDate);
        }

        public List<Bill> GetBillingReport(
            DateTime startDate,
            DateTime endDate)
        {
            ValidateDateRange(startDate, endDate);

            return billRepository.GetAll()
                .Where(bill =>
                    bill.InvoiceDate.Date >= startDate.Date &&
                    bill.InvoiceDate.Date <= endDate.Date)
                .OrderByDescending(bill => bill.InvoiceDate)
                .ToList();
        }

        public List<Payment> GetPaymentReport(
            DateTime startDate,
            DateTime endDate)
        {
            ValidateDateRange(startDate, endDate);

            return paymentRepository.GetAll()
                .Where(payment =>
                    payment.PaymentDate.Date >= startDate.Date &&
                    payment.PaymentDate.Date <= endDate.Date)
                .OrderByDescending(payment => payment.PaymentDate)
                .ToList();
        }

        public FinancialReport GetFinancialReport(
            DateTime startDate,
            DateTime endDate)
        {
            ValidateDateRange(startDate, endDate);

            List<Bill> bills =
                GetBillingReport(startDate, endDate);

            // IsCompleted is a method, so invoke it.
            List<Payment> payments =
                GetPaymentReport(startDate, endDate)
                    .Where(payment => payment.IsCompleted())
                    .ToList();

            return new FinancialReport
            {
                NumberOfInvoices = bills.Count,
                NumberOfPayments = payments.Count,
                TotalBilled = bills.Sum(bill => bill.TotalAmount),
                TotalCollected = payments.Sum(payment => payment.Amount),
                OutstandingBalance =
                    bills.Sum(bill => bill.Balance),
                AverageInvoiceAmount =
                    bills.Count == 0
                        ? 0
                        : bills.Average(bill => bill.TotalAmount)
            };
        }

        public DepartmentPerformanceReport GetDepartmentPerformance(
            int departmentId)
        {
            if (departmentId <= 0)
                throw new ArgumentException(
                    "A valid department ID is required.");

            Department? department =
                departmentRepository.GetById(departmentId);

            if (department == null)
                throw new InvalidOperationException(
                    "Department does not exist.");

            return new DepartmentPerformanceReport
            {
                DepartmentName = department.Name,
                MaximumCapacity = department.MaximumCapacity,
                CurrentOccupancy = department.CurrentOccupancy,
                AvailableCapacity = department.AvailableCapacity,
                DoctorCount =
                    doctorRepository.GetDoctorCountByDepartment(
                        departmentId),
                AppointmentCount =
                    appointmentRepository.GetByDepartment(
                        departmentId).Count,
                AdmissionCount =
                    admissionRepository.GetByDepartment(
                        departmentId).Count
            };
        }

        public List<Appointment> GetTodayAppointmentsReport()
        {
            return appointmentRepository
                .GetAppointmentsForDate(DateTime.Today);
        }

        public List<Admission> GetCurrentAdmissionsReport()
        {
            return admissionRepository.GetCurrentAdmissions();
        }

        public List<Bill> GetOutstandingBillsReport()
        {
            return billRepository.GetUnpaidBills();
        }

        public decimal GetTotalHospitalRevenue()
        {
            return billRepository.GetTotalRevenue();
        }

        public int GetTotalRegisteredPatients()
        {
            return patientRepository.GetPatientCount();
        }

        public int GetTotalRegisteredDoctors()
        {
            return doctorRepository.GetDoctorCount();
        }

        public int GetTotalAppointments()
        {
            return appointmentRepository.GetAppointmentCount();
        }

        private static void ValidateDateRange(
            DateTime startDate,
            DateTime endDate)
        {
            if (endDate.Date < startDate.Date)
                throw new ArgumentException(
                    "End date cannot be earlier than start date.");
        }
    }

    public class HospitalDashboardReport
    {
        public int TotalPatients { get; set; }
        public int ActivePatients { get; set; }
        public int TotalDoctors { get; set; }
        public int AvailableDoctors { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalAppointments { get; set; }
        public int TodayAppointments { get; set; }
        public int CurrentAdmissions { get; set; }
        public int TotalInvoices { get; set; }
        public int PaidInvoices { get; set; }
        public int UnpaidInvoices { get; set; }

        public decimal TotalRevenue { get; set; }
        public decimal OutstandingBalance { get; set; }

        public override string ToString()
        {
            return
                $"Patients: {TotalPatients}, " +
                $"Doctors: {TotalDoctors}, " +
                $"Appointments: {TotalAppointments}, " +
                $"Admissions: {CurrentAdmissions}, " +
                $"Revenue: {TotalRevenue:C}";
        }
    }

    public class FinancialReport
    {
        public int NumberOfInvoices { get; set; }
        public int NumberOfPayments { get; set; }

        public decimal TotalBilled { get; set; }
        public decimal TotalCollected { get; set; }
        public decimal OutstandingBalance { get; set; }
        public decimal AverageInvoiceAmount { get; set; }

        public decimal CollectionPercentage =>
            TotalBilled <= 0
                ? 0
                : TotalCollected / TotalBilled * 100;
    }

    public class DepartmentPerformanceReport
    {
        public string DepartmentName { get; set; } = string.Empty;

        public int MaximumCapacity { get; set; }
        public int CurrentOccupancy { get; set; }
        public int AvailableCapacity { get; set; }
        public int DoctorCount { get; set; }
        public int AppointmentCount { get; set; }
        public int AdmissionCount { get; set; }

        public double OccupancyPercentage =>
            MaximumCapacity <= 0
                ? 0
                : (double)CurrentOccupancy / MaximumCapacity * 100;
    }
}
