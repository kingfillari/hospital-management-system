
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Data.Repositories;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public class AppointmentService
    {
        private readonly AppointmentRepository appointmentRepository;
        private readonly PatientRepository patientRepository;
        private readonly DoctorRepository doctorRepository;
        private readonly DepartmentRepository departmentRepository;

        public AppointmentService()
        {
            appointmentRepository = new AppointmentRepository();
            patientRepository = new PatientRepository();
            doctorRepository = new DoctorRepository();
            departmentRepository = new DepartmentRepository();
        }

        public int ScheduleAppointment(Appointment appointment)
        {
            ArgumentNullException.ThrowIfNull(appointment);

            ValidateAppointment(appointment);

            Patient? patient =
                patientRepository.GetById(appointment.PatientId);

            Doctor? doctor =
                doctorRepository.GetById(appointment.DoctorId);

            if (patient == null || !patient.IsActive)
                throw new InvalidOperationException(
                    "Patient does not exist or is inactive.");

            if (doctor == null || !doctor.IsActive || !doctor.IsAvailable)
                throw new InvalidOperationException(
                    "Doctor is unavailable.");

            Department? department =
                departmentRepository.GetById(doctor.DepartmentId);

            if (department == null || !department.IsActive)
                throw new InvalidOperationException(
                    "Doctor's department is unavailable.");

            appointment.PatientName = patient.FullName;
            appointment.DoctorName = doctor.FullName;
            appointment.DepartmentId = department.Id;
            appointment.DepartmentName = department.Name;
            appointment.CreatedAt = DateTime.UtcNow;

            return appointmentRepository.ScheduleAppointment(appointment);
        }

        public Appointment? GetAppointment(int appointmentId)
        {
            if (appointmentId <= 0)
                return null;

            return appointmentRepository.GetById(appointmentId);
        }

        public List<Appointment> GetAllAppointments()
        {
            return appointmentRepository.GetAll();
        }

        public List<Appointment> GetUpcomingAppointments()
        {
            return appointmentRepository.GetUpcomingAppointments();
        }

        public List<Appointment> GetAppointmentsForDate(DateTime date)
        {
            return appointmentRepository.GetAppointmentsForDate(date);
        }

        public List<Appointment> GetAppointmentsByPatient(int patientId)
        {
            return appointmentRepository.GetByPatient(patientId);
        }

        public List<Appointment> GetAppointmentsByDoctor(int doctorId)
        {
            return appointmentRepository.GetByDoctor(doctorId);
        }

        public List<Appointment> SearchAppointments(string term)
        {
            return appointmentRepository.SearchAppointments(term);
        }

        public bool UpdateAppointment(Appointment appointment)
        {
            ArgumentNullException.ThrowIfNull(appointment);

            if (appointment.Id <= 0)
                return false;

            ValidateAppointment(appointment);

            Patient? patient =
                patientRepository.GetById(appointment.PatientId);

            Doctor? doctor =
                doctorRepository.GetById(appointment.DoctorId);

            if (patient == null || doctor == null)
                return false;

            if (!patient.IsActive || !doctor.IsActive || !doctor.IsAvailable)
                return false;

            appointment.PatientName = patient.FullName;
            appointment.DoctorName = doctor.FullName;
            appointment.DepartmentId = doctor.DepartmentId;
            appointment.DepartmentName = doctor.DepartmentName;
            appointment.UpdatedAt = DateTime.UtcNow;

            return appointmentRepository.UpdateAppointment(appointment);
        }

        public bool CompleteAppointment(int appointmentId)
        {
            return appointmentRepository.CompleteAppointment(appointmentId);
        }

        public bool CancelAppointment(int appointmentId, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException(
                    "Cancellation reason is required.");

            return appointmentRepository.CancelAppointment(
                appointmentId,
                reason.Trim());
        }

        public bool DeleteAppointment(int appointmentId)
        {
            return appointmentRepository.DeleteAppointment(appointmentId);
        }

        public int GetAppointmentCount()
        {
            return appointmentRepository.GetAppointmentCount();
        }

        public int GetTodayAppointmentCount()
        {
            return appointmentRepository.GetTodayAppointmentCount();
        }

        public int GetCompletedAppointmentCount()
        {
            return appointmentRepository.GetCompletedAppointmentCount();
        }

        public int GetCancelledAppointmentCount()
        {
            return appointmentRepository.GetCancelledAppointmentCount();
        }

        public AppointmentStatistics GetStatistics()
        {
            return new AppointmentStatistics
            {
                TotalAppointments = GetAppointmentCount(),
                TodayAppointments = GetTodayAppointmentCount(),
                UpcomingAppointments =
                    GetUpcomingAppointments().Count,
                CompletedAppointments =
                    GetCompletedAppointmentCount(),
                CancelledAppointments =
                    GetCancelledAppointmentCount()
            };
        }

        private static void ValidateAppointment(Appointment appointment)
        {
            if (!appointment.IsValid())
                throw new ArgumentException(
                    "Appointment information is invalid.");

            if (appointment.PatientId <= 0)
                throw new ArgumentException("Select a valid patient.");

            if (appointment.DoctorId <= 0)
                throw new ArgumentException("Select a valid doctor.");

            if (appointment.AppointmentDate.Date < DateTime.Today)
                throw new ArgumentException(
                    "Appointment date cannot be in the past.");

            if (appointment.AppointmentTime < TimeSpan.Zero ||
                appointment.AppointmentTime >= TimeSpan.FromDays(1))
                throw new ArgumentException(
                    "Appointment time is invalid.");
        }
    }

    public class AppointmentStatistics
    {
        public int TotalAppointments { get; set; }
        public int TodayAppointments { get; set; }
        public int UpcomingAppointments { get; set; }
        public int CompletedAppointments { get; set; }
        public int CancelledAppointments { get; set; }

        public int OtherAppointments =>
            Math.Max(
                0,
                TotalAppointments -
                CompletedAppointments -
                CancelledAppointments);
    }
}
