
using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string DoctorNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [StringLength(150)]
        public string Qualification { get; set; } = string.Empty;

        [StringLength(100)]
        public string LicenseNumber { get; set; } = string.Empty;

        [Phone]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        public DateTime JoiningDate { get; set; } = DateTime.Today;

        public bool IsAvailable { get; set; } = true;

        public bool IsActive { get; set; } = true;

        public decimal ConsultationFee { get; set; }

        public string? Biography { get; set; }

        public string? WorkingDays { get; set; }

        public string? WorkingHours { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public Doctor()
        {
        }

        public Doctor(string doctorNumber, string firstName,
            string lastName, string specialization, int departmentId)
        {
            DoctorNumber = doctorNumber;
            FirstName = firstName;
            LastName = lastName;
            Specialization = specialization;
            DepartmentId = departmentId;
            JoiningDate = DateTime.Today;
            CreatedAt = DateTime.Now;
            IsActive = true;
            IsAvailable = true;
        }

        public string FullName => $"{FirstName} {LastName}".Trim();

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(DoctorNumber) &&
                   !string.IsNullOrWhiteSpace(FirstName) &&
                   !string.IsNullOrWhiteSpace(LastName) &&
                   !string.IsNullOrWhiteSpace(Specialization) &&
                   DepartmentId > 0 &&
                   ConsultationFee >= 0;
        }

        public void UpdateDepartment(int departmentId, string name)
        {
            if (departmentId <= 0)
                throw new ArgumentException("Invalid department.");

            DepartmentId = departmentId;
            DepartmentName = name;
            UpdatedAt = DateTime.Now;
        }

        public void SetAvailability(bool available)
        {
            IsAvailable = available;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateConsultationFee(decimal fee)
        {
            if (fee < 0)
                throw new ArgumentException("Fee cannot be negative.");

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
            UpdatedAt = DateTime.Now;
        }

        public string GetProfessionalSummary()
        {
            return $"{DoctorNumber} - Dr. {FullName}, {Specialization}";
        }

        public override string ToString()
        {
            return "Dr. " + FullName + " - " + Specialization;
        }
    }
}
