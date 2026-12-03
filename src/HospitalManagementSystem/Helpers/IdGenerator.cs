
using System;
using System.Security.Cryptography;

namespace HospitalManagementSystem.Helpers
{
    public static class IdGenerator
    {
        public static string GenerateId(string prefix)
        {
            if (string.IsNullOrWhiteSpace(prefix))
                throw new ArgumentException(
                    "ID prefix is required.");

            string normalizedPrefix =
                prefix.Trim().ToUpperInvariant();

            if (normalizedPrefix.Length > 10)
                throw new ArgumentException(
                    "ID prefix cannot exceed 10 characters.");

            string timestamp =
                DateTime.UtcNow.ToString("yyyyMMddHHmmss");

            string uniquePart =
                Convert.ToHexString(
                    RandomNumberGenerator.GetBytes(4));

            return $"{normalizedPrefix}-{timestamp}-{uniquePart}";
        }

        public static string GenerateUserId()
        {
            return GenerateId("USR");
        }

        public static string GeneratePatientId()
        {
            return GenerateId("PAT");
        }

        public static string GenerateDoctorId()
        {
            return GenerateId("DOC");
        }

        public static string GenerateDepartmentId()
        {
            return GenerateId("DEPT");
        }

        public static string GenerateAppointmentId()
        {
            return GenerateId("APT");
        }

        public static string GenerateAdmissionId()
        {
            return GenerateId("ADM");
        }

        public static string GenerateInvoiceId()
        {
            return GenerateId("INV");
        }

        public static string GeneratePaymentId()
        {
            return GenerateId("PAY");
        }

        public static string GenerateTransactionId()
        {
            return GenerateId("TXN");
        }

        public static string GenerateMedicalRecordId()
        {
            return GenerateId("MR");
        }

        public static string GeneratePrescriptionId()
        {
            return GenerateId("RX");
        }

        public static string GenerateStaffId()
        {
            return GenerateId("STF");
        }

        public static string GenerateBedId()
        {
            return GenerateId("BED");
        }

        public static string GenerateRoomId()
        {
            return GenerateId("ROOM");
        }

        public static string GenerateReportId()
        {
            return GenerateId("RPT");
        }

        public static string GenerateAuditId()
        {
            return GenerateId("AUD");
        }

        public static string GenerateBackupId()
        {
            return GenerateId("BKP");
        }

        public static string GenerateReferenceNumber()
        {
            return GenerateId("REF");
        }

        public static string GenerateVerificationCode(int length = 6)
        {
            if (length < 4 || length > 12)
                throw new ArgumentOutOfRangeException(
                    nameof(length),
                    "Verification code length must be between 4 and 12.");

            char[] digits = new char[length];

            for (int index = 0; index < length; index++)
            {
                digits[index] =
                    (char)('0' + RandomNumberGenerator.GetInt32(0, 10));
            }

            return new string(digits);
        }

        public static string GenerateTemporaryPassword(int length = 14)
        {
            const string characters =
                "ABCDEFGHJKLMNPQRSTUVWXYZ" +
                "abcdefghijkmnopqrstuvwxyz" +
                "23456789!@#$%";

            if (length < 12 || length > 64)
                throw new ArgumentOutOfRangeException(
                    nameof(length),
                    "Password length must be between 12 and 64.");

            char[] password = new char[length];

            for (int index = 0; index < length; index++)
            {
                int randomIndex =
                    RandomNumberGenerator.GetInt32(
                        characters.Length);

                password[index] = characters[randomIndex];
            }

            return new string(password);
        }

        public static bool IsValidGeneratedId(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return false;

            string[] parts = id.Split('-');

            if (parts.Length != 3)
                return false;

            if (parts[0].Length < 2 ||
                parts[0].Length > 10)
                return false;

            if (!DateTime.TryParseExact(
                parts[1],
                "yyyyMMddHHmmss",
                null,
                System.Globalization.DateTimeStyles.None,
                out _))
            {
                return false;
            }

            if (parts[2].Length != 8)
                return false;

            return uint.TryParse(
                parts[2],
                System.Globalization.NumberStyles.HexNumber,
                null,
                out _);
        }

        public static string GetPrefix(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return string.Empty;

            int separatorIndex = id.IndexOf('-');

            if (separatorIndex <= 0)
                return string.Empty;

            return id.Substring(0, separatorIndex);
        }

        public static string GetCurrentDateCode()
        {
            return DateTime.UtcNow.ToString("yyyyMMdd");
        }

        public static string GenerateDailyReference(string prefix)
        {
            if (string.IsNullOrWhiteSpace(prefix))
                throw new ArgumentException(
                    "Reference prefix is required.");

            return
                $"{prefix.Trim().ToUpperInvariant()}-" +
                $"{GetCurrentDateCode()}-" +
                $"{Convert.ToHexString(RandomNumberGenerator.GetBytes(4))}";
        }
    }
}
