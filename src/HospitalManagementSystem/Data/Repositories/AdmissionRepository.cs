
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
            {
                throw new ArgumentException(
                    "Admission information is invalid.",
                    nameof(admission));
            }

            if (AdmissionNumberExists(admission.AdmissionNumber))
            {
                throw new InvalidOperationException(
                    "Admission number already exists.");
            }

            if (admission.IsCurrentlyAdmitted() &&
                BedIsOccupied(admission.BedNumber))
            {
                throw new InvalidOperationException(
                    "The selected bed is already occupied.");
            }

            return Insert(admission);
        }

        public Admission? GetByAdmissionNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return null;

            string normalizedNumber = number.Trim();

            return FindFirst(admission =>
                string.Equals(
                    admission.AdmissionNumber,
                    normalizedNumber,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool AdmissionNumberExists(string number)
        {
            return GetByAdmissionNumber(number) != null;
        }

        public List<Admission> GetByPatient(int patientId)
        {
            if (patientId <= 0)
                return new List<Admission>();

            return Find(admission =>
                admission.PatientId == patientId);
        }

        public List<Admission> GetByDepartment(int departmentId)
        {
            if (departmentId <= 0)
                return new List<Admission>();

            return Find(admission =>
                admission.DepartmentId == departmentId);
        }

        public List<Admission> GetByDoctor(int doctorId)
        {
            if (doctorId <= 0)
                return new List<Admission>();

            return Find(admission =>
                admission.DoctorId == doctorId);
        }

        public List<Admission> GetCurrentAdmissions()
        {
            return Find(admission =>
                admission.IsCurrentlyAdmitted())
                .OrderBy(admission => admission.AdmissionDate)
                .ToList();
        }

        public List<Admission> GetAdmissionsByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return new List<Admission>();

            string normalizedStatus = status.Trim();

            return Find(admission =>
                string.Equals(
                    admission.Status,
                    normalizedStatus,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Admission> SearchAdmissions(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return GetAll();

            string search = term.Trim();

            return Find(admission =>
                ContainsText(admission.AdmissionNumber, search) ||
                ContainsText(admission.PatientName, search) ||
                ContainsText(admission.DepartmentName, search) ||
                ContainsText(admission.BedNumber, search) ||
                ContainsText(admission.DoctorName, search) ||
                ContainsText(admission.Status, search));
        }

        public bool UpdateAdmission(Admission admission)
        {
            ArgumentNullException.ThrowIfNull(admission);

            if (admission.Id <= 0 || !admission.IsValid())
                return false;

            Admission? existingAdmission = GetById(admission.Id);

            if (existingAdmission == null)
                return false;

            Admission? duplicate =
                GetByAdmissionNumber(admission.AdmissionNumber);

            if (duplicate != null && duplicate.Id != admission.Id)
            {
                throw new InvalidOperationException(
                    "Another admission already uses this admission number.");
            }

            if (admission.IsCurrentlyAdmitted() &&
                BedIsOccupied(admission.BedNumber, admission.Id))
            {
                throw new InvalidOperationException(
                    "The selected bed is already occupied.");
            }

            return Update(admission.Id, admission);
        }

        public bool DischargePatient(
            int admissionId,
            string dischargeSummary)
        {
            if (admissionId <= 0 ||
                string.IsNullOrWhiteSpace(dischargeSummary))
            {
                return false;
            }

            Admission? admission = GetById(admissionId);

            if (admission == null ||
                !admission.IsCurrentlyAdmitted())
            {
                return false;
            }

            admission.Discharge(dischargeSummary.Trim());

            return Update(admissionId, admission);
        }

        public bool AssignDoctor(
            int admissionId,
            int doctorId,
            string doctorName)
        {
            if (admissionId <= 0 ||
                doctorId <= 0 ||
                string.IsNullOrWhiteSpace(doctorName))
            {
                return false;
            }

            Admission? admission = GetById(admissionId);

            if (admission == null ||
                !admission.IsCurrentlyAdmitted())
            {
                return false;
            }

            admission.AssignDoctor(
                doctorId,
                doctorName.Trim());

            return Update(admissionId, admission);
        }

        public bool BedIsOccupied(string bedNumber)
        {
            return BedIsOccupied(bedNumber, 0);
        }

        private bool BedIsOccupied(
            string bedNumber,
            int excludedAdmissionId)
        {
            if (string.IsNullOrWhiteSpace(bedNumber))
                return false;

            string normalizedBedNumber = bedNumber.Trim();

            return Find(admission =>
                admission.Id != excludedAdmissionId &&
                string.Equals(
                    admission.BedNumber?.Trim(),
                    normalizedBedNumber,
                    StringComparison.OrdinalIgnoreCase) &&
                admission.IsCurrentlyAdmitted())
                .Any();
        }

        public List<Admission> GetAdmissionsBetween(
            DateTime startDate,
            DateTime endDate)
        {
            if (endDate.Date < startDate.Date)
            {
                throw new ArgumentException(
                    "End date cannot be earlier than start date.");
            }

            return Find(admission =>
                admission.AdmissionDate.Date >= startDate.Date &&
                admission.AdmissionDate.Date <= endDate.Date)
                .OrderBy(admission => admission.AdmissionDate)
                .ToList();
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
            if (admissionId <= 0)
                return false;

            Admission? admission = GetById(admissionId);

            if (admission == null)
                return false;

            if (admission.IsCurrentlyAdmitted())
            {
                throw new InvalidOperationException(
                    "Cannot delete an active admission. Discharge the patient first.");
            }

            return Delete(admissionId);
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
