
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Validators
{
    public class PatientValidator
    {
        private readonly List<string> errors = new();

        private static readonly string[] AllowedGenders =
        {
            "Male",
            "Female",
            "Other"
        };

        private static readonly string[] AllowedBloodGroups =
        {
            "A+",
            "A-",
            "B+",
            "B-",
            "AB+",
            "AB-",
            "O+",
            "O-",
            "Unknown"
        };

        public bool Validate(Patient? patient)
        {
            errors.Clear();

            if (patient == null)
            {
                errors.Add("Patient information is required.");
                return false;
            }

            ValidateFirstName(patient.FirstName);
            ValidateLastName(patient.LastName);
            ValidateGender(patient.Gender);
            ValidateDateOfBirth(patient.DateOfBirth);
            ValidatePhone(patient.Phone);
            ValidateEmail(patient.Email);
            ValidateAddress(patient.Address);
            ValidateBloodGroup(patient.BloodGroup);
            ValidateEmergencyContact(
                patient.EmergencyContactName,
                patient.EmergencyContactPhone);

            ValidateMedicalInformation(
                patient.Allergies,
                patient.MedicalHistory);

            return errors.Count == 0;
        }

        public List<string> GetErrors()
        {
            return new List<string>(errors);
        }

        public string GetErrorMessage()
        {
            return string.Join(Environment.NewLine, errors);
        }

        public bool IsValid(Patient? patient)
        {
            return Validate(patient);
        }

        public void ValidateFirstName(string? firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                errors.Add("First name is required.");
                return;
            }

            if (firstName.Trim().Length < 2)
                errors.Add("First name must contain at least 2 characters.");

            if (firstName.Trim().Length > 50)
                errors.Add("First name cannot exceed 50 characters.");

            if (!Regex.IsMatch(
                firstName.Trim(),
                @"^[\p{L}][\p{L}\s'-]*$"))
            {
                errors.Add("First name contains invalid characters.");
            }
        }

        public void ValidateLastName(string? lastName)
        {
            if (string.IsNullOrWhiteSpace(lastName))
            {
                errors.Add("Last name is required.");
                return;
            }

            if (lastName.Trim().Length < 2 ||
                lastName.Trim().Length > 50)
            {
                errors.Add("Last name must contain 2 to 50 characters.");
            }

            if (!Regex.IsMatch(
                lastName.Trim(),
                @"^[\p{L}][\p{L}\s'-]*$"))
            {
                errors.Add("Last name contains invalid characters.");
            }
        }

        public void ValidateGender(string? gender)
        {
            if (string.IsNullOrWhiteSpace(gender))
            {
                errors.Add("Gender is required.");
                return;
            }

            bool valid = Array.Exists(
                AllowedGenders,
                value => value.Equals(
                    gender.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (!valid)
                errors.Add("Select a valid gender.");
        }

        public void ValidateDateOfBirth(DateTime dateOfBirth)
        {
            if (dateOfBirth == DateTime.MinValue)
            {
                errors.Add("Date of birth is required.");
                return;
            }

            if (dateOfBirth.Date > DateTime.Today)
                errors.Add("Date of birth cannot be in the future.");

            if (dateOfBirth.Date < DateTime.Today.AddYears(-130))
                errors.Add("Date of birth is outside the supported range.");
        }

        public void ValidatePhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                errors.Add("Phone number is required.");
                return;
            }

            string normalized = Regex.Replace(phone, @"[\s()-]", "");

            if (!Regex.IsMatch(normalized, @"^\+?[0-9]{7,15}$"))
                errors.Add("Enter a valid phone number.");
        }

        public void ValidateEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return;

            if (email.Length > 254 ||
                !Regex.IsMatch(
                    email.Trim(),
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errors.Add("Enter a valid email address.");
            }
        }

        public void ValidateAddress(string? address)
        {
            if (string.IsNullOrWhiteSpace(address))
            {
                errors.Add("Patient address is required.");
                return;
            }

            if (address.Trim().Length > 250)
                errors.Add("Address cannot exceed 250 characters.");
        }

        public void ValidateBloodGroup(string? bloodGroup)
        {
            if (string.IsNullOrWhiteSpace(bloodGroup))
            {
                errors.Add("Blood group is required.");
                return;
            }

            bool valid = Array.Exists(
                AllowedBloodGroups,
                value => value.Equals(
                    bloodGroup.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (!valid)
                errors.Add("Select a valid blood group.");
        }

        public void ValidateEmergencyContact(
            string? contactName,
            string? contactPhone)
        {
            if (string.IsNullOrWhiteSpace(contactName) &&
                string.IsNullOrWhiteSpace(contactPhone))
                return;

            if (string.IsNullOrWhiteSpace(contactName))
                errors.Add("Emergency contact name is required.");

            if (string.IsNullOrWhiteSpace(contactPhone))
            {
                errors.Add("Emergency contact phone is required.");
                return;
            }

            string normalized =
                Regex.Replace(contactPhone, @"[\s()-]", "");

            if (!Regex.IsMatch(normalized, @"^\+?[0-9]{7,15}$"))
                errors.Add("Emergency contact phone is invalid.");
        }

        public void ValidateMedicalInformation(
            string? allergies,
            string? medicalHistory)
        {
            if (allergies?.Length > 2000)
                errors.Add("Allergies information is too long.");

            if (medicalHistory?.Length > 5000)
                errors.Add("Medical history information is too long.");
        }

        public void ClearErrors()
        {
            errors.Clear();
        }
    }
}
