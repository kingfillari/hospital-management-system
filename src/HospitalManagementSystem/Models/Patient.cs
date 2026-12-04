
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 2)]
        public string PatientNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string Gender { get; set; } = string.Empty;

        public DateTime DateOfBirth { get; set; }

        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [StringLength(250)]
        public string Address { get; set; } = string.Empty;

        [StringLength(10)]
        public string BloodGroup { get; set; } = string.Empty;

        [StringLength(120)]
        public string? EmergencyContactName { get; set; }

        [Phone]
        [StringLength(20)]
        public string? EmergencyContactPhone { get; set; }

        [StringLength(50)]
        public string? EmergencyContactRelationship { get; set; }

        [StringLength(2000)]
        public string? Allergies { get; set; }

        [StringLength(4000)]
        public string? MedicalHistory { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public DateTime? UpdatedAt { get; set; }

        public Patient()
        {
        }

        public Patient(
            string patientNumber,
            string firstName,
            string lastName,
            string gender,
            DateTime dateOfBirth)
        {
            PatientNumber = patientNumber?.Trim() ?? string.Empty;
            FirstName = firstName?.Trim() ?? string.Empty;
            LastName = lastName?.Trim() ?? string.Empty;
            Gender = NormalizeGender(gender);
            DateOfBirth = dateOfBirth;
            RegistrationDate = DateTime.Now;
            IsActive = true;
        }

        public string FullName
        {
            get
            {
                return $"{FirstName} {LastName}".Trim();
            }
        }

        public int Age
        {
            get
            {
                if (DateOfBirth == default ||
                    DateOfBirth.Date > DateTime.Today)
                {
                    return 0;
                }

                DateTime today = DateTime.Today;
                int age = today.Year - DateOfBirth.Year;

                if (DateOfBirth.Date > today.AddYears(-age))
                    age--;

                return age;
            }
        }

        public bool IsAdult()
        {
            return DateOfBirth != default &&
                   DateOfBirth.Date <= DateTime.Today &&
                   Age >= 18;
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

            bool genderValid =
                string.Equals(Gender, "Male",
                    StringComparison.OrdinalIgnoreCase) ||
                string.Equals(Gender, "Female",
                    StringComparison.OrdinalIgnoreCase) ||
                string.Equals(Gender, "Other",
                    StringComparison.OrdinalIgnoreCase);

            bool bloodGroupValid =
                string.IsNullOrWhiteSpace(BloodGroup) ||
                IsSupportedBloodGroup(BloodGroup);

            bool birthDateValid =
                DateOfBirth != default &&
                DateOfBirth.Date <= DateTime.Today;

            bool emergencyContactValid =
                !string.IsNullOrWhiteSpace(EmergencyContactPhone) ||
                string.IsNullOrWhiteSpace(EmergencyContactName);

            return annotationsValid &&
                   genderValid &&
                   bloodGroupValid &&
                   birthDateValid &&
                   emergencyContactValid &&
                   Id >= 0;
        }

        public void UpdateContactInformation(
            string phone,
            string email,
            string address)
        {
            Phone = phone?.Trim() ?? string.Empty;
            Email = email?.Trim() ?? string.Empty;
            Address = address?.Trim() ?? string.Empty;

            if (!ValidateProperty(nameof(Phone)) ||
                !ValidateProperty(nameof(Email)) ||
                !ValidateProperty(nameof(Address)))
            {
                throw new ArgumentException(
                    "Contact information contains invalid values.");
            }

            UpdatedAt = DateTime.Now;
        }

        public void UpdateEmergencyContact(
            string? name,
            string? phone,
            string? relationship)
        {
            EmergencyContactName = NormalizeOptional(name);
            EmergencyContactPhone = NormalizeOptional(phone);
            EmergencyContactRelationship = NormalizeOptional(relationship);

            if (!ValidateProperty(nameof(EmergencyContactName)) ||
                !ValidateProperty(nameof(EmergencyContactPhone)) ||
                !ValidateProperty(nameof(EmergencyContactRelationship)))
            {
                throw new ArgumentException(
                    "Emergency contact information is invalid.");
            }

            if (!string.IsNullOrWhiteSpace(EmergencyContactName) &&
                string.IsNullOrWhiteSpace(EmergencyContactPhone))
            {
                throw new ArgumentException(
                    "Emergency contact phone is required when a contact name is provided.");
            }

            UpdatedAt = DateTime.Now;
        }

        public void UpdateMedicalInformation(
            string bloodGroup,
            string allergies,
            string history)
        {
            BloodGroup = bloodGroup?.Trim().ToUpperInvariant() ?? string.Empty;
            Allergies = NormalizeOptional(allergies);
            MedicalHistory = NormalizeOptional(history);

            if (!IsSupportedBloodGroup(BloodGroup) &&
                !string.IsNullOrWhiteSpace(BloodGroup))
            {
                throw new ArgumentException("Invalid blood group.");
            }

            if (!ValidateProperty(nameof(Allergies)) ||
                !ValidateProperty(nameof(MedicalHistory)))
            {
                throw new ArgumentException(
                    "Medical information exceeds the allowed length.");
            }

            UpdatedAt = DateTime.Now;
        }

        public void UpdatePersonalInformation(
            string firstName,
            string lastName,
            string gender,
            DateTime dateOfBirth)
        {
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException(
                    "First name and last name are required.");
            }

            if (dateOfBirth == default ||
                dateOfBirth.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Date of birth cannot be in the future.");
            }

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            Gender = NormalizeGender(gender);
            DateOfBirth = dateOfBirth;

            if (!ValidateProperty(nameof(FirstName)) ||
                !ValidateProperty(nameof(LastName)) ||
                !ValidateProperty(nameof(Gender)))
            {
                throw new ArgumentException(
                    "Personal information contains invalid values.");
            }

            if (!IsValidGender(Gender))
                throw new ArgumentException("Invalid gender.");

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

        public void NormalizeFields()
        {
            PatientNumber = PatientNumber?.Trim() ?? string.Empty;
            FirstName = FirstName?.Trim() ?? string.Empty;
            LastName = LastName?.Trim() ?? string.Empty;
            Gender = NormalizeGender(Gender);
            Phone = Phone?.Trim() ?? string.Empty;
            Email = Email?.Trim() ?? string.Empty;
            Address = Address?.Trim() ?? string.Empty;
            BloodGroup = BloodGroup?.Trim().ToUpperInvariant() ?? string.Empty;

            EmergencyContactName = NormalizeOptional(EmergencyContactName);
            EmergencyContactPhone = NormalizeOptional(EmergencyContactPhone);
            EmergencyContactRelationship =
                NormalizeOptional(EmergencyContactRelationship);

            Allergies = NormalizeOptional(Allergies);
            MedicalHistory = NormalizeOptional(MedicalHistory);
            Notes = NormalizeOptional(Notes);
        }

        private bool ValidateProperty(string propertyName)
        {
            var context = new ValidationContext(this)
            {
                MemberName = propertyName
            };

            var results = new List<ValidationResult>();

            return Validator.TryValidateProperty(
                GetPropertyValue(propertyName),
                context,
                results);
        }

        private object? GetPropertyValue(string propertyName)
        {
            return GetType().GetProperty(propertyName)?.GetValue(this);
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

        private static bool IsValidGender(string gender)
        {
            return gender == "Male" ||
                   gender == "Female" ||
                   gender == "Other";
        }

        private static bool IsSupportedBloodGroup(string bloodGroup)
        {
            string[] supportedGroups =
            {
                "A+", "A-",
                "B+", "B-",
                "AB+", "AB-",
                "O+", "O-"
            };

            foreach (string group in supportedGroups)
            {
                if (string.Equals(
                    bloodGroup,
                    group,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        public string GetPatientSummary()
        {
            return $"{PatientNumber} | {FullName} | Age: {Age} | {Gender}";
        }

        public override string ToString()
        {
            return $"{PatientNumber} - {FullName}";
        }
    }
}
