
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories
{
    public class PatientRepository : JsonRepository<Patient>
    {
        public PatientRepository() : base("Patients")
        {
        }

        public int RegisterPatient(Patient patient)
        {
            ArgumentNullException.ThrowIfNull(patient);

            if (!patient.IsValid())
                throw new ArgumentException("Patient information is invalid.");

            if (PatientNumberExists(patient.PatientNumber))
                throw new InvalidOperationException(
                    "Patient number already exists.");

            return Insert(patient);
        }

        public Patient? GetByPatientNumber(string patientNumber)
        {
            if (string.IsNullOrWhiteSpace(patientNumber))
                return null;

            return FindFirst(patient =>
                string.Equals(
                    patient.PatientNumber,
                    patientNumber.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool PatientNumberExists(string patientNumber)
        {
            return GetByPatientNumber(patientNumber) != null;
        }

        public Patient? GetByPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return null;

            return FindFirst(patient =>
                patient.Phone == phone.Trim());
        }

        public Patient? GetByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return FindFirst(patient =>
                string.Equals(
                    patient.Email,
                    email.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Patient> GetActivePatients()
        {
            return Find(patient => patient.IsActive);
        }

        public List<Patient> GetInactivePatients()
        {
            return Find(patient => !patient.IsActive);
        }

        public List<Patient> SearchPatients(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            string term = searchTerm.Trim().ToLowerInvariant();

            return Find(patient =>
                (patient.FirstName ?? "").ToLowerInvariant().Contains(term) ||
                (patient.LastName ?? "").ToLowerInvariant().Contains(term) ||
                (patient.PatientNumber ?? "").ToLowerInvariant().Contains(term) ||
                (patient.Phone ?? "").ToLowerInvariant().Contains(term) ||
                (patient.Email ?? "").ToLowerInvariant().Contains(term));
        }

        public List<Patient> GetPatientsByGender(string gender)
        {
            if (string.IsNullOrWhiteSpace(gender))
                return new List<Patient>();

            return Find(patient =>
                string.Equals(
                    patient.Gender,
                    gender,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<Patient> GetPatientsByBloodGroup(string bloodGroup)
        {
            if (string.IsNullOrWhiteSpace(bloodGroup))
                return new List<Patient>();

            return Find(patient =>
                string.Equals(
                    patient.BloodGroup,
                    bloodGroup,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool UpdatePatient(Patient patient)
        {
            ArgumentNullException.ThrowIfNull(patient);

            if (patient.Id <= 0 || !patient.IsValid())
                return false;

            var existing = GetByPatientNumber(patient.PatientNumber);

            if (existing != null && existing.Id != patient.Id)
                throw new InvalidOperationException(
                    "Patient number belongs to another patient.");

            return Update(patient.Id, patient);
        }

        public bool DeactivatePatient(int patientId)
        {
            var patient = GetById(patientId);

            if (patient == null)
                return false;

            patient.Deactivate();

            return Update(patientId, patient);
        }

        public bool ActivatePatient(int patientId)
        {
            var patient = GetById(patientId);

            if (patient == null)
                return false;

            patient.Activate();

            return Update(patientId, patient);
        }

        public bool DeletePatient(int patientId)
        {
            return Delete(patientId);
        }

        public int GetPatientCount()
        {
            return Count();
        }

        public int GetActivePatientCount()
        {
            return GetActivePatients().Count;
        }

        public List<Patient> GetPatientsRegisteredToday()
        {
            return Find(patient =>
                patient.RegistrationDate.Date == DateTime.Today);
        }

        public List<Patient> GetPatientsRegisteredBetween(
            DateTime startDate,
            DateTime endDate)
        {
            if (endDate < startDate)
                throw new ArgumentException("Invalid date range.");

            return Find(patient =>
                patient.RegistrationDate.Date >= startDate.Date &&
                patient.RegistrationDate.Date <= endDate.Date);
        }
    }
}
