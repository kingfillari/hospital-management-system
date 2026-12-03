
using System;
using System.Collections.Generic;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Validators
{
    public class AdmissionValidator
    {
        private readonly List<string> errors = new();

        private static readonly string[] AllowedStatuses =
        {
            "Admitted",
            "Pending",
            "Discharged"
        };

        public bool Validate(Admission? admission)
        {
            errors.Clear();

            if (admission == null)
            {
                errors.Add("Admission information is required.");
                return false;
            }

            ValidateAdmissionNumber(admission.AdmissionNumber);
            ValidatePatient(admission.PatientId);
            ValidateDepartment(admission.DepartmentId);
            ValidateDoctor(admission.DoctorId);
            ValidateBedNumber(admission.BedNumber);
            ValidateRoomNumber(admission.RoomNumber);
            ValidateAdmissionDate(admission.AdmissionDate);

            ValidateDischargeDate(
                admission.AdmissionDate,
                admission.DischargeDate);

            ValidateAdmissionReason(admission.AdmissionReason);
            ValidateStatus(admission.Status);
            ValidateDiagnosis(admission.Diagnosis);
            ValidateTreatmentPlan(admission.TreatmentPlan);
            ValidateDischargeSummary(admission.DischargeSummary);

            return errors.Count == 0;
        }

        public bool IsValid(Admission? admission)
        {
            return Validate(admission);
        }

        public List<string> GetErrors()
        {
            return new List<string>(errors);
        }

        public string GetErrorMessage()
        {
            return string.Join(Environment.NewLine, errors);
        }

        public void ValidateAdmissionNumber(string? number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return;

            if (number.Trim().Length > 50)
                errors.Add("Admission number is too long.");
        }

        public void ValidatePatient(int patientId)
        {
            if (patientId <= 0)
                errors.Add("Select a valid patient.");
        }

        public void ValidateDepartment(int departmentId)
        {
            if (departmentId <= 0)
                errors.Add("Select a valid department.");
        }

        // DoctorId is nullable because assigning a doctor is optional.
        public void ValidateDoctor(int? doctorId)
        {
            if (doctorId.HasValue && doctorId.Value < 0)
                errors.Add("Doctor selection is invalid.");
        }

        public void ValidateBedNumber(string? bedNumber)
        {
            if (string.IsNullOrWhiteSpace(bedNumber))
            {
                errors.Add("Bed number is required.");
                return;
            }

            if (bedNumber.Trim().Length > 30)
                errors.Add("Bed number cannot exceed 30 characters.");
        }

        public void ValidateRoomNumber(string? roomNumber)
        {
            if (string.IsNullOrWhiteSpace(roomNumber))
                return;

            if (roomNumber.Trim().Length > 30)
                errors.Add("Room number cannot exceed 30 characters.");
        }

        public void ValidateAdmissionDate(DateTime admissionDate)
        {
            if (admissionDate == DateTime.MinValue)
            {
                errors.Add("Admission date is required.");
                return;
            }

            if (admissionDate > DateTime.Now)
                errors.Add("Admission date cannot be in the future.");

            if (admissionDate.Date < DateTime.Today.AddYears(-10))
                errors.Add(
                    "Admission date is outside the supported range.");
        }

        public void ValidateDischargeDate(
            DateTime admissionDate,
            DateTime? dischargeDate)
        {
            if (!dischargeDate.HasValue)
                return;

            if (dischargeDate.Value < admissionDate)
            {
                errors.Add(
                    "Discharge date cannot precede admission date.");
            }

            if (dischargeDate.Value > DateTime.Now)
                errors.Add("Discharge date cannot be in the future.");
        }

        public void ValidateAdmissionReason(string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                errors.Add("Admission reason is required.");
                return;
            }

            if (reason.Trim().Length < 3)
                errors.Add("Admission reason is too short.");

            if (reason.Trim().Length > 2000)
                errors.Add(
                    "Admission reason cannot exceed 2000 characters.");
        }

        public void ValidateStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                errors.Add("Admission status is required.");
                return;
            }

            bool valid = Array.Exists(
                AllowedStatuses,
                value => value.Equals(
                    status.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (!valid)
                errors.Add("Select a valid admission status.");
        }

        public void ValidateDiagnosis(string? diagnosis)
        {
            if (diagnosis?.Length > 3000)
                errors.Add("Diagnosis information is too long.");
        }

        public void ValidateTreatmentPlan(string? treatmentPlan)
        {
            if (treatmentPlan?.Length > 5000)
                errors.Add("Treatment plan information is too long.");
        }

        public void ValidateDischargeSummary(string? summary)
        {
            if (summary?.Length > 5000)
                errors.Add("Discharge summary is too long.");
        }

        public bool IsCurrentlyAdmitted(Admission? admission)
        {
            if (admission == null)
                return false;

            return admission.IsCurrentlyAdmitted();
        }

        public bool CanBeDischarged(Admission? admission)
        {
            if (admission == null)
                return false;

            return admission.IsCurrentlyAdmitted() &&
                   !admission.DischargeDate.HasValue;
        }

        public void ClearErrors()
        {
            errors.Clear();
        }
    }
}
