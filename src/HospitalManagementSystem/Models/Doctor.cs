
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 2)]
        public string DoctorNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Specialization { get; set; } = string.Empty;

        [StringLength(150)]
        public string Qualification { get; set; } = string.Empty;

        [StringLength(100)]
        public string LicenseNumber { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        [StringLength(120)]
        public string DepartmentName { get; set; } = string.Empty;

        [StringLength(15)]
        public string Gender { get; set; } = string.Empty;

        public DateTime JoiningDate { get; set; } = DateTime.Today;

        public bool IsAvailable { get; set; } = true;

        public bool IsActive { get; set; } = true;

        [Range(typeof(decimal), "0", "1000000000")]
        public decimal ConsultationFee { get; set; }

        [StringLength(3000)]
        public string? Biography { get; set; }

        [StringLength(200)]
        public string? WorkingDays { get; set; }

        [StringLength(100)]
        public string? WorkingHours { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public Doctor()
        {
        }

        public Doctor(
            string doctorNumber,
            string firstName,
            string lastName,
            string specialization,
            int departmentId)
        {
            DoctorNumber = doctorNumber?.Trim() ?? string.Empty;
            FirstName = firstName?.Trim() ?? string.Empty;
            LastName = lastName?.Trim() ?? string.Empty;
            Specialization = specialization?.Trim() ?? string.Empty;
            DepartmentId = departmentId;

            JoiningDate = DateTime.Today;
            CreatedAt = DateTime.Now;
            IsActive = true;
            IsAvailable = true;
        }

        public string FullName => $"{FirstName} {LastName}".Trim();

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

            bool genderValid =
                string.IsNullOrWhiteSpace(Gender) ||
                Gender.Equals("Male", StringComparison.OrdinalIgnoreCase) ||
                Gender.Equals("Female", StringComparison.OrdinalIgnoreCase) ||
                Gender.Equals("Other", StringComparison.OrdinalIgnoreCase);

            bool joiningDateValid =
                JoiningDate != default &&
                JoiningDate.Date <= DateTime.Today;

            bool availabilityValid = IsActive || !IsAvailable;

            bool departmentValid = DepartmentId > 0;

            return annotationsValid &&
                   genderValid &&
                   joiningDateValid &&
                   availabilityValid &&
                   departmentValid &&
                   ConsultationFee >= 0 &&
                   Id >= 0;
        }

        public void UpdateDepartment(int departmentId, string name)
        {
            if (departmentId <= 0)
                throw new ArgumentException(
                    "Invalid department ID.", nameof(departmentId));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Department name is required.", nameof(name));

            if (name.Trim().Length > 120)
                throw new ArgumentException(
                    "Department name cannot exceed 120 characters.");

            DepartmentId = departmentId;
            DepartmentName = name.Trim();
            UpdatedAt = DateTime.Now;
        }

        public void UpdatePersonalInformation(
            string firstName,
            string lastName,
            string specialization,
            string qualification)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required.");

            if (string.IsNullOrWhiteSpace(specialization))
                throw new ArgumentException("Specialization is required.");

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Specialization = specialization.Trim();
            Qualification = qualification?.Trim() ?? string.Empty;

            if (!ValidateProperty(nameof(FirstName)) ||
                !ValidateProperty(nameof(LastName)) ||
                !ValidateProperty(nameof(Specialization)) ||
                !ValidateProperty(nameof(Qualification)))
            {
                throw new ArgumentException(
                    "Doctor information contains invalid values.");
            }

            UpdatedAt = DateTime.Now;
        }

        public void UpdateContactInformation(string phone, string email)
        {
            Phone = phone?.Trim() ?? string.Empty;
            Email = email?.Trim() ?? string.Empty;

            if (!ValidateProperty(nameof(Phone)) ||
                !ValidateProperty(nameof(Email)))
            {
                throw new ArgumentException(
                    "Invalid phone number or email address.");
            }

            UpdatedAt = DateTime.Now;
        }

        public void UpdateLicense(string licenseNumber)
        {
            if (licenseNumber?.Trim().Length > 100)
                throw new ArgumentException(
                    "License number cannot exceed 100 characters.");

            LicenseNumber = licenseNumber?.Trim() ?? string.Empty;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateWorkingSchedule(string workingDays, string workingHours)
        {
            if (workingDays?.Trim().Length > 200)
                throw new ArgumentException(
                    "Working days cannot exceed 200 characters.");

            if (workingHours?.Trim().Length > 100)
                throw new ArgumentException(
                    "Working hours cannot exceed 100 characters.");

            WorkingDays = NormalizeOptional(workingDays);
            WorkingHours = NormalizeOptional(workingHours);

            UpdatedAt = DateTime.Now;
        }

        public void UpdateBiography(string? biography)
        {
            if (biography?.Trim().Length > 3000)
                throw new ArgumentException(
                    "Biography cannot exceed 3000 characters.");

            Biography = NormalizeOptional(biography);
            UpdatedAt = DateTime.Now;
        }

        public void SetAvailability(bool available)
        {
            if (available && !IsActive)
                throw new InvalidOperationException(
                    "An inactive doctor cannot be marked available.");

            IsAvailable = available;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateConsultationFee(decimal fee)
        {
            if (fee < 0)
                throw new ArgumentException(
                    "Consultation fee cannot be negative.", nameof(fee));

            ConsultationFee = fee;
            UpdatedAt = DateTime.Now;
        }

        public void Deactivate()
        {
            IsActive = false;
            IsAvailable = false;
            UpdatedAt = DateTime.Now;
        }

        public void Activate()
        {
            IsActive = true;
            IsAvailable = true;
            UpdatedAt = DateTime.Now;
        }

        public void NormalizeFields()
        {
            DoctorNumber = DoctorNumber?.Trim() ?? string.Empty;
            FirstName = FirstName?.Trim() ?? string.Empty;
            LastName = LastName?.Trim() ?? string.Empty;
            Specialization = Specialization?.Trim() ?? string.Empty;
            Qualification = Qualification?.Trim() ?? string.Empty;
            LicenseNumber = LicenseNumber?.Trim() ?? string.Empty;
            Phone = Phone?.Trim() ?? string.Empty;
            Email = Email?.Trim() ?? string.Empty;
            DepartmentName = DepartmentName?.Trim() ?? string.Empty;

            Gender = NormalizeGender(Gender);

            Biography = NormalizeOptional(Biography);
            WorkingDays = NormalizeOptional(WorkingDays);
            WorkingHours = NormalizeOptional(WorkingHours);
        }

        private bool ValidateProperty(string propertyName)
        {
            var context = new ValidationContext(this)
            {
                MemberName = propertyName
            };

            var results = new List<ValidationResult>();

            object? value = GetType()
                .GetProperty(propertyName)?
                .GetValue(this);

            return Validator.TryValidateProperty(
                value,
                context,
                results);
        }

        private static string NormalizeGender(string? gender)
        {
            string value = gender?.Trim() ?? string.Empty;

            if (value.Equals("male", StringComparison.OrdinalIgnoreCase))
                return "Male";

            if (value.Equals("female", StringComparison.OrdinalIgnoreCase))
                return "Female";

            if (value.Equals("other", StringComparison.OrdinalIgnoreCase))
                return "Other";

            return value;
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        public string GetProfessionalSummary()
        {
            return $"{DoctorNumber} - Dr. {FullName}, {Specialization}";
        }

        public override string ToString()
        {
            return $"Dr. {FullName} - {Specialization}";
        }
    }
}
