
using System;
using System.Collections.Generic;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Validators
{
    public class AppointmentValidator
    {
        private readonly List<string> errors = new();

        private static readonly string[] AllowedStatuses =
        {
            "Scheduled",
            "Completed",
            "Cancelled"
        };

        public bool Validate(Appointment? appointment)
        {
            errors.Clear();

            if (appointment == null)
            {
                errors.Add("Appointment information is required.");
                return false;
            }

            ValidateAppointmentNumber(appointment.AppointmentNumber);
            ValidatePatient(appointment.PatientId);
            ValidateDoctor(appointment.DoctorId);
            ValidateDepartment(appointment.DepartmentId);
            ValidateAppointmentDate(appointment.AppointmentDate);
            ValidateAppointmentTime(appointment.AppointmentTime);
            ValidateReason(appointment.Reason);
            ValidateStatus(appointment.Status);
            ValidateNotes(appointment.Notes);

            return errors.Count == 0;
        }

        public bool IsValid(Appointment? appointment)
        {
            return Validate(appointment);
        }

        public List<string> GetErrors()
        {
            return new List<string>(errors);
        }

        public string GetErrorMessage()
        {
            return string.Join(Environment.NewLine, errors);
        }

        public void ValidateAppointmentNumber(string? number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return;

            if (number.Trim().Length > 50)
                errors.Add("Appointment number is too long.");
        }

        public void ValidatePatient(int patientId)
        {
            if (patientId <= 0)
                errors.Add("A valid patient must be selected.");
        }

        public void ValidateDoctor(int doctorId)
        {
            if (doctorId <= 0)
                errors.Add("A valid doctor must be selected.");
        }

        public void ValidateDepartment(int departmentId)
        {
            if (departmentId <= 0)
                errors.Add("A valid department must be selected.");
        }

        public void ValidateAppointmentDate(DateTime appointmentDate)
        {
            if (appointmentDate == DateTime.MinValue)
            {
                errors.Add("Appointment date is required.");
                return;
            }

            if (appointmentDate.Date < DateTime.Today)
                errors.Add("Appointment date cannot be in the past.");

            if (appointmentDate.Date >
                DateTime.Today.AddYears(2))
            {
                errors.Add(
                    "Appointment date cannot be more than two years ahead.");
            }
        }

        public void ValidateAppointmentTime(TimeSpan appointmentTime)
        {
            if (appointmentTime < TimeSpan.Zero ||
                appointmentTime >= TimeSpan.FromDays(1))
            {
                errors.Add("Enter a valid appointment time.");
                return;
            }

            if (appointmentTime.TotalMinutes % 5 != 0)
                errors.Add(
                    "Appointment time must use five-minute intervals.");
        }

        public void ValidateReason(string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                errors.Add("Appointment reason is required.");
                return;
            }

            if (reason.Trim().Length < 3)
                errors.Add("Appointment reason is too short.");

            if (reason.Trim().Length > 1000)
                errors.Add("Appointment reason cannot exceed 1000 characters.");
        }

        public void ValidateStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                errors.Add("Appointment status is required.");
                return;
            }

            bool valid = Array.Exists(
                AllowedStatuses,
                value => value.Equals(
                    status.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (!valid)
                errors.Add("Select a valid appointment status.");
        }

        public void ValidateNotes(string? notes)
        {
            if (notes?.Length > 3000)
                errors.Add("Appointment notes cannot exceed 3000 characters.");
        }

        public void ValidateCancellationReason(string? reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                errors.Add("Cancellation reason is required.");

            if (reason?.Length > 1000)
                errors.Add("Cancellation reason is too long.");
        }

        public bool IsAppointmentInPast(Appointment? appointment)
        {
            if (appointment == null)
                return false;

            return appointment.ScheduledDateTime < DateTime.Now;
        }

        public bool CanBeCancelled(Appointment? appointment)
        {
            if (appointment == null)
                return false;

            return string.Equals(
                       appointment.Status,
                       "Scheduled",
                       StringComparison.OrdinalIgnoreCase)
                   && !IsAppointmentInPast(appointment);
        }

        public bool CanBeCompleted(Appointment? appointment)
        {
            if (appointment == null)
                return false;

            return string.Equals(
                       appointment.Status,
                       "Scheduled",
                       StringComparison.OrdinalIgnoreCase)
                   && appointment.ScheduledDateTime <= DateTime.Now;
        }

        public void ClearErrors()
        {
            errors.Clear();
        }
    }
}
