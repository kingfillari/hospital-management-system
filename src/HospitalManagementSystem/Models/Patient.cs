
using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string PatientNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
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

        public string? EmergencyContactName { get; set; }

        public string? EmergencyContactPhone { get; set; }

        public string? EmergencyContactRelationship { get; set; }

        public string? Allergies { get; set; }

        public string? MedicalHistory { get; set; }

        public string? Notes { get; set; }

        public DateTime RegistrationDate { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        public DateTime? UpdatedAt { get; set; }

        public Patient()
        {
        }

        public Patient(string patientNumber, string firstName,
            string lastName, string gender, DateTime dateOfBirth)
        {
            PatientNumber = patientNumber;
            FirstName = firstName;
            LastName = lastName;
            Gender = gender;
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
                DateTime today = DateTime.Today;

                int age = today.Year - DateOfBirth.Year;

                if (DateOfBirth.Date > today.AddYears(-age))
                    age--;

                return age;
            }
        }

        public bool IsAdult()
        {
            return Age >= 18;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(PatientNumber) &&
                   !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   !string.IsNullOrWhiteSpace(Gender) &&
                   DateOfBirth.Date <= DateTime.Today;
        }

        public void UpdateContactInformation(
            string phone, string email, string address)
        {
            Phone = phone?.Trim() ?? string.Empty;
            Email = email?.Trim() ?? string.Empty;
            Address = address?.Trim() ?? string.Empty;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateMedicalInformation(
            string bloodGroup, string allergies, string history)
        {
            BloodGroup = bloodGroup?.Trim() ?? string.Empty;
            Allergies = allergies?.Trim();
            MedicalHistory = history?.Trim();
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

        public string GetPatientSummary()
        {
            return $"{PatientNumber} | {FullName} | Age: {Age} | {Gender}";
        }

        public override string ToString()
        {
            return PatientNumber + " - " + FullName;
        }
    }
}
