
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
                 string.IsNullOrWhiteSpace(HeadDoctorName))
                ||
                (HeadDoctorId.HasValue &&
                 HeadDoctorId.Value > 0 &&
                 !string.IsNullOrWhiteSpace(HeadDoctorName));

            bool capacityValid =
                MaximumCapacity >= 0 &&
                CurrentOccupancy >= 0 &&
                CurrentOccupancy <= MaximumCapacity;

            bool datesValid =
                CreatedAt != default &&
                (!UpdatedAt.HasValue ||
                 UpdatedAt.Value != default);

            return annotationsValid &&
                   headDoctorValid &&
                   capacityValid &&
                   datesValid &&
                   Id >= 0;
        }

        public void AssignHeadDoctor(int doctorId, string doctorName)
        {
            if (doctorId <= 0)
            {
                throw new ArgumentException(
                    "Invalid doctor ID.",
                    nameof(doctorId));
            }

            if (string.IsNullOrWhiteSpace(doctorName))
            {
                throw new ArgumentException(
                    "Doctor name is required.",
                    nameof(doctorName));
            }

            string normalizedName = doctorName.Trim();

            if (normalizedName.Length > 120)
            {
                throw new ArgumentException(
                    "Doctor name cannot exceed 120 characters.",
                    nameof(doctorName));
            }

            HeadDoctorId = doctorId;
            HeadDoctorName = normalizedName;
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
            {
                throw new InvalidOperationException(
                    "Cannot register occupancy in an inactive department.");
            }

            if (!HasAvailableCapacity())
            {
                throw new InvalidOperationException(
                    "Department has reached its capacity.");
            }

            CurrentOccupancy++;
            UpdatedAt = DateTime.Now;
        }

        public void ReleaseOccupancy()
        {
            if (CurrentOccupancy <= 0)
            {
                throw new InvalidOperationException(
                    "Department occupancy cannot be negative.");
            }

            CurrentOccupancy--;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateCapacity(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentException(
                    "Capacity cannot be negative.",
                    nameof(capacity));
            }

            if (capacity < CurrentOccupancy)
            {
                throw new ArgumentException(
                    "Capacity cannot be lower than current occupancy.",
                    nameof(capacity));
            }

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
            {
                throw new ArgumentException(
                    "Department name is required.",
                    nameof(name));
            }

            string normalizedName = name.Trim();
            string normalizedLocation = location?.Trim() ?? string.Empty;
            string normalizedDescription = description?.Trim() ?? string.Empty;
            string normalizedPhone = phone?.Trim() ?? string.Empty;
            string normalizedEmail = email?.Trim() ?? string.Empty;

            if (normalizedName.Length < 2 ||
                normalizedName.Length > 120)
            {
                throw new ArgumentException(
                    "Department name must contain between 2 and 120 characters.",
                    nameof(name));
            }

            if (normalizedLocation.Length > 100)
            {
                throw new ArgumentException(
                    "Location cannot exceed 100 characters.",
                    nameof(location));
            }

            if (normalizedDescription.Length > 500)
            {
                throw new ArgumentException(
                    "Description cannot exceed 500 characters.",
                    nameof(description));
            }

            if (normalizedPhone.Length > 20)
            {
                throw new ArgumentException(
                    "Phone cannot exceed 20 characters.",
                    nameof(phone));
            }

            if (normalizedEmail.Length > 150)
            {
                throw new ArgumentException(
                    "Email cannot exceed 150 characters.",
                    nameof(email));
            }

            // Validate optional phone and email before changing this object.
            if (!string.IsNullOrWhiteSpace(normalizedPhone) &&
                !new PhoneAttribute().IsValid(normalizedPhone))
            {
                throw new ArgumentException(
                    "Enter a valid phone number.",
                    nameof(phone));
            }

            if (!string.IsNullOrWhiteSpace(normalizedEmail) &&
                !new EmailAddressAttribute().IsValid(normalizedEmail))
            {
                throw new ArgumentException(
                    "Enter a valid email address.",
                    nameof(email));
            }

            // Apply changes only after all validation succeeds.
            Name = normalizedName;
            Location = normalizedLocation;
            Description = normalizedDescription;
            Phone = normalizedPhone;
            Email = normalizedEmail;

            UpdatedAt = DateTime.Now;
        }

        public void UpdateNotes(string? notes)
        {
            if (notes?.Length > 2000)
            {
                throw new ArgumentException(
                    "Notes cannot exceed 2000 characters.",
                    nameof(notes));
            }

            Notes = string.IsNullOrWhiteSpace(notes)
                ? null
                : notes.Trim();

            UpdatedAt = DateTime.Now;
        }

        public void Deactivate()
        {
            if (CurrentOccupancy > 0)
            {
                throw new InvalidOperationException(
                    "A department with admitted patients cannot be deactivated.");
            }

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
