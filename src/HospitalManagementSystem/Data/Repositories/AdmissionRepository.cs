
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories
{
    public class AdmissionRepository : JsonRepository<Admission>
    {
        public AdmissionRepository() : base("Admissions")
        {
        }

        public int CreateAdmission(Admission admission)
        {
            ArgumentNullException.ThrowIfNull(admission);

            if (!admission.IsValid())
                throw new ArgumentException(
                    "Admission information is invalid.");

            if (AdmissionNumberExists(admission.AdmissionNumber))
                throw new InvalidOperationException(
                    "Admission number already exists.");

            if (BedIsOccupied(admission.BedNumber))
                throw new InvalidOperationException(
                    "The selected bed is already occupied.");

            return Insert(admission);
        }

        public Admission? GetByAdmissionNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return null;

            return FindFirst(admission =>
                string.Equals(
                    admission.AdmissionNumber,
                    number.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool AdmissionNumberExists(string number)
        {
            return GetByAdmissionNumber(number) != null;
        }

        public List<Admission> GetByPatient(int patientId)
        {
            return Find(admission =>
                admission.PatientId == patientId);
        }

        public List<Admission> GetByDepartment(int departmentId)
        {
            return Find(admission =>
                admission.DepartmentId == departmentId);
        }

        public List<Admission> GetByDoctor(int doctorId)
        {
            return Find(admission =>
                admission.DoctorId == doctorId);
        }

        public List<Admission> GetCurrentAdmissions()
        {
            return Find(admission =>
                admission.IsCurrentlyAdmitted());
        }

        public List<Admission> GetAdmissionsByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return new List<Admission>();

            return Find(admission =>
                string.Equals(
                    admission.Status,
                    status,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Admission> SearchAdmissions(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();

            string search = term.Trim().ToLowerInvariant();

            return Find(admission =>
                (admission.AdmissionNumber ?? "").ToLowerInvariant().Contains(search) ||
                (admission.PatientName ?? "").ToLowerInvariant().Contains(search) ||
                (admission.DepartmentName ?? "").ToLowerInvariant().Contains(search) ||
                (admission.BedNumber ?? "").ToLowerInvariant().Contains(search) ||
                (admission.DoctorName ?? "").ToLowerInvariant().Contains(search));
        }

        public bool UpdateAdmission(Admission admission)
        {
            ArgumentNullException.ThrowIfNull(admission);

            if (admission.Id <= 0 || !admission.IsValid())
                return false;

            var occupied = FindFirst(existing =>
                existing.Id != admission.Id &&
                existing.BedNumber == admission.BedNumber &&
                existing.IsCurrentlyAdmitted());

            if (occupied != null && admission.IsCurrentlyAdmitted())
                throw new InvalidOperationException(
                    "The selected bed is already occupied.");

            return Update(admission.Id, admission);
        }

        public bool DischargePatient(
            int admissionId,
            string dischargeSummary)
        {
            var admission = GetById(admissionId);

            if (admission == null)
                return false;

            admission.Discharge(dischargeSummary);

            return Update(admissionId, admission);
        }

        public bool AssignDoctor(
            int admissionId,
            int doctorId,
            string doctorName)
        {
            var admission = GetById(admissionId);

            if (admission == null)
                return false;

            admission.AssignDoctor(doctorId, doctorName);

            return Update(admissionId, admission);
        }

        public bool BedIsOccupied(string bedNumber)
        {
            if (string.IsNullOrWhiteSpace(bedNumber))
                return false;

            return Find(admission =>
                admission.BedNumber == bedNumber &&
                admission.IsCurrentlyAdmitted()).Any();
        }

        public List<Admission> GetAdmissionsBetween(
            DateTime startDate,
            DateTime endDate)
        {
            if (endDate < startDate)
                throw new ArgumentException("Invalid date range.");

            return Find(admission =>
                admission.AdmissionDate.Date >= startDate.Date &&
                admission.AdmissionDate.Date <= endDate.Date);
        }

        public int GetAdmissionCount()
        {
            return Count();
        }

        public int GetCurrentAdmissionCount()
        {
            return GetCurrentAdmissions().Count;
        }

        public int GetDischargedAdmissionCount()
        {
            return GetAdmissionsByStatus("Discharged").Count;
        }

        public bool DeleteAdmission(int admissionId)
        {
            return Delete(admissionId);
        }
    }
}
