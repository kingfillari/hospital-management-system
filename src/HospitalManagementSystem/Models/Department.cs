
using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string DepartmentNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(120, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        public int? HeadDoctorId { get; set; }

        public string? HeadDoctorName { get; set; }

        public int MaximumCapacity { get; set; }

        public int CurrentOccupancy { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public string? Notes { get; set; }

        public Department()
        {
        }

        public Department(string number, string name, string location)
        {
            DepartmentNumber = number;
            Name = name;
            Location = location;
            CreatedAt = DateTime.Now;
            IsActive = true;
        }

        public int AvailableCapacity
        {
            get
            {
                return Math.Max(0, MaximumCapacity - CurrentOccupancy);
            }
        }

        public bool HasAvailableCapacity()
        {
            return MaximumCapacity > 0 &&
                   CurrentOccupancy < MaximumCapacity;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(DepartmentNumber) &&
                   !string.IsNullOrWhiteSpace(Name) &&
                   MaximumCapacity >= 0 &&
                   CurrentOccupancy >= 0 &&
                   CurrentOccupancy <= MaximumCapacity;
        }

        public void AssignHeadDoctor(int doctorId, string doctorName)
        {
            if (doctorId <= 0)
                throw new ArgumentException("Invalid doctor ID.");

            HeadDoctorId = doctorId;
            HeadDoctorName = doctorName;
            UpdatedAt = DateTime.Now;
        }

        public void RemoveHeadDoctor()
        {
            HeadDoctorId = null;
            HeadDoctorName = null;
            UpdatedAt = DateTime.Now;
        }

        public void RegisterOccupancy()
        {
            if (!HasAvailableCapacity())
                throw new InvalidOperationException(
                    "Department has reached its capacity.");

            CurrentOccupancy++;
            UpdatedAt = DateTime.Now;
        }

        public void ReleaseOccupancy()
        {
            if (CurrentOccupancy <= 0)
                throw new InvalidOperationException(
                    "Department occupancy cannot be negative.");

            CurrentOccupancy--;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateCapacity(int capacity)
        {
            if (capacity < CurrentOccupancy)
                throw new ArgumentException(
                    "Capacity cannot be lower than current occupancy.");

            MaximumCapacity = capacity;
            UpdatedAt = DateTime.Now;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.Now;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return DepartmentNumber + " - " + Name;
        }
    }
}
