
using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string AppointmentNumber { get; set; } = string.Empty;

        public int PatientId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public int DoctorId { get; set; }

        public string DoctorName { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }

        public TimeSpan AppointmentTime { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        [StringLength(30)]
        public string Status { get; set; } = "Scheduled";

        public string? Notes { get; set; }

        public string? CancellationReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? UpdatedAt { get; set; }

        public DateTime? CompletedAt { get; set; }

        public int? CreatedByUserId { get; set; }

        public Appointment()
        {
        }

        public Appointment(string number, int patientId,
            int doctorId, int departmentId,
            DateTime date, TimeSpan time, string reason)
        {
            AppointmentNumber = number;
            PatientId = patientId;
            DoctorId = doctorId;
            DepartmentId = departmentId;
            AppointmentDate = date.Date;
            AppointmentTime = time;
            Reason = reason;
            Status = "Scheduled";
            CreatedAt = DateTime.Now;
        }

        public DateTime ScheduledDateTime
        {
            get
            {
                return AppointmentDate.Date.Add(AppointmentTime);
            }
        }

        public bool IsUpcoming()
        {
            return Status == "Scheduled" &&
                   ScheduledDateTime >= DateTime.Now;
        }

        public bool IsPast()
        {
            return ScheduledDateTime < DateTime.Now;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(AppointmentNumber) &&
                   PatientId > 0 &&
                   DoctorId > 0 &&
                   DepartmentId > 0 &&
                   !string.IsNullOrWhiteSpace(Reason) &&
                   AppointmentDate.Date >= DateTime.Today;
        }

        public void Reschedule(DateTime newDate, TimeSpan newTime)
        {
            if (newDate.Date < DateTime.Today)
                throw new ArgumentException(
                    "Appointment cannot be scheduled in the past.");

            if (Status != "Scheduled")
                throw new InvalidOperationException(
                    "Only scheduled appointments can be rescheduled.");

            AppointmentDate = newDate.Date;
            AppointmentTime = newTime;
            UpdatedAt = DateTime.Now;
        }

        public void MarkCompleted()
        {
            if (Status == "Cancelled")
                throw new InvalidOperationException(
                    "Cancelled appointments cannot be completed.");

            Status = "Completed";
            CompletedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }

        public void Cancel(string reason)
        {
            if (Status == "Completed")
                throw new InvalidOperationException(
                    "Completed appointments cannot be cancelled.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Cancellation reason is required.");

            Status = "Cancelled";
            CancellationReason = reason.Trim();
            UpdatedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{AppointmentNumber} - {PatientName} - {DoctorName}";
        }
    }
}
