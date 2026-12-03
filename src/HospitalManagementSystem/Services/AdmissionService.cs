
using System;
using System.Collections.Generic;
using HospitalManagementSystem.Data.Repositories;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public class AdmissionService
    {
        private readonly AdmissionRepository admissionRepository;
        private readonly PatientRepository patientRepository;
        private readonly DoctorRepository doctorRepository;
        private readonly DepartmentRepository departmentRepository;

        public AdmissionService()
        {
            admissionRepository = new AdmissionRepository();
            patientRepository = new PatientRepository();
            doctorRepository = new DoctorRepository();
            departmentRepository = new DepartmentRepository();
        }

        public int AdmitPatient(Admission admission)
        {
            ArgumentNullException.ThrowIfNull(admission);

            ValidateAdmission(admission);

            Patient? patient =
                patientRepository.GetById(admission.PatientId);

            Department? department =
                departmentRepository.GetById(admission.DepartmentId);

            if (patient == null || !patient.IsActive)
                throw new InvalidOperationException(
                    "Patient does not exist or is inactive.");

            if (department == null || !department.IsActive)
                throw new InvalidOperationException(
                    "Selected department is unavailable.");

            if (!department.HasAvailableCapacity())
                throw new InvalidOperationException(
                    "Department has no available capacity.");

            admission.PatientName = patient.FullName;
            admission.DepartmentName = department.Name;
            admission.AdmissionDate = DateTime.Now;
            admission.Status = "Admitted";

            // DoctorId is nullable, so check it before using it.
            if (admission.DoctorId.HasValue &&
                admission.DoctorId.Value > 0)
            {
                Doctor? doctor =
                    doctorRepository.GetById(admission.DoctorId.Value);

                if (doctor == null || !doctor.IsActive)
                    throw new InvalidOperationException(
                        "Selected doctor is unavailable.");

                admission.DoctorName = doctor.FullName;
            }

            int admissionId =
                admissionRepository.CreateAdmission(admission);

            try
            {
                if (!departmentRepository.RegisterPatientOccupancy(
                    department.Id))
                {
                    throw new InvalidOperationException(
                        "Could not reserve department capacity.");
                }

                return admissionId;
            }
            catch
            {
                admissionRepository.DeleteAdmission(admissionId);
                throw;
            }
        }

        public Admission? GetAdmission(int admissionId)
        {
            if (admissionId <= 0)
                return null;

            return admissionRepository.GetById(admissionId);
        }

        public List<Admission> GetAllAdmissions()
        {
            return admissionRepository.GetAll();
        }

        public List<Admission> GetCurrentAdmissions()
        {
            return admissionRepository.GetCurrentAdmissions();
        }

        public List<Admission> GetAdmissionsByPatient(int patientId)
        {
            return admissionRepository.GetByPatient(patientId);
        }

        public List<Admission> GetAdmissionsByDepartment(int departmentId)
        {
            return admissionRepository.GetByDepartment(departmentId);
        }

        public List<Admission> SearchAdmissions(string term)
        {
            return admissionRepository.SearchAdmissions(term);
        }

        public bool AssignDoctor(int admissionId, int doctorId)
        {
            if (admissionId <= 0 || doctorId <= 0)
                return false;

            Doctor? doctor = doctorRepository.GetById(doctorId);

            Admission? admission =
                admissionRepository.GetById(admissionId);

            if (doctor == null || admission == null || !doctor.IsActive)
                return false;

            if (doctor.DepartmentId != admission.DepartmentId)
                throw new InvalidOperationException(
                    "Doctor must belong to the admission department.");

            return admissionRepository.AssignDoctor(
                admissionId,
                doctor.Id,
                doctor.FullName);
        }

        public bool DischargePatient(
            int admissionId,
            string dischargeSummary)
        {
            if (admissionId <= 0)
                return false;

            if (string.IsNullOrWhiteSpace(dischargeSummary))
                throw new ArgumentException(
                    "Discharge summary is required.");

            Admission? admission =
                admissionRepository.GetById(admissionId);

            if (admission == null)
                return false;

            // IsCurrentlyAdmitted is a method.
            if (!admission.IsCurrentlyAdmitted())
                return false;

            bool discharged =
                admissionRepository.DischargePatient(
                    admissionId,
                    dischargeSummary.Trim());

            if (!discharged)
                return false;

            bool occupancyReleased =
                departmentRepository.ReleasePatientOccupancy(
                    admission.DepartmentId);

            if (!occupancyReleased)
                throw new InvalidOperationException(
                    "Patient was discharged, but department occupancy " +
                    "could not be updated. Review department records.");

            return true;
        }

        public bool UpdateAdmission(Admission admission)
        {
            ArgumentNullException.ThrowIfNull(admission);

            if (admission.Id <= 0 || !admission.IsValid())
                return false;

            admission.UpdatedAt = DateTime.UtcNow;

            return admissionRepository.UpdateAdmission(admission);
        }

        public bool DeleteAdmission(int admissionId)
        {
            if (admissionId <= 0)
                return false;

            Admission? admission =
                admissionRepository.GetById(admissionId);

            if (admission == null)
                return false;

            if (admission.IsCurrentlyAdmitted())
                throw new InvalidOperationException(
                    "Discharge the patient before deleting the admission.");

            return admissionRepository.DeleteAdmission(admissionId);
        }

        public int GetAdmissionCount()
        {
            return admissionRepository.GetAdmissionCount();
        }

        public int GetCurrentAdmissionCount()
        {
            return admissionRepository.GetCurrentAdmissionCount();
        }

        public int GetDischargedAdmissionCount()
        {
            return admissionRepository.GetDischargedAdmissionCount();
        }

        public AdmissionStatistics GetStatistics()
        {
            return new AdmissionStatistics
            {
                TotalAdmissions = GetAdmissionCount(),
                CurrentAdmissions = GetCurrentAdmissionCount(),
                DischargedAdmissions =
                    GetDischargedAdmissionCount()
            };
        }

        private static void ValidateAdmission(Admission admission)
        {
            if (!admission.IsValid())
                throw new ArgumentException(
                    "Admission information is invalid.");

            if (admission.PatientId <= 0)
                throw new ArgumentException("A patient is required.");

            if (admission.DepartmentId <= 0)
                throw new ArgumentException("A department is required.");

            if (string.IsNullOrWhiteSpace(admission.BedNumber))
                throw new ArgumentException("A bed number is required.");

            if (string.IsNullOrWhiteSpace(admission.AdmissionReason))
                throw new ArgumentException("Admission reason is required.");
        }
    }

    public class AdmissionStatistics
    {
        public int TotalAdmissions { get; set; }

        public int CurrentAdmissions { get; set; }

        public int DischargedAdmissions { get; set; }

        public int OtherAdmissions =>
            Math.Max(
                0,
                TotalAdmissions -
                CurrentAdmissions -
                DischargedAdmissions);
    }
}
