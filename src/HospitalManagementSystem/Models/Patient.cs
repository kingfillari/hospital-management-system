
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

            bool genderValid = IsValidGender(Gender);

            bool bloodGroupValid =
                string.IsNullOrWhiteSpace(BloodGroup) ||
                IsSupportedBloodGroup(BloodGroup);

            bool birthDateValid =
                DateOfBirth != default &&
                DateOfBirth.Date <= DateTime.Today;

            bool emergencyContactValid =
                (string.IsNullOrWhiteSpace(EmergencyContactName) &&
                 string.IsNullOrWhiteSpace(EmergencyContactPhone))
                ||
                (!string.IsNullOrWhiteSpace(EmergencyContactName) &&
                 !string.IsNullOrWhiteSpace(EmergencyContactPhone));

            bool datesValid =
                RegistrationDate != default &&
                (!UpdatedAt.HasValue ||
                 UpdatedAt.Value != default);

            return annotationsValid &&
                   genderValid &&
                   bloodGroupValid &&
                   birthDateValid &&
                   emergencyContactValid &&
                   datesValid &&
                   Id >= 0;
        }

        public void UpdateContactInformation(
            string phone,
            string email,
            string address)
        {
            string normalizedPhone = phone?.Trim() ?? string.Empty;
            string normalizedEmail = email?.Trim() ?? string.Empty;
            string normalizedAddress = address?.Trim() ?? string.Empty;

            if (!ValidateValue(
                    normalizedPhone,
                    nameof(Phone)) ||
                !ValidateValue(
                    normalizedEmail,
                    nameof(Email)) ||
                !ValidateValue(
                    normalizedAddress,
                    nameof(Address)))
            {
                throw new ArgumentException(
                    "Contact information contains invalid values.");
            }

            // Apply changes only after validation succeeds.
            Phone = normalizedPhone;
            Email = normalizedEmail;
            Address = normalizedAddress;

            UpdatedAt = DateTime.Now;
        }

        public void UpdateEmergencyContact(
            string? name,
            string? phone,
            string? relationship)
        {
            string? normalizedName = NormalizeOptional(name);
            string? normalizedPhone = NormalizeOptional(phone);
            string? normalizedRelationship = NormalizeOptional(relationship);

            if (!ValidateValue(
                    normalizedName,
                    nameof(EmergencyContactName)) ||
                !ValidateValue(
                    normalizedPhone,
                    nameof(EmergencyContactPhone)) ||
                !ValidateValue(
                    normalizedRelationship,
                    nameof(EmergencyContactRelationship)))
            {
                throw new ArgumentException(
                    "Emergency contact information is invalid.");
            }

            bool hasName = !string.IsNullOrWhiteSpace(normalizedName);
            bool hasPhone = !string.IsNullOrWhiteSpace(normalizedPhone);

            if (hasName != hasPhone)
            {
                throw new ArgumentException(
                    "Emergency contact name and phone must be provided together.");
            }

            EmergencyContactName = normalizedName;
            EmergencyContactPhone = normalizedPhone;
            EmergencyContactRelationship = normalizedRelationship;

            UpdatedAt = DateTime.Now;
        }

        public void UpdateMedicalInformation(
            string bloodGroup,
            string allergies,
            string history)
        {
            string normalizedBloodGroup =
                bloodGroup?.Trim().ToUpperInvariant() ?? string.Empty;

            string? normalizedAllergies = NormalizeOptional(allergies);
            string? normalizedHistory = NormalizeOptional(history);

            if (!string.IsNullOrWhiteSpace(normalizedBloodGroup) &&
                !IsSupportedBloodGroup(normalizedBloodGroup))
            {
                throw new ArgumentException(
                    "Invalid blood group.",
                    nameof(bloodGroup));
            }

            if (!ValidateValue(
                    normalizedAllergies,
                    nameof(Allergies)) ||
                !ValidateValue(
                    normalizedHistory,
                    nameof(MedicalHistory)))
            {
                throw new ArgumentException(
                    "Medical information exceeds the allowed length.");
            }

            // Apply changes only after validation succeeds.
            BloodGroup = normalizedBloodGroup;
            Allergies = normalizedAllergies;
            MedicalHistory = normalizedHistory;

            UpdatedAt = DateTime.Now;
        }

        public void UpdatePersonalInformation(
            string firstName,
            string lastName,
            string gender,
            DateTime dateOfBirth)
        {
            string normalizedFirstName = firstName?.Trim() ?? string.Empty;
            string normalizedLastName = lastName?.Trim() ?? string.Empty;
            string normalizedGender = NormalizeGender(gender);

            if (!ValidateValue(
                    normalizedFirstName,
                    nameof(FirstName)) ||
                !ValidateValue(
                    normalizedLastName,
                    nameof(LastName)))
            {
                throw new ArgumentException(
                    "First name and last name must each contain between 2 and 100 characters.");
            }

            if (!IsValidGender(normalizedGender))
            {
                throw new ArgumentException(
                    "Gender must be Male, Female, or Other.",
                    nameof(gender));
            }

            if (dateOfBirth == default ||
                dateOfBirth.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Date of birth cannot be empty or in the future.",
                    nameof(dateOfBirth));
            }

            // Apply changes only after all validation succeeds.
            FirstName = normalizedFirstName;
            LastName = normalizedLastName;
            Gender = normalizedGender;
            DateOfBirth = dateOfBirth;

            UpdatedAt = DateTime.Now;
        }

        public void UpdateNotes(string? notes)
        {
            string? normalizedNotes = NormalizeOptional(notes);

            if (!ValidateValue(normalizedNotes, nameof(Notes)))
            {
                throw new ArgumentException(
                    "Notes cannot exceed 2000 characters.",
                    nameof(notes));
            }

            Notes = normalizedNotes;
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

            BloodGroup =
                BloodGroup?.Trim().ToUpperInvariant() ?? string.Empty;

            EmergencyContactName =
                NormalizeOptional(EmergencyContactName);

            EmergencyContactPhone =
                NormalizeOptional(EmergencyContactPhone);

            EmergencyContactRelationship =
                NormalizeOptional(EmergencyContactRelationship);

            Allergies = NormalizeOptional(Allergies);
            MedicalHistory = NormalizeOptional(MedicalHistory);
            Notes = NormalizeOptional(Notes);
        }

        private bool ValidateValue(object? value, string propertyName)
        {
            var context = new ValidationContext(this)
            {
                MemberName = propertyName
            };

            var results = new List<ValidationResult>();

            return Validator.TryValidateProperty(
                value,
                context,
                results);
        }

        private static string NormalizeGender(string? gender)
        {
            string value = gender?.Trim() ?? string.Empty;

            if (value.Equals(
                    "Male",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Male";
            }

            if (value.Equals(
                    "Female",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Female";
            }

            if (value.Equals(
                    "Other",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Other";
            }

            return value;
        }

        private static bool IsValidGender(string? gender)
        {
            return string.Equals(
                       gender,
                       "Male",
                       StringComparison.OrdinalIgnoreCase)
                   ||
                   string.Equals(
                       gender,
                       "Female",
                       StringComparison.OrdinalIgnoreCase)
                   ||
                   string.Equals(
                       gender,
                       "Other",
                       StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsSupportedBloodGroup(string? bloodGroup)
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
