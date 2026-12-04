
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories;

public class AppointmentRepository : JsonRepository<Appointment>
{
    public AppointmentRepository() : base("Appointments")
    {
    }

    // ============================================================
    // APPOINTMENT SCHEDULING
    // ============================================================

    public int ScheduleAppointment(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);

        ValidateAppointment(appointment);

        if (AppointmentNumberExists(appointment.AppointmentNumber))
        {
            throw new InvalidOperationException(
                "Appointment number already exists.");
        }

        if (HasDoctorConflict(appointment))
        {
            throw new InvalidOperationException(
                "The doctor already has an appointment at this time.");
        }

        if (HasPatientConflict(appointment))
        {
            throw new InvalidOperationException(
                "The patient already has an appointment at this time.");
        }

        return Insert(appointment);
    }

    private static void ValidateAppointment(Appointment appointment)
    {
        if (!appointment.IsValid())
        {
            throw new ArgumentException(
                "Appointment information is invalid.",
                nameof(appointment));
        }

        if (appointment.AppointmentTime < TimeSpan.Zero ||
            appointment.AppointmentTime >= TimeSpan.FromDays(1))
        {
            throw new ArgumentException(
                "Appointment time must be within a valid day.",
                nameof(appointment));
        }

        if (appointment.AppointmentNumber.Trim().Length > 30)
        {
            throw new ArgumentException(
                "Appointment number cannot exceed 30 characters.",
                nameof(appointment));
        }

        if (appointment.Reason.Trim().Length > 500)
        {
            throw new ArgumentException(
                "Appointment reason cannot exceed 500 characters.",
                nameof(appointment));
        }
    }

    // ============================================================
    // APPOINTMENT LOOKUP
    // ============================================================

    public Appointment? GetByAppointmentNumber(string number)
    {
        if (string.IsNullOrWhiteSpace(number))
            return null;

        string normalizedNumber = number.Trim();

        return FindFirst(appointment =>
            string.Equals(
                appointment.AppointmentNumber?.Trim(),
                normalizedNumber,
                StringComparison.OrdinalIgnoreCase));
    }

    public bool AppointmentNumberExists(string number)
    {
        return GetByAppointmentNumber(number) != null;
    }

    // ============================================================
    // PATIENT APPOINTMENTS
    // ============================================================

    public List<Appointment> GetByPatient(int patientId)
    {
        if (patientId <= 0)
            return new List<Appointment>();

        return Find(appointment =>
                appointment.PatientId == patientId)
            .OrderBy(appointment => appointment.AppointmentDate)
            .ThenBy(appointment => appointment.AppointmentTime)
            .ToList();
    }

    // ============================================================
    // DOCTOR APPOINTMENTS
    // ============================================================

    public List<Appointment> GetByDoctor(int doctorId)
    {
        if (doctorId <= 0)
            return new List<Appointment>();

        return Find(appointment =>
                appointment.DoctorId == doctorId)
            .OrderBy(appointment => appointment.AppointmentDate)
            .ThenBy(appointment => appointment.AppointmentTime)
            .ToList();
    }

    // ============================================================
    // DEPARTMENT APPOINTMENTS
    // ============================================================

    public List<Appointment> GetByDepartment(int departmentId)
    {
        if (departmentId <= 0)
            return new List<Appointment>();

        return Find(appointment =>
                appointment.DepartmentId == departmentId)
            .OrderBy(appointment => appointment.AppointmentDate)
            .ThenBy(appointment => appointment.AppointmentTime)
            .ToList();
    }

    // ============================================================
    // APPOINTMENT STATUS
    // ============================================================

    public List<Appointment> GetAppointmentsByStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return new List<Appointment>();

        string normalizedStatus = status.Trim();

        return Find(appointment =>
            string.Equals(
                appointment.Status?.Trim(),
                normalizedStatus,
                StringComparison.OrdinalIgnoreCase));
    }

    // ============================================================
    // APPOINTMENTS BY DATE
    // ============================================================

    public List<Appointment> GetAppointmentsForDate(DateTime date)
    {
        return Find(appointment =>
                appointment.AppointmentDate.Date == date.Date)
            .OrderBy(appointment => appointment.AppointmentTime)
            .ToList();
    }

    // ============================================================
    // UPCOMING APPOINTMENTS
    // ============================================================

    public List<Appointment> GetUpcomingAppointments()
    {
        DateTime now = DateTime.Now;

        return Find(appointment =>
                IsScheduled(appointment.Status) &&
                appointment.ScheduledDateTime >= now)
            .OrderBy(appointment => appointment.AppointmentDate)
            .ThenBy(appointment => appointment.AppointmentTime)
            .ToList();
    }

    // ============================================================
    // APPOINTMENT SEARCH
    // ============================================================

    public List<Appointment> SearchAppointments(string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            return GetAll();

        string search = term.Trim();

        return Find(appointment =>
            ContainsText(appointment.AppointmentNumber, search) ||
            ContainsText(appointment.PatientName, search) ||
            ContainsText(appointment.DoctorName, search) ||
            ContainsText(appointment.DepartmentName, search) ||
            ContainsText(appointment.Status, search) ||
            ContainsText(appointment.Reason, search) ||
            ContainsText(appointment.Notes, search) ||
            ContainsText(appointment.CancellationReason, search));
    }

    // ============================================================
    // APPOINTMENT UPDATES
    // ============================================================

    public bool UpdateAppointment(Appointment appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);

        if (appointment.Id <= 0)
            return false;

        if (!appointment.IsValid())
            return false;

        if (appointment.AppointmentTime < TimeSpan.Zero ||
            appointment.AppointmentTime >= TimeSpan.FromDays(1))
        {
            return false;
        }

        Appointment? existingAppointment = GetById(appointment.Id);

        if (existingAppointment == null)
            return false;

        Appointment? duplicate =
            GetByAppointmentNumber(appointment.AppointmentNumber);

        if (duplicate != null &&
            duplicate.Id != appointment.Id)
        {
            throw new InvalidOperationException(
                "Another appointment already uses this appointment number.");
        }

        if (IsActiveAppointment(appointment.Status))
        {
            if (HasDoctorConflict(appointment))
            {
                throw new InvalidOperationException(
                    "The doctor has another appointment at this time.");
            }

            if (HasPatientConflict(appointment))
            {
                throw new InvalidOperationException(
                    "The patient has another appointment at this time.");
            }
        }

        appointment.UpdatedAt = DateTime.Now;

        return Update(appointment.Id, appointment);
    }

    // ============================================================
    // COMPLETE APPOINTMENT
    // ============================================================

    public bool CompleteAppointment(int appointmentId)
    {
        if (appointmentId <= 0)
            return false;

        Appointment? appointment = GetById(appointmentId);

        if (appointment == null)
            return false;

        if (IsCancelled(appointment.Status))
            return false;

        if (IsCompleted(appointment.Status))
            return true;

        try
        {
            appointment.MarkCompleted();

            return Update(appointmentId, appointment);
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    // ============================================================
    // CANCEL APPOINTMENT
    // ============================================================

    public bool CancelAppointment(
        int appointmentId,
        string reason)
    {
        if (appointmentId <= 0 ||
            string.IsNullOrWhiteSpace(reason))
        {
            return false;
        }

        Appointment? appointment = GetById(appointmentId);

        if (appointment == null)
            return false;

        if (IsCompleted(appointment.Status))
            return false;

        if (IsCancelled(appointment.Status))
            return true;

        try
        {
            appointment.Cancel(reason.Trim());

            return Update(appointmentId, appointment);
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    // ============================================================
    // APPOINTMENT DELETION
    // ============================================================

    public bool DeleteAppointment(int appointmentId)
    {
        if (appointmentId <= 0)
            return false;

        return Delete(appointmentId);
    }

    // ============================================================
    // APPOINTMENT STATISTICS
    // ============================================================

    public int GetAppointmentCount()
    {
        return Count();
    }

    public int GetTodayAppointmentCount()
    {
        return GetAppointmentsForDate(DateTime.Today).Count;
    }

    public int GetCompletedAppointmentCount()
    {
        return GetAppointmentsByStatus("Completed").Count;
    }

    public int GetCancelledAppointmentCount()
    {
        return GetAppointmentsByStatus("Cancelled").Count;
    }

    public int GetScheduledAppointmentCount()
    {
        return GetAppointmentsByStatus("Scheduled").Count;
    }

    // ============================================================
    // DOCTOR SCHEDULING CONFLICT
    // ============================================================

    private bool HasDoctorConflict(Appointment candidate)
    {
        if (!IsActiveAppointment(candidate.Status))
            return false;

        return Find(existing =>
            existing.Id != candidate.Id &&
            existing.DoctorId == candidate.DoctorId &&
            existing.AppointmentDate.Date ==
                candidate.AppointmentDate.Date &&
            existing.AppointmentTime == candidate.AppointmentTime &&
            IsActiveAppointment(existing.Status))
            .Any();
    }

    // ============================================================
    // PATIENT SCHEDULING CONFLICT
    // ============================================================

    private bool HasPatientConflict(Appointment candidate)
    {
        if (!IsActiveAppointment(candidate.Status))
            return false;

        return Find(existing =>
            existing.Id != candidate.Id &&
            existing.PatientId == candidate.PatientId &&
            existing.AppointmentDate.Date ==
                candidate.AppointmentDate.Date &&
            existing.AppointmentTime == candidate.AppointmentTime &&
            IsActiveAppointment(existing.Status))
            .Any();
    }

    // ============================================================
    // STATUS HELPERS
    // ============================================================

    private static bool IsActiveAppointment(string? status)
    {
        return IsScheduled(status);
    }

    private static bool IsScheduled(string? status)
    {
        return string.Equals(
            status?.Trim(),
            "Scheduled",
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsCancelled(string? status)
    {
        return string.Equals(
            status?.Trim(),
            "Cancelled",
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsCompleted(string? status)
    {
        return string.Equals(
            status?.Trim(),
            "Completed",
            StringComparison.OrdinalIgnoreCase);
    }

    // ============================================================
    // TEXT SEARCH HELPER
    // ============================================================

    private static bool ContainsText(
        string? source,
        string searchTerm)
    {
        return !string.IsNullOrWhiteSpace(source) &&
               source.IndexOf(
                   searchTerm,
                   StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
