
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories
{
    public class DoctorRepository : JsonRepository<Doctor>
    {
        public DoctorRepository() : base("Doctors")
        {
        }

        public int RegisterDoctor(Doctor doctor)
        {
            ArgumentNullException.ThrowIfNull(doctor);

            if (!doctor.IsValid())
                throw new ArgumentException("Doctor information is invalid.");

            if (DoctorNumberExists(doctor.DoctorNumber))
                throw new InvalidOperationException(
                    "Doctor number already exists.");

            return Insert(doctor);
        }

        public Doctor? GetByDoctorNumber(string doctorNumber)
        {
            if (string.IsNullOrWhiteSpace(doctorNumber))
                return null;

            return FindFirst(doctor =>
                string.Equals(
                    doctor.DoctorNumber,
                    doctorNumber.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool DoctorNumberExists(string doctorNumber)
        {
            return GetByDoctorNumber(doctorNumber) != null;
        }

        public Doctor? GetByLicenseNumber(string licenseNumber)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
                return null;

            return FindFirst(doctor =>
                string.Equals(
                    doctor.LicenseNumber,
                    licenseNumber.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public Doctor? GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return FindFirst(doctor =>
                string.Equals(
                    doctor.Email,
                    email.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Doctor> GetActiveDoctors()
        {
            return Find(doctor => doctor.IsActive);
        }

        public List<Doctor> GetAvailableDoctors()
        {
            return Find(doctor =>
                doctor.IsActive && doctor.IsAvailable);
        }

        public List<Doctor> GetDoctorsByDepartment(int departmentId)
        {
            return Find(doctor =>
                doctor.DepartmentId == departmentId);
        }

        public List<Doctor> GetDoctorsBySpecialization(
            string specialization)
        {
            if (string.IsNullOrWhiteSpace(specialization))
                return new List<Doctor>();

            return Find(doctor =>
                string.Equals(
                    doctor.Specialization,
                    specialization,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Doctor> SearchDoctors(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            string term = searchTerm.Trim().ToLowerInvariant();

            return Find(doctor =>
                (doctor.FirstName ?? "").ToLowerInvariant().Contains(term) ||
                (doctor.LastName ?? "").ToLowerInvariant().Contains(term) ||
                (doctor.DoctorNumber ?? "").ToLowerInvariant().Contains(term) ||
                (doctor.Specialization ?? "").ToLowerInvariant().Contains(term) ||
                (doctor.DepartmentName ?? "").ToLowerInvariant().Contains(term) ||
                (doctor.Phone ?? "").ToLowerInvariant().Contains(term));
        }

        public bool UpdateDoctor(Doctor doctor)
        {
            ArgumentNullException.ThrowIfNull(doctor);

            if (doctor.Id <= 0 || !doctor.IsValid())
                return false;

            var existing = GetByDoctorNumber(doctor.DoctorNumber);

            if (existing != null && existing.Id != doctor.Id)
                throw new InvalidOperationException(
                    "Doctor number is already assigned.");

            return Update(doctor.Id, doctor);
        }

        public bool SetDoctorAvailability(int doctorId, bool available)
        {
            var doctor = GetById(doctorId);

            if (doctor == null)
                return false;

            doctor.SetAvailability(available);

            return Update(doctorId, doctor);
        }

        public bool ChangeDoctorDepartment(
            int doctorId,
            int departmentId,
            string departmentName)
        {
            var doctor = GetById(doctorId);

            if (doctor == null)
                return false;

            doctor.UpdateDepartment(departmentId, departmentName);

            return Update(doctorId, doctor);
        }

        public bool DeactivateDoctor(int doctorId)
        {
            var doctor = GetById(doctorId);

            if (doctor == null)
                return false;

            doctor.Deactivate();

            return Update(doctorId, doctor);
        }

        public bool DeleteDoctor(int doctorId)
        {
            return Delete(doctorId);
        }

        public int GetDoctorCount()
        {
            return Count();
        }

        public int GetAvailableDoctorCount()
        {
            return GetAvailableDoctors().Count;
        }

        public int GetDoctorCountByDepartment(int departmentId)
        {
            return GetDoctorsByDepartment(departmentId).Count;
        }

        public List<Doctor> GetDoctorsWithHighestConsultationFee(int count)
        {
            if (count <= 0)
                return new List<Doctor>();

            return GetAll()
                .OrderByDescending(doctor => doctor.ConsultationFee)
                .Take(count)
                .ToList();
        }
    }
}
