
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Validators
{
    public class DoctorValidator
    {
        private readonly List<string> errors = new();

        public bool Validate(Doctor? doctor)
        {
            errors.Clear();

            if (doctor == null)
            {
                errors.Add("Doctor information is required.");
                return false;
            }

            ValidateFirstName(doctor.FirstName);
            ValidateLastName(doctor.LastName);
            ValidateSpecialization(doctor.Specialization);
            ValidateQualification(doctor.Qualification);
            ValidateLicenseNumber(doctor.LicenseNumber);
            ValidatePhone(doctor.Phone);
            ValidateEmail(doctor.Email);
            ValidateDepartment(doctor.DepartmentId);
            ValidateConsultationFee(doctor.ConsultationFee);
            ValidateJoiningDate(doctor.JoiningDate);
            ValidateWorkingSchedule(
                doctor.WorkingDays,
                doctor.WorkingHours);

            return errors.Count == 0;
        }

        public bool IsValid(Doctor? doctor)
        {
            return Validate(doctor);
        }

        public List<string> GetErrors()
        {
            return new List<string>(errors);
        }

        public string GetErrorMessage()
        {
            return string.Join(Environment.NewLine, errors);
        }

        public void ValidateFirstName(string? firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                errors.Add("Doctor first name is required.");
                return;
            }

            if (firstName.Trim().Length < 2 ||
                firstName.Trim().Length > 50)
            {
                errors.Add(
                    "First name must contain between 2 and 50 characters.");
            }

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
                errors.Add("Doctor last name is required.");
                return;
            }

            if (lastName.Trim().Length < 2 ||
                lastName.Trim().Length > 50)
            {
                errors.Add(
                    "Last name must contain between 2 and 50 characters.");
            }

            if (!Regex.IsMatch(
                lastName.Trim(),
                @"^[\p{L}][\p{L}\s'-]*$"))
            {
                errors.Add("Last name contains invalid characters.");
            }
        }

        public void ValidateSpecialization(string? specialization)
        {
            if (string.IsNullOrWhiteSpace(specialization))
            {
                errors.Add("Doctor specialization is required.");
                return;
            }

            if (specialization.Trim().Length > 100)
                errors.Add("Specialization cannot exceed 100 characters.");
        }

        public void ValidateQualification(string? qualification)
        {
            if (string.IsNullOrWhiteSpace(qualification))
            {
                errors.Add("Doctor qualification is required.");
                return;
            }

            if (qualification.Trim().Length > 150)
                errors.Add("Qualification cannot exceed 150 characters.");
        }

        public void ValidateLicenseNumber(string? licenseNumber)
        {
            if (string.IsNullOrWhiteSpace(licenseNumber))
            {
                errors.Add("Professional license number is required.");
                return;
            }

            if (licenseNumber.Trim().Length < 3 ||
                licenseNumber.Trim().Length > 50)
            {
                errors.Add("Professional license number is invalid.");
            }
        }

        public void ValidatePhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
            {
                errors.Add("Doctor phone number is required.");
                return;
            }

            string normalized = Regex.Replace(phone, @"[\s()-]", "");

            if (!Regex.IsMatch(normalized, @"^\+?[0-9]{7,15}$"))
                errors.Add("Enter a valid doctor phone number.");
        }

        public void ValidateEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                errors.Add("Doctor email is required.");
                return;
            }

            if (email.Length > 254 ||
                !Regex.IsMatch(
                    email.Trim(),
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errors.Add("Enter a valid doctor email address.");
            }
        }

        public void ValidateDepartment(int departmentId)
        {
            if (departmentId <= 0)
                errors.Add("Select a valid department.");
        }

        public void ValidateConsultationFee(decimal fee)
        {
            if (fee < 0)
                errors.Add("Consultation fee cannot be negative.");

            if (fee > 10000000)
                errors.Add("Consultation fee exceeds the allowed limit.");
        }

        public void ValidateJoiningDate(DateTime joiningDate)
        {
            if (joiningDate == DateTime.MinValue)
            {
                errors.Add("Doctor joining date is required.");
                return;
            }

            if (joiningDate.Date > DateTime.Today)
                errors.Add("Joining date cannot be in the future.");

            if (joiningDate.Date < DateTime.Today.AddYears(-70))
                errors.Add("Joining date is outside the supported range.");
        }

        public void ValidateWorkingSchedule(
            string? workingDays,
            string? workingHours)
        {
            if (string.IsNullOrWhiteSpace(workingDays))
                errors.Add("Doctor working days are required.");

            if (string.IsNullOrWhiteSpace(workingHours))
                errors.Add("Doctor working hours are required.");

            if (workingDays?.Length > 200)
                errors.Add("Working days information is too long.");

            if (workingHours?.Length > 100)
                errors.Add("Working hours information is too long.");
        }

        public void ClearErrors()
        {
            errors.Clear();
        }
    }
}
