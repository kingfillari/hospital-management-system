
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
                    "Appointment information is invalid.");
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
            {
                return null;
            }

            return FindFirst(appointment =>
                string.Equals(
                    appointment.AppointmentNumber,
                    number.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Appointment> GetByPatient(int patientId)
        {
            return Find(appointment =>
                appointment.PatientId == patientId);
        }

        public List<Appointment> GetByDoctor(int doctorId)
        {
            return Find(appointment =>
                appointment.DoctorId == doctorId);
        }

        public List<Appointment> GetByDepartment(int departmentId)
        {
            return Find(appointment =>
                appointment.DepartmentId == departmentId);
        }

        public List<Appointment> GetAppointmentsByStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return new List<Appointment>();
            }

            return Find(appointment =>
                string.Equals(
                    appointment.Status,
                    status.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Appointment> GetAppointmentsForDate(DateTime date)
        {
            return Find(appointment =>
                appointment.AppointmentDate.Date == date.Date);
        }

        public List<Appointment> GetUpcomingAppointments()
        {
            return Find(appointment =>
                appointment.IsUpcoming() &&
                !string.Equals(
                    appointment.Status,
                    "Cancelled",
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(
                    appointment.Status,
                    "Completed",
                    StringComparison.OrdinalIgnoreCase))
                .OrderBy(appointment => appointment.AppointmentDate)
                .ThenBy(appointment => appointment.AppointmentTime)
                .ToList();
        }

        public List<Appointment> SearchAppointments(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return GetAll();
            }

            string search = term.Trim().ToLowerInvariant();

            return Find(appointment =>
                (appointment.AppointmentNumber ?? "").ToLowerInvariant().Contains(search) ||
                (appointment.PatientName ?? "").ToLowerInvariant().Contains(search) ||
                (appointment.DoctorName ?? "").ToLowerInvariant().Contains(search) ||
                (appointment.DepartmentName ?? "").ToLowerInvariant().Contains(search) ||
                (appointment.Status ?? "").ToLowerInvariant().Contains(search));
        }

        public bool UpdateAppointment(Appointment appointment)
        {
            ArgumentNullException.ThrowIfNull(appointment);

            if (appointment.Id <= 0 || !appointment.IsValid())
            {
                return false;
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
            var appointment = GetById(appointmentId);

            if (appointment == null)
            {
                return false;
            }

            appointment.MarkCompleted();

            return Update(appointmentId, appointment);
        }

        public bool CancelAppointment(
            int appointmentId,
            string reason)
        {
            var appointment = GetById(appointmentId);

            if (appointment == null)
            {
                return false;
            }

            appointment.Cancel(reason);

            return Update(appointmentId, appointment);
        }

        public bool DeleteAppointment(int appointmentId)
        {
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
                !string.Equals(
                    existing.Status,
                    "Cancelled",
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(
                    existing.Status,
                    "Completed",
                    StringComparison.OrdinalIgnoreCase))
                .Any();
        }
    }
}
