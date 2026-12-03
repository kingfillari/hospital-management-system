
using System;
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
        [StringLength(150)]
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
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        [StringLength(40)]
        public string Role { get; set; } = "Receptionist";

        public bool IsActive { get; set; } = true;

        public bool MustChangePassword { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? LastLoginAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public string? ProfileImagePath { get; set; }

        public string? Notes { get; set; }

        public User()
        {
        }

        public User(string username, string fullName, string email,
            string passwordHash, string role)
        {
            Username = username;
            FullName = fullName;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
            CreatedAt = DateTime.Now;
            IsActive = true;
        }

        public bool IsAdministrator()
        {
            return Role.Equals("Administrator",
                StringComparison.OrdinalIgnoreCase);
        }

        public bool HasRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return false;

            return Role.Equals(role, StringComparison.OrdinalIgnoreCase);
        }

        public bool CanLogin()
        {
            return IsActive &&
                   !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(PasswordHash);
        }

        public void RecordLogin()
        {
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
                throw new ArgumentException("Role is required.");

            Role = newRole.Trim();
            UpdatedAt = DateTime.Now;
        }

        public void ChangePasswordHash(string newPasswordHash)
        {
            if (string.IsNullOrWhiteSpace(newPasswordHash))
                throw new ArgumentException("Password hash is required.");

            PasswordHash = newPasswordHash;
            MustChangePassword = false;
            UpdatedAt = DateTime.Now;
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   Username.Length >= 3 &&
                   !string.IsNullOrWhiteSpace(FullName) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   Email.Contains("@") &&
                   !string.IsNullOrWhiteSpace(PasswordHash) &&
                   !string.IsNullOrWhiteSpace(Role);
        }

        public string GetDisplayName()
        {
            return $"{FullName} ({Role})";
        }

        public override string ToString()
        {
            return Username + " - " + FullName;
        }
    }
}
