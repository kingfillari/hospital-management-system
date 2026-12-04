
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace HospitalManagementSystem.Models
{
    public class Admission
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 2)]
        public string AdmissionNumber { get; set; } = string.Empty;

        public int PatientId { get; set; }

        [Required]
        [StringLength(120)]
        public string PatientName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        [Required]
        [StringLength(120)]
        public string DepartmentName { get; set; } = string.Empty;

        public int? DoctorId { get; set; }

        [StringLength(120)]
        public string? DoctorName { get; set; }

        [Required]
        [StringLength(30, MinimumLength = 1)]
        public string BedNumber { get; set; } = string.Empty;

        [StringLength(30)]
        public string? RoomNumber { get; set; }

        public DateTime AdmissionDate { get; set; } = DateTime.Now;

        public DateTime? DischargeDate { get; set; }

        [Required]
        [StringLength(500, MinimumLength = 3)]
        public string AdmissionReason { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Admitted";

        [StringLength(1000)]
        public string? Diagnosis { get; set; }

        [StringLength(2000)]
        public string? TreatmentPlan { get; set; }

        [StringLength(2000)]
        public string? DischargeSummary { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public int? CreatedByUserId { get; set; }

        public Admission()
        {
        }

        public Admission(
            string number,
            int patientId,
            int departmentId,
            string bedNumber,
            string reason)
        {
            AdmissionNumber = number?.Trim() ?? string.Empty;
            PatientId = patientId;
            DepartmentId = departmentId;
            BedNumber = bedNumber?.Trim() ?? string.Empty;
            AdmissionReason = reason?.Trim() ?? string.Empty;
            AdmissionDate = DateTime.Now;
            Status = "Admitted";
            CreatedAt = DateTime.Now;
        }

        public int? LengthOfStay
        {
            get
            {
                DateTime endDate = DischargeDate?.Date ?? DateTime.Today;

                int days = (endDate - AdmissionDate.Date).Days;

                return Math.Max(0, days);
            }
        }

        public bool IsCurrentlyAdmitted()
        {
            return string.Equals(
                       Status?.Trim(),
                       "Admitted",
                       StringComparison.OrdinalIgnoreCase)
                   && DischargeDate == null;
        }

        public bool IsValid()
        {
            NormalizeFields();

            var validationContext = new ValidationContext(this);

            var validationResults = new System.Collections.Generic.List<ValidationResult>();

            bool annotationsValid = Validator.TryValidateObject(
                this,
                validationContext,
                validationResults,
                validateAllProperties: true);

            bool statusValid =
                string.Equals(Status, "Admitted", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(Status, "Pending", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(Status, "Discharged", StringComparison.OrdinalIgnoreCase);

            bool datesValid =
                AdmissionDate != default &&
                AdmissionDate <= DateTime.Now &&
                (!DischargeDate.HasValue ||
                 (DischargeDate.Value >= AdmissionDate &&
                  string.Equals(Status, "Discharged",
                      StringComparison.OrdinalIgnoreCase)));

            bool doctorValid =
                (!DoctorId.HasValue && string.IsNullOrWhiteSpace(DoctorName)) ||
                (DoctorId.HasValue &&
                 DoctorId.Value > 0 &&
                 !string.IsNullOrWhiteSpace(DoctorName));

            return annotationsValid &&
                   statusValid &&
                   datesValid &&
                   doctorValid &&
                   PatientId > 0 &&
                   DepartmentId > 0 &&
                   (CreatedByUserId == null || CreatedByUserId > 0);
        }

        public void AssignDoctor(int doctorId, string doctorName)
        {
            if (doctorId <= 0)
                throw new ArgumentException("Invalid doctor ID.", nameof(doctorId));

            if (string.IsNullOrWhiteSpace(doctorName))
                throw new ArgumentException("Doctor name is required.", nameof(doctorName));

            if (!IsCurrentlyAdmitted())
                throw new InvalidOperationException(
                    "A doctor can only be assigned to a currently admitted patient.");

            DoctorId = doctorId;
            DoctorName = doctorName.Trim();
            UpdatedAt = DateTime.Now;
        }

        public void RemoveDoctor()
        {
            DoctorId = null;
            DoctorName = null;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateDiagnosis(string diagnosis)
        {
            if (string.IsNullOrWhiteSpace(diagnosis))
                throw new ArgumentException("Diagnosis is required.", nameof(diagnosis));

            if (diagnosis.Trim().Length > 1000)
                throw new ArgumentException("Diagnosis cannot exceed 1000 characters.");

            if (!IsCurrentlyAdmitted())
                throw new InvalidOperationException(
                    "Diagnosis can only be updated for currently admitted patients.");

            Diagnosis = diagnosis.Trim();
            UpdatedAt = DateTime.Now;
        }

        public void UpdateTreatmentPlan(string treatmentPlan)
        {
            if (string.IsNullOrWhiteSpace(treatmentPlan))
                throw new ArgumentException("Treatment plan is required.");

            if (treatmentPlan.Trim().Length > 2000)
                throw new ArgumentException(
                    "Treatment plan cannot exceed 2000 characters.");

            if (!IsCurrentlyAdmitted())
                throw new InvalidOperationException(
                    "Treatment plan can only be updated for currently admitted patients.");

            TreatmentPlan = treatmentPlan.Trim();
            UpdatedAt = DateTime.Now;
        }

        public void Discharge(string summary)
        {
            if (!IsCurrentlyAdmitted())
                throw new InvalidOperationException(
                    "Only currently admitted patients can be discharged.");

            if (string.IsNullOrWhiteSpace(summary))
                throw new ArgumentException(
                    "A discharge summary is required.", nameof(summary));

            if (summary.Trim().Length > 2000)
                throw new ArgumentException(
                    "Discharge summary cannot exceed 2000 characters.");

            DischargeSummary = summary.Trim();
            DischargeDate = DateTime.Now;
            Status = "Discharged";
            UpdatedAt = DateTime.Now;
        }

        public void MarkPending()
        {
            if (string.Equals(
                Status,
                "Discharged",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "A discharged admission cannot be marked pending.");
            }

            if (DischargeDate.HasValue)
                throw new InvalidOperationException(
                    "An admission with a discharge date cannot be marked pending.");

            Status = "Pending";
            UpdatedAt = DateTime.Now;
        }

        public void UpdateBed(string newBedNumber)
        {
            if (string.IsNullOrWhiteSpace(newBedNumber))
                throw new ArgumentException("Bed number is required.");

            if (newBedNumber.Trim().Length > 30)
                throw new ArgumentException(
                    "Bed number cannot exceed 30 characters.");

            if (!IsCurrentlyAdmitted())
                throw new InvalidOperationException(
                    "Only admitted patients can change beds.");

            BedNumber = newBedNumber.Trim();
            UpdatedAt = DateTime.Now;
        }

        public void UpdateRoom(string? roomNumber)
        {
            if (roomNumber?.Trim().Length > 30)
                throw new ArgumentException(
                    "Room number cannot exceed 30 characters.");

            RoomNumber = string.IsNullOrWhiteSpace(roomNumber)
                ? null
                : roomNumber.Trim();

            UpdatedAt = DateTime.Now;
        }

        public void NormalizeFields()
        {
            AdmissionNumber = AdmissionNumber?.Trim() ?? string.Empty;
            PatientName = PatientName?.Trim() ?? string.Empty;
            DepartmentName = DepartmentName?.Trim() ?? string.Empty;
            DoctorName = string.IsNullOrWhiteSpace(DoctorName)
                ? null
                : DoctorName.Trim();
            BedNumber = BedNumber?.Trim() ?? string.Empty;
            RoomNumber = string.IsNullOrWhiteSpace(RoomNumber)
                ? null
                : RoomNumber.Trim();
            AdmissionReason = AdmissionReason?.Trim() ?? string.Empty;
            Status = Status?.Trim() ?? string.Empty;
            Diagnosis = string.IsNullOrWhiteSpace(Diagnosis)
                ? null
                : Diagnosis.Trim();
            TreatmentPlan = string.IsNullOrWhiteSpace(TreatmentPlan)
                ? null
                : TreatmentPlan.Trim();
            DischargeSummary = string.IsNullOrWhiteSpace(DischargeSummary)
                ? null
                : DischargeSummary.Trim();
            Notes = string.IsNullOrWhiteSpace(Notes)
                ? null
                : Notes.Trim();
        }

        public override string ToString()
        {
            return $"{AdmissionNumber} - {PatientName} - {Status}";
        }
    }
}
