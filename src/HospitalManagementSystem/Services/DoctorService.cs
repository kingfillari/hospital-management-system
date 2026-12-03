
using System;
using System.Collections.Generic;
using HospitalManagementSystem.Data.Repositories;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public class DoctorService
    {
        private readonly DoctorRepository doctorRepository;
        private readonly DepartmentRepository departmentRepository;

        public DoctorService()
        {
            doctorRepository = new DoctorRepository();
            departmentRepository = new DepartmentRepository();
        }

        public int RegisterDoctor(Doctor doctor)
        {
            ArgumentNullException.ThrowIfNull(doctor);

            ValidateDoctor(doctor);

            if (doctor.DepartmentId <= 0)
                throw new ArgumentException(
                    "A valid department must be selected.");

            Department? department =
                departmentRepository.GetById(doctor.DepartmentId);

            if (department == null || !department.IsActive)
                throw new InvalidOperationException(
                    "The selected department is unavailable.");

            doctor.DepartmentName = department.Name;
            doctor.IsActive = true;
            doctor.IsAvailable = true;
            doctor.JoiningDate = DateTime.UtcNow;

            return doctorRepository.RegisterDoctor(doctor);
        }

        public Doctor? GetDoctor(int doctorId)
        {
            if (doctorId <= 0)
                return null;

            return doctorRepository.GetById(doctorId);
        }

        public Doctor? GetDoctorByNumber(string doctorNumber)
        {
            return doctorRepository.GetByDoctorNumber(doctorNumber);
        }

        public List<Doctor> GetAllDoctors()
        {
            return doctorRepository.GetAll();
        }

        public List<Doctor> GetActiveDoctors()
        {
            return doctorRepository.GetActiveDoctors();
        }

        public List<Doctor> GetAvailableDoctors()
        {
            return doctorRepository.GetAvailableDoctors();
        }

        public List<Doctor> GetDoctorsByDepartment(int departmentId)
        {
            return doctorRepository.GetDoctorsByDepartment(departmentId);
        }

        public List<Doctor> SearchDoctors(string searchTerm)
        {
            return doctorRepository.SearchDoctors(searchTerm);
        }

        public List<Doctor> GetDoctorsBySpecialization(
            string specialization)
        {
            return doctorRepository.GetDoctorsBySpecialization(
                specialization);
        }

        public bool UpdateDoctor(Doctor doctor)
        {
            ArgumentNullException.ThrowIfNull(doctor);

            if (doctor.Id <= 0)
                return false;

            ValidateDoctor(doctor);

            Department? department =
                departmentRepository.GetById(doctor.DepartmentId);

            if (department == null)
                throw new InvalidOperationException(
                    "Selected department does not exist.");

            doctor.DepartmentName = department.Name;
            doctor.UpdatedAt = DateTime.UtcNow;

            return doctorRepository.UpdateDoctor(doctor);
        }

        public bool SetAvailability(int doctorId, bool available)
        {
            if (doctorId <= 0)
                return false;

            Doctor? doctor = doctorRepository.GetById(doctorId);

            if (doctor == null || !doctor.IsActive)
                return false;

            return doctorRepository.SetDoctorAvailability(
                doctorId,
                available);
        }

        public bool ChangeDepartment(
            int doctorId,
            int departmentId)
        {
            Doctor? doctor = doctorRepository.GetById(doctorId);
            Department? department =
                departmentRepository.GetById(departmentId);

            if (doctor == null || department == null || !department.IsActive)
                return false;

            return doctorRepository.ChangeDoctorDepartment(
                doctorId,
                departmentId,
                department.Name);
        }

        public bool DeactivateDoctor(int doctorId)
        {
            return doctorRepository.DeactivateDoctor(doctorId);
        }

        public bool DeleteDoctor(int doctorId)
        {
            return doctorRepository.DeleteDoctor(doctorId);
        }

        public int GetDoctorCount()
        {
            return doctorRepository.GetDoctorCount();
        }

        public int GetAvailableDoctorCount()
        {
            return doctorRepository.GetAvailableDoctorCount();
        }

        public int GetDoctorCountByDepartment(int departmentId)
        {
            return doctorRepository.GetDoctorCountByDepartment(
                departmentId);
        }

        public DoctorStatistics GetStatistics()
        {
            return new DoctorStatistics
            {
                TotalDoctors = doctorRepository.GetDoctorCount(),
                AvailableDoctors =
                    doctorRepository.GetAvailableDoctorCount(),
                ActiveDoctors =
                    doctorRepository.GetActiveDoctors().Count
            };
        }

        private static void ValidateDoctor(Doctor doctor)
        {
            if (!doctor.IsValid())
                throw new ArgumentException(
                    "Doctor information is invalid.");

            if (string.IsNullOrWhiteSpace(doctor.FirstName))
                throw new ArgumentException("Doctor first name is required.");

            if (string.IsNullOrWhiteSpace(doctor.LastName))
                throw new ArgumentException("Doctor last name is required.");

            if (string.IsNullOrWhiteSpace(doctor.Specialization))
                throw new ArgumentException("Specialization is required.");

            if (string.IsNullOrWhiteSpace(doctor.Phone))
                throw new ArgumentException("Phone number is required.");
        }
    }

    public class DoctorStatistics
    {
        public int TotalDoctors { get; set; }
        public int AvailableDoctors { get; set; }
        public int ActiveDoctors { get; set; }

        public int UnavailableDoctors =>
            Math.Max(0, ActiveDoctors - AvailableDoctors);
    }
}
