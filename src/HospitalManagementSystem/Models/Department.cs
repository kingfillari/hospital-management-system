
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 2)]
        public string DepartmentNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(120, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        public int? HeadDoctorId { get; set; }

        [StringLength(120)]
        public string? HeadDoctorName { get; set; }

        [Range(0, int.MaxValue)]
        public int MaximumCapacity { get; set; }

        [Range(0, int.MaxValue)]
        public int CurrentOccupancy { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        public Department()
        {
        }

        public Department(string number, string name, string location)
        {
            DepartmentNumber = number?.Trim() ?? string.Empty;
            Name = name?.Trim() ?? string.Empty;
            Location = location?.Trim() ?? string.Empty;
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
            return IsActive &&
                   MaximumCapacity > 0 &&
                   CurrentOccupancy >= 0 &&
                   CurrentOccupancy < MaximumCapacity;
        }

        public bool IsValid()
        {
            NormalizeFields();

            var validationContext = new ValidationContext(this);
            var validationResults = new List<ValidationResult>();

            bool annotationsValid = Validator.TryValidateObject(
                this,
                validationContext,
                validationResults,
                validateAllProperties: true);

            bool headDoctorValid =
                (!HeadDoctorId.HasValue &&
                 string.IsNullOrWhiteSpace(HeadDoctorName)) ||
                (HeadDoctorId.HasValue &&
                 HeadDoctorId.Value > 0 &&
                 !string.IsNullOrWhiteSpace(HeadDoctorName));

            return annotationsValid &&
                   headDoctorValid &&
                   MaximumCapacity >= 0 &&
                   CurrentOccupancy >= 0 &&
                   CurrentOccupancy <= MaximumCapacity &&
                   (Id >= 0);
        }

        public void AssignHeadDoctor(int doctorId, string doctorName)
        {
            if (doctorId <= 0)
                throw new ArgumentException(
                    "Invalid doctor ID.", nameof(doctorId));

            if (string.IsNullOrWhiteSpace(doctorName))
                throw new ArgumentException(
                    "Doctor name is required.", nameof(doctorName));

            if (doctorName.Trim().Length > 120)
                throw new ArgumentException(
                    "Doctor name cannot exceed 120 characters.");

            HeadDoctorId = doctorId;
            HeadDoctorName = doctorName.Trim();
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
            if (!IsActive)
                throw new InvalidOperationException(
                    "Cannot register occupancy in an inactive department.");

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
            if (capacity < 0)
                throw new ArgumentException(
                    "Capacity cannot be negative.", nameof(capacity));

            if (capacity < CurrentOccupancy)
                throw new ArgumentException(
                    "Capacity cannot be lower than current occupancy.");

            MaximumCapacity = capacity;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateDetails(
            string name,
            string location,
            string description,
            string phone,
            string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Department name is required.");

            if (name.Trim().Length < 2 || name.Trim().Length > 120)
                throw new ArgumentException(
                    "Department name must contain between 2 and 120 characters.");

            Name = name.Trim();
            Location = location?.Trim() ?? string.Empty;
            Description = description?.Trim() ?? string.Empty;
            Phone = phone?.Trim() ?? string.Empty;
            Email = email?.Trim() ?? string.Empty;

            if (!IsValid())
                throw new ArgumentException(
                    "Department details contain invalid information.");

            UpdatedAt = DateTime.Now;
        }

        public void Deactivate()
        {
            if (CurrentOccupancy > 0)
                throw new InvalidOperationException(
                    "A department with admitted patients cannot be deactivated.");

            IsActive = false;
            UpdatedAt = DateTime.Now;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.Now;
        }

        public void NormalizeFields()
        {
            DepartmentNumber = DepartmentNumber?.Trim() ?? string.Empty;
            Name = Name?.Trim() ?? string.Empty;
            Description = Description?.Trim() ?? string.Empty;
            Location = Location?.Trim() ?? string.Empty;
            Phone = Phone?.Trim() ?? string.Empty;
            Email = Email?.Trim() ?? string.Empty;

            HeadDoctorName = string.IsNullOrWhiteSpace(HeadDoctorName)
                ? null
                : HeadDoctorName.Trim();

            Notes = string.IsNullOrWhiteSpace(Notes)
                ? null
                : Notes.Trim();
        }

        public override string ToString()
        {
            return $"{DepartmentNumber} - {Name}";
        }
    }
}
