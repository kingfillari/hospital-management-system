
using System;
using System.Collections.Generic;
using HospitalManagementSystem.Data.Repositories;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public class PatientService
    {
        private readonly PatientRepository patientRepository;

        public PatientService()
        {
            patientRepository = new PatientRepository();
        }

        public int RegisterPatient(Patient patient)
        {
            ArgumentNullException.ThrowIfNull(patient);

            ValidatePatient(patient);

            patient.RegistrationDate = DateTime.UtcNow;
            patient.IsActive = true;

            return patientRepository.RegisterPatient(patient);
        }

        public Patient? GetPatient(int patientId)
        {
            if (patientId <= 0)
                return null;

            return patientRepository.GetById(patientId);
        }

        public Patient? GetPatientByNumber(string patientNumber)
        {
            if (string.IsNullOrWhiteSpace(patientNumber))
                return null;

            return patientRepository.GetByPatientNumber(patientNumber);
        }

        public List<Patient> GetAllPatients()
        {
            return patientRepository.GetAll();
        }

        public List<Patient> GetActivePatients()
        {
            return patientRepository.GetActivePatients();
        }

        public List<Patient> SearchPatients(string searchTerm)
        {
            return patientRepository.SearchPatients(searchTerm);
        }

        public bool UpdatePatient(Patient patient)
        {
            ArgumentNullException.ThrowIfNull(patient);

            if (patient.Id <= 0)
                return false;

            ValidatePatient(patient);

            patient.UpdatedAt = DateTime.UtcNow;

            return patientRepository.UpdatePatient(patient);
        }

        public bool DeactivatePatient(int patientId)
        {
            if (patientId <= 0)
                return false;

            return patientRepository.DeactivatePatient(patientId);
        }

        public bool ActivatePatient(int patientId)
        {
            if (patientId <= 0)
                return false;

            return patientRepository.ActivatePatient(patientId);
        }

        public bool DeletePatient(int patientId)
        {
            if (patientId <= 0)
                return false;

            return patientRepository.DeletePatient(patientId);
        }

        public int GetPatientCount()
        {
            return patientRepository.GetPatientCount();
        }

        public int GetActivePatientCount()
        {
            return patientRepository.GetActivePatientCount();
        }

        public List<Patient> GetPatientsRegisteredToday()
        {
            return patientRepository.GetPatientsRegisteredToday();
        }

        public List<Patient> GetPatientsRegisteredBetween(
            DateTime startDate,
            DateTime endDate)
        {
            if (endDate < startDate)
                throw new ArgumentException("End date cannot precede start date.");

            return patientRepository.GetPatientsRegisteredBetween(
                startDate,
                endDate);
        }

        public PatientStatistics GetStatistics()
        {
            return new PatientStatistics
            {
                TotalPatients = patientRepository.GetPatientCount(),
                ActivePatients = patientRepository.GetActivePatientCount(),
                InactivePatients =
                    patientRepository.GetInactivePatients().Count,
                RegisteredToday =
                    patientRepository.GetPatientsRegisteredToday().Count
            };
        }

        private static void ValidatePatient(Patient patient)
        {
            if (!patient.IsValid())
                throw new ArgumentException(
                    "Patient information is incomplete or invalid.");

            if (string.IsNullOrWhiteSpace(patient.FirstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(patient.LastName))
                throw new ArgumentException("Last name is required.");

            if (string.IsNullOrWhiteSpace(patient.Phone))
                throw new ArgumentException("Phone number is required.");
        }
    }

    public class PatientStatistics
    {
        public int TotalPatients { get; set; }
        public int ActivePatients { get; set; }
        public int InactivePatients { get; set; }
        public int RegisteredToday { get; set; }

        public double ActivePercentage =>
            TotalPatients == 0
                ? 0
                : (double)ActivePatients / TotalPatients * 100;

        public override string ToString()
        {
            return
                $"Total: {TotalPatients}, " +
                $"Active: {ActivePatients}, " +
                $"Inactive: {InactivePatients}, " +
                $"Today: {RegisteredToday}";
        }
    }
}
