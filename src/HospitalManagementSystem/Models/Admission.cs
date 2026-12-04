
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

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
        [StringLength(120, MinimumLength = 2)]
        public string PatientName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        [Required]
        [StringLength(120, MinimumLength = 2)]
        public string DepartmentName { get; set; } = string.Empty;

        public int? DoctorId { get; set; }

        [StringLength(120, MinimumLength = 2)]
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
                if (AdmissionDate == default)
                    return null;

                DateTime endDate =
                    DischargeDate?.Date ?? DateTime.Today;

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
                   && !DischargeDate.HasValue;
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

            bool statusValid =
                IsStatus("Admitted") ||
                IsStatus("Pending") ||
                IsStatus("Discharged");

            bool datesValid =
                AdmissionDate != default &&
                AdmissionDate <= DateTime.Now &&
                (!DischargeDate.HasValue ||
                 (DischargeDate.Value >= AdmissionDate &&
                  IsStatus("Discharged")));

            bool dischargeValid =
                !IsStatus("Discharged") ||
                (DischargeDate.HasValue &&
                 !string.IsNullOrWhiteSpace(DischargeSummary));

            bool doctorValid =
                (!DoctorId.HasValue &&
                 string.IsNullOrWhiteSpace(DoctorName)) ||
                (DoctorId.HasValue &&
                 DoctorId.Value > 0 &&
                 !string.IsNullOrWhiteSpace(DoctorName));

            bool timestampsValid =
                CreatedAt != default &&
                (UpdatedAt == null ||
                 UpdatedAt.Value >= CreatedAt);

            return annotationsValid &&
                   statusValid &&
                   datesValid &&
                   dischargeValid &&
                   doctorValid &&
                   PatientId > 0 &&
                   DepartmentId > 0 &&
                   Id >= 0 &&
                   (CreatedByUserId == null ||
                    CreatedByUserId > 0) &&
                   timestampsValid;
        }

        public void AssignDoctor(int doctorId, string doctorName)
        {
            if (doctorId <= 0)
                throw new ArgumentException(
                    "Invalid doctor ID.", nameof(doctorId));

            string normalizedName = doctorName?.Trim() ?? string.Empty;

            if (normalizedName.Length < 2 ||
                normalizedName.Length > 120)
            {
                throw new ArgumentException(
                    "Doctor name must contain between 2 and 120 characters.",
                    nameof(doctorName));
            }

            if (!IsCurrentlyAdmitted())
                throw new InvalidOperationException(
                    "A doctor can only be assigned to a currently admitted patient.");

            DoctorId = doctorId;
            DoctorName = normalizedName;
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
            string normalized = diagnosis?.Trim() ?? string.Empty;

            if (normalized.Length == 0 || normalized.Length > 1000)
                throw new ArgumentException(
                    "Diagnosis is required and cannot exceed 1000 characters.",
                    nameof(diagnosis));

            EnsureCurrentlyAdmitted(
                "Diagnosis can only be updated for currently admitted patients.");

            Diagnosis = normalized;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateTreatmentPlan(string treatmentPlan)
        {
            string normalized = treatmentPlan?.Trim() ?? string.Empty;

            if (normalized.Length == 0 || normalized.Length > 2000)
                throw new ArgumentException(
                    "Treatment plan is required and cannot exceed 2000 characters.",
                    nameof(treatmentPlan));

            EnsureCurrentlyAdmitted(
                "Treatment plan can only be updated for currently admitted patients.");

            TreatmentPlan = normalized;
            UpdatedAt = DateTime.Now;
        }

        public void Discharge(string summary)
        {
            EnsureCurrentlyAdmitted(
                "Only currently admitted patients can be discharged.");

            string normalized = summary?.Trim() ?? string.Empty;

            if (normalized.Length == 0 || normalized.Length > 2000)
                throw new ArgumentException(
                    "A discharge summary is required and cannot exceed 2000 characters.",
                    nameof(summary));

            DateTime dischargeTime = DateTime.Now;

            if (dischargeTime < AdmissionDate)
                throw new InvalidOperationException(
                    "Discharge date cannot be earlier than admission date.");

            DischargeSummary = normalized;
            DischargeDate = dischargeTime;
            Status = "Discharged";
            UpdatedAt = dischargeTime;
        }

        public void MarkPending()
        {
            if (IsStatus("Discharged") || DischargeDate.HasValue)
                throw new InvalidOperationException(
                    "A discharged admission cannot be marked pending.");

            Status = "Pending";
            UpdatedAt = DateTime.Now;
        }

        public void UpdateBed(string newBedNumber)
        {
            string normalized = newBedNumber?.Trim() ?? string.Empty;

            if (normalized.Length == 0 || normalized.Length > 30)
                throw new ArgumentException(
                    "Bed number is required and cannot exceed 30 characters.",
                    nameof(newBedNumber));

            EnsureCurrentlyAdmitted(
                "Only admitted patients can change beds.");

            BedNumber = normalized;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateRoom(string? roomNumber)
        {
            string? normalized = NormalizeOptional(roomNumber);

            if (normalized?.Length > 30)
                throw new ArgumentException(
                    "Room number cannot exceed 30 characters.",
                    nameof(roomNumber));

            RoomNumber = normalized;
            UpdatedAt = DateTime.Now;
        }

        public void UpdatePatientInformation(
            int patientId,
            string patientName)
        {
            if (patientId <= 0)
                throw new ArgumentException(
                    "Invalid patient ID.", nameof(patientId));

            string normalizedName = patientName?.Trim() ?? string.Empty;

            if (normalizedName.Length < 2 ||
                normalizedName.Length > 120)
            {
                throw new ArgumentException(
                    "Patient name must contain between 2 and 120 characters.",
                    nameof(patientName));
            }

            PatientId = patientId;
            PatientName = normalizedName;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateDepartment(int departmentId, string departmentName)
        {
            if (departmentId <= 0)
                throw new ArgumentException(
                    "Invalid department ID.", nameof(departmentId));

            string normalizedName =
                departmentName?.Trim() ?? string.Empty;

            if (normalizedName.Length < 2 ||
                normalizedName.Length > 120)
            {
                throw new ArgumentException(
                    "Department name must contain between 2 and 120 characters.",
                    nameof(departmentName));
            }

            DepartmentId = departmentId;
            DepartmentName = normalizedName;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateAdmissionReason(string reason)
        {
            string normalized = reason?.Trim() ?? string.Empty;

            if (normalized.Length < 3 || normalized.Length > 500)
                throw new ArgumentException(
                    "Admission reason must contain between 3 and 500 characters.",
                    nameof(reason));

            if (IsStatus("Discharged"))
                throw new InvalidOperationException(
                    "A discharged admission cannot be modified.");

            AdmissionReason = normalized;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateNotes(string? notes)
        {
            string? normalized = NormalizeOptional(notes);

            if (normalized?.Length > 2000)
                throw new ArgumentException(
                    "Notes cannot exceed 2000 characters.",
                    nameof(notes));

            Notes = normalized;
            UpdatedAt = DateTime.Now;
        }

        public void NormalizeFields()
        {
            AdmissionNumber = AdmissionNumber?.Trim() ?? string.Empty;
            PatientName = PatientName?.Trim() ?? string.Empty;
            DepartmentName = DepartmentName?.Trim() ?? string.Empty;

            DoctorName = NormalizeOptional(DoctorName);
            BedNumber = BedNumber?.Trim() ?? string.Empty;
            RoomNumber = NormalizeOptional(RoomNumber);
            AdmissionReason = AdmissionReason?.Trim() ?? string.Empty;

            Status = NormalizeStatus(Status);

            Diagnosis = NormalizeOptional(Diagnosis);
            TreatmentPlan = NormalizeOptional(TreatmentPlan);
            DischargeSummary = NormalizeOptional(DischargeSummary);
            Notes = NormalizeOptional(Notes);
        }

        private bool IsStatus(string expectedStatus)
        {
            return string.Equals(
                Status?.Trim(),
                expectedStatus,
                StringComparison.OrdinalIgnoreCase);
        }

        private void EnsureCurrentlyAdmitted(string message)
        {
            if (!IsCurrentlyAdmitted())
                throw new InvalidOperationException(message);
        }

        private static string NormalizeStatus(string? status)
        {
            string value = status?.Trim() ?? string.Empty;

            if (value.Equals(
                "admitted",
                StringComparison.OrdinalIgnoreCase))
                return "Admitted";

            if (value.Equals(
                "pending",
                StringComparison.OrdinalIgnoreCase))
                return "Pending";

            if (value.Equals(
                "discharged",
                StringComparison.OrdinalIgnoreCase))
                return "Discharged";

            return value;
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        public override string ToString()
        {
            return $"{AdmissionNumber} - {PatientName} - {Status}";
        }
    }
}
