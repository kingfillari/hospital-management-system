
using System;
using System.Security.Cryptography;
using HospitalManagementSystem.Data.Repositories;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public class AuthenticationService
    {
        private readonly UserRepository userRepository;

        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 210000;

        public AuthenticationService()
        {
            userRepository = new UserRepository();
        }

        public User? Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.");

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required.");

            User? user =
                userRepository.GetUserByUsername(username.Trim());

            if (user == null)
                return null;

            if (!user.CanLogin())
                return null;

            if (!VerifyPassword(password, user.PasswordHash))
                return null;

            user.RecordLogin();

            userRepository.UpdateUser(user);

            return user;
        }

        public int RegisterUser(
            string username,
            string fullName,
            string email,
            string phone,
            string password,
            string role)
        {
            ValidatePassword(password);

            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.");

            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("User role is required.");

            if (userRepository.UsernameExists(username))
                throw new InvalidOperationException(
                    "Username is already registered.");

            if (userRepository.EmailExists(email))
                throw new InvalidOperationException(
                    "Email is already registered.");

            User user = new User
            {
                Username = username.Trim(),
                FullName = fullName.Trim(),
                Email = email.Trim(),
                Phone = phone?.Trim() ?? "",
                Role = role.Trim(),
                IsActive = true,
                MustChangePassword = true,
                CreatedAt = DateTime.UtcNow
            };

            user.ChangePasswordHash(HashPassword(password));

            return userRepository.CreateUser(user);
        }

        public bool ChangePassword(
            int userId,
            string currentPassword,
            string newPassword)
        {
            if (userId <= 0)
                return false;

            User? user = userRepository.GetById(userId);

            if (user == null)
                return false;

            if (!VerifyPassword(currentPassword, user.PasswordHash))
                return false;

            ValidatePassword(newPassword);

            user.ChangePasswordHash(HashPassword(newPassword));
            user.MustChangePassword = false;

            return userRepository.UpdateUser(user);
        }

        public bool ResetPassword(int userId, string newPassword)
        {
            ValidatePassword(newPassword);

            if (userId <= 0)
                return false;

            User? user = userRepository.GetById(userId);

            if (user == null)
                return false;

            user.ChangePasswordHash(HashPassword(newPassword));
            user.MustChangePassword = true;

            return userRepository.UpdateUser(user);
        }

        public bool DeactivateAccount(int userId)
        {
            return userId > 0 &&
                   userRepository.ChangeUserStatus(userId, false);
        }

        public bool ActivateAccount(int userId)
        {
            return userId > 0 &&
                   userRepository.ChangeUserStatus(userId, true);
        }

        public bool HasPermission(int userId, string requiredRole)
        {
            if (userId <= 0 ||
                string.IsNullOrWhiteSpace(requiredRole))
            {
                return false;
            }

            User? user = userRepository.GetById(userId);

            if (user == null || !user.CanLogin())
                return false;

            // IsAdministrator is a method, not a property.
            return user.HasRole(requiredRole) ||
                   user.IsAdministrator();
        }

        public User? GetUser(int userId)
        {
            if (userId <= 0)
                return null;

            return userRepository.GetById(userId);
        }

        public bool Logout(int userId)
        {
            return userId > 0 &&
                   userRepository.GetById(userId) != null;
        }

        public string HashPassword(string password)
        {
            ValidatePassword(password);

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return string.Join(
                "$",
                "PBKDF2",
                Iterations,
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        public bool VerifyPassword(
            string password,
            string storedPasswordHash)
        {
            if (string.IsNullOrEmpty(password) ||
                string.IsNullOrWhiteSpace(storedPasswordHash))
            {
                return false;
            }

            try
            {
                string[] parts = storedPasswordHash.Split('$');

                if (parts.Length != 4 || parts[0] != "PBKDF2")
                    return false;

                if (!int.TryParse(parts[1], out int iterations))
                    return false;

                if (iterations < 100000 || iterations > 1000000)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash =
                    Convert.FromBase64String(parts[3]);

                if (expectedHash.Length == 0)
                    return false;

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expectedHash.Length);

                return CryptographicOperations.FixedTimeEquals(
                    actualHash,
                    expectedHash);
            }
            catch
            {
                return false;
            }
        }

        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 10)
            {
                throw new ArgumentException(
                    "Password must contain at least 10 characters.");
            }
        }
    }
}
