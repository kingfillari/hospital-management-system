
using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Admission
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string AdmissionNumber { get; set; } = string.Empty;

        public int PatientId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        public int? DoctorId { get; set; }

        public string? DoctorName { get; set; }

        [Required]
        [StringLength(30)]
        public string BedNumber { get; set; } = string.Empty;

        public string? RoomNumber { get; set; }

        public DateTime AdmissionDate { get; set; } = DateTime.Now;

        public DateTime? DischargeDate { get; set; }

        [Required]
        [StringLength(500)]
        public string AdmissionReason { get; set; } = string.Empty;

        public string Status { get; set; } = "Admitted";

        public string? Diagnosis { get; set; }

        public string? TreatmentPlan { get; set; }

        public string? DischargeSummary { get; set; }

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public int? CreatedByUserId { get; set; }

        public Admission()
        {
        }

        public Admission(string number, int patientId,
            int departmentId, string bedNumber, string reason)
        {
            AdmissionNumber = number;
            PatientId = patientId;
            DepartmentId = departmentId;
            BedNumber = bedNumber;
            AdmissionReason = reason;
            AdmissionDate = DateTime.Now;
            Status = "Admitted";
            CreatedAt = DateTime.Now;
        }

        public int? LengthOfStay
        {
            get
            {
                if (DischargeDate == null)
                    return (DateTime.Today - AdmissionDate.Date).Days;

                return (DischargeDate.Value.Date - AdmissionDate.Date).Days;
            }
        }

        public bool IsCurrentlyAdmitted()
        {
            return Status == "Admitted" && DischargeDate == null;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(AdmissionNumber) &&
                   PatientId > 0 &&
                   DepartmentId > 0 &&
                   !string.IsNullOrWhiteSpace(BedNumber) &&
                   !string.IsNullOrWhiteSpace(AdmissionReason) &&
                   AdmissionDate <= DateTime.Now;
        }

        public void AssignDoctor(int doctorId, string doctorName)
        {
            if (doctorId <= 0)
                throw new ArgumentException("Invalid doctor ID.");

            DoctorId = doctorId;
            DoctorName = doctorName;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateDiagnosis(string diagnosis)
        {
            if (string.IsNullOrWhiteSpace(diagnosis))
                throw new ArgumentException("Diagnosis is required.");

            Diagnosis = diagnosis.Trim();
            UpdatedAt = DateTime.Now;
        }

        public void Discharge(string summary)
        {
            if (!IsCurrentlyAdmitted())
                throw new InvalidOperationException(
                    "Only currently admitted patients can be discharged.");

            DischargeSummary = summary?.Trim();
            DischargeDate = DateTime.Now;
            Status = "Discharged";
            UpdatedAt = DateTime.Now;
        }

        public void MarkPending()
        {
            if (Status == "Discharged")
                throw new InvalidOperationException(
                    "A discharged admission cannot be marked pending.");

            Status = "Pending";
            UpdatedAt = DateTime.Now;
        }

        public void UpdateBed(string newBedNumber)
        {
            if (string.IsNullOrWhiteSpace(newBedNumber))
                throw new ArgumentException("Bed number is required.");

            if (!IsCurrentlyAdmitted())
                throw new InvalidOperationException(
                    "Only admitted patients can change beds.");

            BedNumber = newBedNumber.Trim();
            UpdatedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{AdmissionNumber} - {PatientName} - {Status}";
        }
    }
}
