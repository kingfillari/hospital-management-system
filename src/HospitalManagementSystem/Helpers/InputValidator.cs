
using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace HospitalManagementSystem.Helpers
{
    public static class InputValidator
    {
        public static bool IsRequired(string? value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        public static bool IsValidName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            string normalized = name.Trim();

            return normalized.Length >= 2 &&
                   normalized.Length <= 50 &&
                   Regex.IsMatch(
                       normalized,
                       @"^[\p{L}][\p{L}\s'-]*$");
        }

        public static bool IsValidEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            if (email.Length > 254)
                return false;

            return Regex.IsMatch(
                email.Trim(),
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public static bool IsValidPhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            string normalized =
                Regex.Replace(phone.Trim(), @"[\s()-]", "");

            return Regex.IsMatch(
                normalized,
                @"^\+?[0-9]{7,15}$");
        }

        public static bool IsValidPassword(string? password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            return password.Length >= 10 &&
                   password.Length <= 128;
        }

        public static bool IsValidUsername(string? username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            return Regex.IsMatch(
                username.Trim(),
                @"^[a-zA-Z0-9_.-]{4,30}$");
        }

        public static bool IsValidPositiveInteger(string? value)
        {
            return int.TryParse(
                       value,
                       NumberStyles.Integer,
                       CultureInfo.InvariantCulture,
                       out int result)
                   && result > 0;
        }

        public static bool IsValidNonNegativeInteger(string? value)
        {
            return int.TryParse(
                       value,
                       NumberStyles.Integer,
                       CultureInfo.InvariantCulture,
                       out int result)
                   && result >= 0;
        }

        public static bool IsValidDecimal(string? value)
        {
            return decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out _);
        }

        public static bool IsValidPositiveDecimal(string? value)
        {
            return decimal.TryParse(
                       value,
                       NumberStyles.Number,
                       CultureInfo.CurrentCulture,
                       out decimal result)
                   && result > 0;
        }

        public static bool IsValidAmount(string? value)
        {
            return decimal.TryParse(
                       value,
                       NumberStyles.Number,
                       CultureInfo.CurrentCulture,
                       out decimal result)
                   && result >= 0;
        }

        public static bool IsValidDate(string? value)
        {
            return DateTime.TryParse(
                value,
                CultureInfo.CurrentCulture,
                DateTimeStyles.None,
                out _);
        }

        public static bool IsValidPastOrPresentDate(DateTime date)
        {
            return date != DateTime.MinValue &&
                   date.Date <= DateTime.Today;
        }

        public static bool IsValidFutureOrPresentDate(DateTime date)
        {
            return date != DateTime.MinValue &&
                   date.Date >= DateTime.Today;
        }

        public static bool IsWithinLength(
            string? value,
            int minimumLength,
            int maximumLength)
        {
            if (value == null ||
                minimumLength < 0 ||
                maximumLength < minimumLength)
                return false;

            return value.Trim().Length >= minimumLength &&
                   value.Trim().Length <= maximumLength;
        }

        public static bool ContainsOnlyDigits(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return Regex.IsMatch(value, @"^[0-9]+$");
        }

        public static bool ContainsOnlyLetters(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            return Regex.IsMatch(
                value.Trim(),
                @"^[\p{L}\s'-]+$");
        }

        public static bool IsValidTime(string? value)
        {
            return TimeSpan.TryParse(
                       value,
                       CultureInfo.CurrentCulture,
                       out TimeSpan time)
                   && time >= TimeSpan.Zero
                   && time < TimeSpan.FromDays(1);
        }

        public static bool IsValidBloodGroup(string? bloodGroup)
        {
            string[] validGroups =
            {
                "A+",
                "A-",
                "B+",
                "B-",
                "AB+",
                "AB-",
                "O+",
                "O-",
                "Unknown"
            };

            if (string.IsNullOrWhiteSpace(bloodGroup))
                return false;

            return Array.Exists(
                validGroups,
                group => group.Equals(
                    bloodGroup.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public static bool IsValidGender(string? gender)
        {
            string[] validGenders =
            {
                "Male",
                "Female",
                "Other"
            };

            if (string.IsNullOrWhiteSpace(gender))
                return false;

            return Array.Exists(
                validGenders,
                item => item.Equals(
                    gender.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public static string NormalizeText(string? value)
        {
            return (value ?? "").Trim();
        }

        public static string NormalizeEmail(string? email)
        {
            return NormalizeText(email).ToLowerInvariant();
        }

        public static string NormalizePhone(string? phone)
        {
            return Regex.Replace(
                NormalizeText(phone),
                @"[\s()-]",
                "");
        }

        public static bool IsValidDateRange(
            DateTime startDate,
            DateTime endDate)
        {
            return startDate != DateTime.MinValue &&
                   endDate != DateTime.MinValue &&
                   endDate.Date >= startDate.Date;
        }

        public static bool IsValidPercentage(decimal percentage)
        {
            return percentage >= 0 && percentage <= 100;
        }

        public static bool IsValidUrl(string? url)
        {
            return Uri.TryCreate(
                       url,
                       UriKind.Absolute,
                       out Uri? result)
                   && (result.Scheme == Uri.UriSchemeHttp ||
                       result.Scheme == Uri.UriSchemeHttps);
        }
    }
}
