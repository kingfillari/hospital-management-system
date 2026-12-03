
using System;
using System.Collections.Generic;
using HospitalManagementSystem.Data.Repositories;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public class DepartmentService
    {
        private readonly DepartmentRepository departmentRepository;
        private readonly DoctorRepository doctorRepository;

        public DepartmentService()
        {
            departmentRepository = new DepartmentRepository();
            doctorRepository = new DoctorRepository();
        }

        public int CreateDepartment(Department department)
        {
            ArgumentNullException.ThrowIfNull(department);

            ValidateDepartment(department);

            department.CurrentOccupancy = 0;
            department.IsActive = true;
            department.CreatedAt = DateTime.UtcNow;

            return departmentRepository.CreateDepartment(department);
        }

        public Department? GetDepartment(int departmentId)
        {
            if (departmentId <= 0)
                return null;

            return departmentRepository.GetById(departmentId);
        }

        public Department? GetDepartmentByName(string name)
        {
            return departmentRepository.GetByName(name);
        }

        public List<Department> GetAllDepartments()
        {
            return departmentRepository.GetAll();
        }

        public List<Department> GetActiveDepartments()
        {
            return departmentRepository.GetActiveDepartments();
        }

        public List<Department> SearchDepartments(string term)
        {
            return departmentRepository.SearchDepartments(term);
        }

        public bool UpdateDepartment(Department department)
        {
            ArgumentNullException.ThrowIfNull(department);

            if (department.Id <= 0)
                return false;

            ValidateDepartment(department);

            department.UpdatedAt = DateTime.UtcNow;

            return departmentRepository.UpdateDepartment(department);
        }

        public bool AssignHeadDoctor(int departmentId, int doctorId)
        {
            Department? department =
                departmentRepository.GetById(departmentId);

            Doctor? doctor = doctorRepository.GetById(doctorId);

            if (department == null || doctor == null)
                return false;

            if (!department.IsActive || !doctor.IsActive)
                return false;

            if (doctor.DepartmentId != departmentId)
                throw new InvalidOperationException(
                    "The doctor must belong to this department.");

            return departmentRepository.AssignDepartmentHead(
                departmentId,
                doctorId,
                doctor.FullName);
        }

        public bool RemoveHeadDoctor(int departmentId)
        {
            return departmentRepository.RemoveDepartmentHead(departmentId);
        }

        public bool RegisterOccupancy(int departmentId)
        {
            Department? department =
                departmentRepository.GetById(departmentId);

            if (department == null)
                return false;

            if (!department.HasAvailableCapacity())
                throw new InvalidOperationException(
                    "Department has reached maximum capacity.");

            return departmentRepository.RegisterPatientOccupancy(
                departmentId);
        }

        public bool ReleaseOccupancy(int departmentId)
        {
            Department? department =
                departmentRepository.GetById(departmentId);

            if (department == null || department.CurrentOccupancy <= 0)
                return false;

            return departmentRepository.ReleasePatientOccupancy(
                departmentId);
        }

        public List<Department> GetDepartmentsWithAvailableCapacity()
        {
            return departmentRepository
                .GetDepartmentsWithAvailableCapacity();
        }

        public List<Department> GetFullDepartments()
        {
            return departmentRepository.GetFullDepartments();
        }

        public bool DeleteDepartment(int departmentId)
        {
            return departmentRepository.DeleteDepartment(departmentId);
        }

        public int GetDepartmentCount()
        {
            return departmentRepository.GetDepartmentCount();
        }

        public int GetActiveDepartmentCount()
        {
            return departmentRepository.GetActiveDepartmentCount();
        }

        public int GetTotalHospitalCapacity()
        {
            return departmentRepository.GetTotalHospitalCapacity();
        }

        public int GetTotalOccupancy()
        {
            return departmentRepository.GetTotalOccupancy();
        }

        public DepartmentStatistics GetStatistics()
        {
            int capacity = GetTotalHospitalCapacity();
            int occupancy = GetTotalOccupancy();

            return new DepartmentStatistics
            {
                TotalDepartments = GetDepartmentCount(),
                ActiveDepartments = GetActiveDepartmentCount(),
                TotalCapacity = capacity,
                CurrentOccupancy = occupancy,
                AvailableCapacity = Math.Max(0, capacity - occupancy)
            };
        }

        private static void ValidateDepartment(Department department)
        {
            if (!department.IsValid())
                throw new ArgumentException(
                    "Department information is invalid.");

            if (string.IsNullOrWhiteSpace(department.Name))
                throw new ArgumentException("Department name is required.");

            if (department.MaximumCapacity <= 0)
                throw new ArgumentException(
                    "Department capacity must be greater than zero.");

            if (department.CurrentOccupancy < 0 ||
                department.CurrentOccupancy > department.MaximumCapacity)
                throw new ArgumentException(
                    "Department occupancy is outside its capacity.");
        }
    }

    public class DepartmentStatistics
    {
        public int TotalDepartments { get; set; }
        public int ActiveDepartments { get; set; }
        public int TotalCapacity { get; set; }
        public int CurrentOccupancy { get; set; }
        public int AvailableCapacity { get; set; }

        public double OccupancyPercentage =>
            TotalCapacity == 0
                ? 0
                : (double)CurrentOccupancy / TotalCapacity * 100;
    }
}
