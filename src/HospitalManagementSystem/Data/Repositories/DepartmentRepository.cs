
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories
{
    public class DepartmentRepository : JsonRepository<Department>
    {
        public DepartmentRepository() : base("Departments")
        {
        }

        public int CreateDepartment(Department department)
        {
            ArgumentNullException.ThrowIfNull(department);

            if (!department.IsValid())
                throw new ArgumentException(
                    "Department information is invalid.");

            if (DepartmentNameExists(department.Name))
                throw new InvalidOperationException(
                    "Department name already exists.");

            return Insert(department);
        }

        public Department? GetByDepartmentNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return null;

            return FindFirst(department =>
                string.Equals(
                    department.DepartmentNumber,
                    number.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public Department? GetByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return FindFirst(department =>
                string.Equals(
                    department.Name,
                    name.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool DepartmentNameExists(string name)
        {
            return GetByName(name) != null;
        }

        public List<Department> GetActiveDepartments()
        {
            return Find(department => department.IsActive);
        }

        public List<Department> SearchDepartments(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            string term = searchTerm.Trim().ToLowerInvariant();

            return Find(department =>
                (department.Name ?? "").ToLowerInvariant().Contains(term) ||
                (department.DepartmentNumber ?? "").ToLowerInvariant().Contains(term) ||
                (department.Location ?? "").ToLowerInvariant().Contains(term) ||
                (department.Description ?? "").ToLowerInvariant().Contains(term));
        }

        public bool UpdateDepartment(Department department)
        {
            ArgumentNullException.ThrowIfNull(department);

            if (department.Id <= 0 || !department.IsValid())
                return false;

            var existing = GetByName(department.Name);

            if (existing != null && existing.Id != department.Id)
                throw new InvalidOperationException(
                    "Another department already uses this name.");

            return Update(department.Id, department);
        }

        public bool AssignDepartmentHead(
            int departmentId,
            int doctorId,
            string doctorName)
        {
            var department = GetById(departmentId);

            if (department == null)
                return false;

            department.AssignHeadDoctor(doctorId, doctorName);

            return Update(departmentId, department);
        }

        public bool RemoveDepartmentHead(int departmentId)
        {
            var department = GetById(departmentId);

            if (department == null)
                return false;

            department.RemoveHeadDoctor();

            return Update(departmentId, department);
        }

        public bool RegisterPatientOccupancy(int departmentId)
        {
            var department = GetById(departmentId);

            if (department == null ||
                !department.HasAvailableCapacity())
                return false;

            department.RegisterOccupancy();

            return Update(departmentId, department);
        }

        public bool ReleasePatientOccupancy(int departmentId)
        {
            var department = GetById(departmentId);

            if (department == null ||
                department.CurrentOccupancy <= 0)
                return false;

            department.ReleaseOccupancy();

            return Update(departmentId, department);
        }

        public List<Department> GetDepartmentsWithAvailableCapacity()
        {
            return Find(department =>
                department.IsActive &&
                department.HasAvailableCapacity());
        }

        public List<Department> GetFullDepartments()
        {
            return Find(department =>
                department.CurrentOccupancy >=
                department.MaximumCapacity);
        }

        public int GetDepartmentCount()
        {
            return Count();
        }

        public int GetActiveDepartmentCount()
        {
            return GetActiveDepartments().Count;
        }

        public int GetTotalHospitalCapacity()
        {
            return GetAll().Sum(
                department => department.MaximumCapacity);
        }

        public int GetTotalOccupancy()
        {
            return GetAll().Sum(
                department => department.CurrentOccupancy);
        }

        public bool DeleteDepartment(int departmentId)
        {
            var department = GetById(departmentId);

            if (department == null)
                return false;

            if (department.CurrentOccupancy > 0)
                throw new InvalidOperationException(
                    "Cannot delete a department with registered occupancy.");

            return Delete(departmentId);
        }
    }
}
