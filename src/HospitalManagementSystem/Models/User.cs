
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(150, MinimumLength = 2)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        // Store a secure password hash, never a plain-text password.
        [Required]
        [StringLength(500)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(40, MinimumLength = 2)]
        public string Role { get; set; } = "Receptionist";

        public bool IsActive { get; set; } = true;

        public bool MustChangePassword { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? LastLoginAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [StringLength(150)]
        public string? CreatedBy { get; set; }

        [StringLength(500)]
        public string? ProfileImagePath { get; set; }

        [StringLength(2000)]
        public string? Notes { get; set; }

        public User()
        {
        }

        public User(
            string username,
            string fullName,
            string email,
            string passwordHash,
            string role)
        {
            Username = username?.Trim() ?? string.Empty;
            FullName = fullName?.Trim() ?? string.Empty;
            Email = email?.Trim() ?? string.Empty;
            PasswordHash = passwordHash ?? string.Empty;
            Role = role?.Trim() ?? string.Empty;

            CreatedAt = DateTime.Now;
            IsActive = true;
        }

        public bool IsAdministrator()
        {
            return string.Equals(
                Role?.Trim(),
                "Administrator",
                StringComparison.OrdinalIgnoreCase);
        }

        public bool HasRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return false;

            return string.Equals(
                Role?.Trim(),
                role.Trim(),
                StringComparison.OrdinalIgnoreCase);
        }

        public bool CanLogin()
        {
            return IsActive &&
                   !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(PasswordHash) &&
                   !string.IsNullOrWhiteSpace(Role);
        }

        public void RecordLogin()
        {
            if (!CanLogin())
                throw new InvalidOperationException(
                    "This account is not permitted to log in.");

            LastLoginAt = DateTime.Now;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.Now;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.Now;
        }

        public void ChangeRole(string newRole)
        {
            if (string.IsNullOrWhiteSpace(newRole))
                throw new ArgumentException(
                    "Role is required.", nameof(newRole));

            string normalizedRole = newRole.Trim();

            if (normalizedRole.Length < 2 || normalizedRole.Length > 40)
                throw new ArgumentException(
                    "Role must contain between 2 and 40 characters.");

            Role = normalizedRole;
            UpdatedAt = DateTime.Now;
        }

        public void ChangePasswordHash(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
                throw new ArgumentException(
                    "Password hash is required.", nameof(newPasswordHash));

            if (newPasswordHash.Length > 500)
                throw new ArgumentException(
                    "Password hash cannot exceed 500 characters.");

            PasswordHash = newPasswordHash;
            MustChangePassword = false;
            UpdatedAt = DateTime.Now;
        }

        public void UpdateProfile(
            string fullName,
            string email,
            string phone)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required.");

            FullName = fullName.Trim();
            Email = email?.Trim() ?? string.Empty;
            Phone = phone?.Trim() ?? string.Empty;

            if (!ValidateProperty(nameof(FullName)) ||
                !ValidateProperty(nameof(Email)) ||
                !ValidateProperty(nameof(Phone)))
            {
                throw new ArgumentException(
                    "Profile information contains invalid values.");
            }

            UpdatedAt = DateTime.Now;
        }

        public void UpdateUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.");

            Username = username.Trim();

            if (!ValidateProperty(nameof(Username)))
                throw new ArgumentException(
                    "Username must contain between 3 and 50 characters.");

            UpdatedAt = DateTime.Now;
        }

        public void UpdateProfileImage(string? imagePath)
        {
            if (imagePath?.Trim().Length > 500)
                throw new ArgumentException(
                    "Profile image path cannot exceed 500 characters.");

            ProfileImagePath = NormalizeOptional(imagePath);
            UpdatedAt = DateTime.Now;
        }

        public void UpdateNotes(string? notes)
        {
            if (notes?.Trim().Length > 2000)
                throw new ArgumentException(
                    "Notes cannot exceed 2000 characters.");

            Notes = NormalizeOptional(notes);
            UpdatedAt = DateTime.Now;
        }

        public bool IsValid()
        {
            NormalizeFields();

            var validationContext = new ValidationContext(this);
            var validationResults = new List<ValidationResult>();

            bool annotationsValid = Validator.TryValidateObject(
                this,
                validationContext,
                validationResults,
                validateAllProperties: true);

            bool datesValid =
                CreatedAt != default &&
                CreatedAt <= DateTime.Now &&
                (!LastLoginAt.HasValue ||
                 LastLoginAt.Value <= DateTime.Now) &&
                (!UpdatedAt.HasValue ||
                 UpdatedAt.Value <= DateTime.Now);

            return annotationsValid &&
                   datesValid &&
                   Id >= 0;
        }

        public void NormalizeFields()
        {
            Username = Username?.Trim() ?? string.Empty;
            FullName = FullName?.Trim() ?? string.Empty;
            Email = Email?.Trim() ?? string.Empty;
            Phone = Phone?.Trim() ?? string.Empty;
            Role = Role?.Trim() ?? string.Empty;

            CreatedBy = NormalizeOptional(CreatedBy);
            ProfileImagePath = NormalizeOptional(ProfileImagePath);
            Notes = NormalizeOptional(Notes);
        }

        private bool ValidateProperty(string propertyName)
        {
            var context = new ValidationContext(this)
            {
                MemberName = propertyName
            };

            var results = new List<ValidationResult>();

            object? value = GetType()
                .GetProperty(propertyName)?
                .GetValue(this);

            return Validator.TryValidateProperty(
                value,
                context,
                results);
        }

        private static string? NormalizeOptional(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        public string GetDisplayName()
        {
            return $"{FullName} ({Role})";
        }

        public override string ToString()
        {
            return $"{Username} - {FullName}";
        }
    }
}
