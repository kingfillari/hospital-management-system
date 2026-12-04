
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        private const decimal MaximumConsultationFee = 1000000000m;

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
                Gender == "Male" ||
                Gender == "Female" ||
                Gender == "Other";

            bool joiningDateValid =
                JoiningDate != default &&
                JoiningDate.Date <= DateTime.Today;

            bool availabilityValid = IsActive || !IsAvailable;

            bool departmentValid = DepartmentId > 0;

            bool timestampsValid =
                CreatedAt != default &&
                (UpdatedAt == null ||
                 UpdatedAt.Value >= CreatedAt);

            return annotationsValid &&
                   genderValid &&
                   joiningDateValid &&
                   availabilityValid &&
                   departmentValid &&
                   ConsultationFee >= 0 &&
                   ConsultationFee <= MaximumConsultationFee &&
                   Id >= 0 &&
                   timestampsValid;
        }

        public void UpdateDepartment(int departmentId, string name)
        {
            if (departmentId <= 0)
                throw new ArgumentException(
                    "Invalid department ID.", nameof(departmentId));

            string normalizedName = name?.Trim() ?? string.Empty;

            if (normalizedName.Length == 0)
                throw new ArgumentException(
                    "Department name is required.", nameof(name));

            if (normalizedName.Length > 120)
                throw new ArgumentException(
                    "Department name cannot exceed 120 characters.");

            DepartmentId = departmentId;
            DepartmentName = normalizedName;
            UpdatedAt = DateTime.Now;
        }

        public void UpdatePersonalInformation(
            string firstName,
            string lastName,
            string specialization,
            string qualification)
        {
            string normalizedFirstName = firstName?.Trim() ?? string.Empty;
            string normalizedLastName = lastName?.Trim() ?? string.Empty;
            string normalizedSpecialization =
                specialization?.Trim() ?? string.Empty;
            string normalizedQualification =
                qualification?.Trim() ?? string.Empty;

            ValidateString(
                normalizedFirstName,
                nameof(FirstName),
                2,
                100);

            ValidateString(
                normalizedLastName,
                nameof(LastName),
                2,
                100);

            ValidateString(
                normalizedSpecialization,
                nameof(Specialization),
                2,
                100);

            ValidateString(
                normalizedQualification,
                nameof(Qualification),
                0,
                150);

            FirstName = normalizedFirstName;
            LastName = normalizedLastName;
            Specialization = normalizedSpecialization;
            Qualification = normalizedQualification;

            UpdatedAt = DateTime.Now;
        }

        public void UpdateContactInformation(string phone, string email)
        {
            string normalizedPhone = phone?.Trim() ?? string.Empty;
            string normalizedEmail = email?.Trim() ?? string.Empty;

            ValidatePropertyValue(
                nameof(Phone),
                normalizedPhone);

            ValidatePropertyValue(
                nameof(Email),
                normalizedEmail);

            Phone = normalizedPhone;
            Email = normalizedEmail;

            UpdatedAt = DateTime.Now;
        }

        public void UpdateLicense(string licenseNumber)
        {
            string normalizedLicense =
                licenseNumber?.Trim() ?? string.Empty;

            if (normalizedLicense.Length > 100)
                throw new ArgumentException(
                    "License number cannot exceed 100 characters.",
                    nameof(licenseNumber));

            LicenseNumber = normalizedLicense;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateWorkingSchedule(
            string workingDays,
            string workingHours)
        {
            string normalizedDays =
                NormalizeOptional(workingDays) ?? string.Empty;

            string normalizedHours =
                NormalizeOptional(workingHours) ?? string.Empty;

            if (normalizedDays.Length > 200)
                throw new ArgumentException(
                    "Working days cannot exceed 200 characters.");

            if (normalizedHours.Length > 100)
                throw new ArgumentException(
                    "Working hours cannot exceed 100 characters.");

            WorkingDays = NormalizeOptional(normalizedDays);
            WorkingHours = NormalizeOptional(normalizedHours);

            UpdatedAt = DateTime.Now;
        }

        public void UpdateBiography(string? biography)
        {
            string? normalizedBiography = NormalizeOptional(biography);

            if (normalizedBiography?.Length > 3000)
                throw new ArgumentException(
                    "Biography cannot exceed 3000 characters.");

            Biography = normalizedBiography;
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
            if (fee < 0 || fee > MaximumConsultationFee)
                throw new ArgumentOutOfRangeException(
                    nameof(fee),
                    $"Consultation fee must be between 0 and {MaximumConsultationFee}.");

            ConsultationFee = fee;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateJoiningDate(DateTime joiningDate)
        {
            if (joiningDate == default ||
                joiningDate.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Joining date cannot be empty or in the future.",
                    nameof(joiningDate));
            }

            JoiningDate = joiningDate.Date;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateGender(string? gender)
        {
            string normalizedGender = NormalizeGender(gender);

            if (!string.IsNullOrWhiteSpace(normalizedGender) &&
                normalizedGender != "Male" &&
                normalizedGender != "Female" &&
                normalizedGender != "Other")
            {
                throw new ArgumentException(
                    "Gender must be Male, Female, Other, or empty.",
                    nameof(gender));
            }

            Gender = normalizedGender;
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

        private static void ValidateString(
            string value,
            string propertyName,
            int minimumLength,
            int maximumLength)
        {
            if (value.Length < minimumLength ||
                value.Length > maximumLength)
            {
                throw new ArgumentException(
                    $"{propertyName} must contain between " +
                    $"{minimumLength} and {maximumLength} characters.",
                    propertyName);
            }
        }

        private void ValidatePropertyValue(
            string propertyName,
            object value)
        {
            var context = new ValidationContext(this)
            {
                MemberName = propertyName
            };

            var results = new List<ValidationResult>();

            if (!Validator.TryValidateProperty(
                    value,
                    context,
                    results))
            {
                string error = results.Count > 0
                    ? results[0].ErrorMessage ?? "Invalid value."
                    : "Invalid value.";

                throw new ArgumentException(error, propertyName);
            }
        }

        private static string NormalizeGender(string? gender)
        {
            string value = gender?.Trim() ?? string.Empty;

            if (value.Equals(
                "male",
                StringComparison.OrdinalIgnoreCase))
                return "Male";

            if (value.Equals(
                "female",
                StringComparison.OrdinalIgnoreCase))
                return "Female";

            if (value.Equals(
                "other",
                StringComparison.OrdinalIgnoreCase))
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
