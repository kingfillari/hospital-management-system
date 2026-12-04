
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
            {
                throw new ArgumentException(
                    "Department information is invalid.",
                    nameof(department));
            }

            if (DepartmentNameExists(department.Name))
            {
                throw new InvalidOperationException(
                    "Department name already exists.");
            }

            if (DepartmentNumberExists(department.DepartmentNumber))
            {
                throw new InvalidOperationException(
                    "Department number already exists.");
            }

            return Insert(department);
        }

        public Department? GetByDepartmentNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return null;

            string normalizedNumber = number.Trim();

            return FindFirst(department =>
                string.Equals(
                    department.DepartmentNumber,
                    normalizedNumber,
                    StringComparison.OrdinalIgnoreCase));
        }

        public Department? GetByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            string normalizedName = name.Trim();

            return FindFirst(department =>
                string.Equals(
                    department.Name,
                    normalizedName,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool DepartmentNameExists(string name)
        {
            return GetByName(name) != null;
        }

        public bool DepartmentNumberExists(string number)
        {
            return GetByDepartmentNumber(number) != null;
        }

        public List<Department> GetActiveDepartments()
        {
            return Find(department => department.IsActive);
        }

        public List<Department> SearchDepartments(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            string term = searchTerm.Trim();

            return Find(department =>
                ContainsText(department.Name, term) ||
                ContainsText(department.DepartmentNumber, term) ||
                ContainsText(department.Location, term) ||
                ContainsText(department.Description, term));
        }

        public bool UpdateDepartment(Department department)
        {
            ArgumentNullException.ThrowIfNull(department);

            if (department.Id <= 0 || !department.IsValid())
                return false;

            Department? existingDepartment = GetById(department.Id);

            if (existingDepartment == null)
                return false;

            Department? departmentWithSameName =
                GetByName(department.Name);

            if (departmentWithSameName != null &&
                departmentWithSameName.Id != department.Id)
            {
                throw new InvalidOperationException(
                    "Another department already uses this name.");
            }

            if (!string.IsNullOrWhiteSpace(department.DepartmentNumber))
            {
                Department? departmentWithSameNumber =
                    GetByDepartmentNumber(department.DepartmentNumber);

                if (departmentWithSameNumber != null &&
                    departmentWithSameNumber.Id != department.Id)
                {
                    throw new InvalidOperationException(
                        "Another department already uses this department number.");
                }
            }

            return Update(department.Id, department);
        }

        public bool AssignDepartmentHead(
            int departmentId,
            int doctorId,
            string doctorName)
        {
            if (departmentId <= 0 ||
                doctorId <= 0 ||
                string.IsNullOrWhiteSpace(doctorName))
            {
                return false;
            }

            Department? department = GetById(departmentId);

            if (department == null || !department.IsActive)
                return false;

            department.AssignHeadDoctor(
                doctorId,
                doctorName.Trim());

            return Update(departmentId, department);
        }

        public bool RemoveDepartmentHead(int departmentId)
        {
            if (departmentId <= 0)
                return false;

            Department? department = GetById(departmentId);

            if (department == null)
                return false;

            department.RemoveHeadDoctor();

            return Update(departmentId, department);
        }

        public bool RegisterPatientOccupancy(int departmentId)
        {
            if (departmentId <= 0)
                return false;

            Department? department = GetById(departmentId);

            if (department == null ||
                !department.IsActive ||
                !department.HasAvailableCapacity())
            {
                return false;
            }

            department.RegisterOccupancy();

            return Update(departmentId, department);
        }

        public bool ReleasePatientOccupancy(int departmentId)
        {
            if (departmentId <= 0)
                return false;

            Department? department = GetById(departmentId);

            if (department == null ||
                department.CurrentOccupancy <= 0)
            {
                return false;
            }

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
            if (departmentId <= 0)
                return false;

            Department? department = GetById(departmentId);

            if (department == null)
                return false;

            if (department.CurrentOccupancy > 0)
            {
                throw new InvalidOperationException(
                    "Cannot delete a department with registered occupancy.");
            }

            return Delete(departmentId);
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
