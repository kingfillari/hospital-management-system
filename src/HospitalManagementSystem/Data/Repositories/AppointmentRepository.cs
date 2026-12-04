
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories
{
    public class AppointmentRepository : JsonRepository<Appointment>
    {
        public AppointmentRepository() : base("Appointments")
        {
        }

        public int ScheduleAppointment(Appointment appointment)
        {
            ArgumentNullException.ThrowIfNull(appointment);

            if (!appointment.IsValid())
            {
                throw new ArgumentException(
                    "Appointment information is invalid.",
                    nameof(appointment));
            }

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

            return Insert(appointment);
        }

        public Appointment? GetByAppointmentNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return null;

            string normalizedNumber = number.Trim();

            return FindFirst(appointment =>
                string.Equals(
                    appointment.AppointmentNumber,
                    normalizedNumber,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool AppointmentNumberExists(string number)
        {
            return GetByAppointmentNumber(number) != null;
        }

        public List<Appointment> GetByPatient(int patientId)
        {
            if (patientId <= 0)
                return new List<Appointment>();

            return Find(appointment =>
                appointment.PatientId == patientId);
        }

        public List<Appointment> GetByDoctor(int doctorId)
        {
            if (doctorId <= 0)
                return new List<Appointment>();

            return Find(appointment =>
                appointment.DoctorId == doctorId);
        }

        public List<Appointment> GetByDepartment(int departmentId)
        {
            if (departmentId <= 0)
                return new List<Appointment>();

            return Find(appointment =>
                appointment.DepartmentId == departmentId);
        }

        public List<Appointment> GetAppointmentsByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return new List<Appointment>();

            string normalizedStatus = status.Trim();

            return Find(appointment =>
                string.Equals(
                    appointment.Status,
                    normalizedStatus,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Appointment> GetAppointmentsForDate(DateTime date)
        {
            return Find(appointment =>
                appointment.AppointmentDate.Date == date.Date)
                .OrderBy(appointment => appointment.AppointmentTime)
                .ToList();
        }

        public List<Appointment> GetUpcomingAppointments()
        {
            return Find(appointment =>
                appointment.IsUpcoming() &&
                !IsCancelledOrCompleted(appointment.Status))
                .OrderBy(appointment => appointment.AppointmentDate)
                .ThenBy(appointment => appointment.AppointmentTime)
                .ToList();
        }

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
                ContainsText(appointment.Status, search));
        }

        public bool UpdateAppointment(Appointment appointment)
        {
            ArgumentNullException.ThrowIfNull(appointment);

            if (appointment.Id <= 0 || !appointment.IsValid())
                return false;

            Appointment? existingAppointment = GetById(appointment.Id);

            if (existingAppointment == null)
                return false;

            Appointment? duplicate =
                GetByAppointmentNumber(appointment.AppointmentNumber);

            if (duplicate != null && duplicate.Id != appointment.Id)
            {
                throw new InvalidOperationException(
                    "Another appointment already uses this appointment number.");
            }

            if (HasDoctorConflict(appointment))
            {
                throw new InvalidOperationException(
                    "The doctor has another appointment at this time.");
            }

            return Update(appointment.Id, appointment);
        }

        public bool CompleteAppointment(int appointmentId)
        {
            if (appointmentId <= 0)
                return false;

            Appointment? appointment = GetById(appointmentId);

            if (appointment == null)
                return false;

            appointment.MarkCompleted();

            return Update(appointmentId, appointment);
        }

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

            appointment.Cancel(reason.Trim());

            return Update(appointmentId, appointment);
        }

        public bool DeleteAppointment(int appointmentId)
        {
            if (appointmentId <= 0)
                return false;

            return Delete(appointmentId);
        }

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

        private bool HasDoctorConflict(Appointment candidate)
        {
            return Find(existing =>
                existing.Id != candidate.Id &&
                existing.DoctorId == candidate.DoctorId &&
                existing.AppointmentDate.Date ==
                    candidate.AppointmentDate.Date &&
                existing.AppointmentTime == candidate.AppointmentTime &&
                !IsCancelledOrCompleted(existing.Status))
                .Any();
        }

        private static bool IsCancelledOrCompleted(string? status)
        {
            return string.Equals(
                       status,
                       "Cancelled",
                       StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(
                       status,
                       "Completed",
                       StringComparison.OrdinalIgnoreCase);
        }

        private static bool ContainsText(
            string? source,
            string searchTerm)
        {
            return !string.IsNullOrEmpty(source) &&
                   source.Contains(
                       searchTerm,
                       StringComparison.OrdinalIgnoreCase);
        }
    }
}
