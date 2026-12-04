
using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Data.Repositories
{
    public class UserRepository : JsonRepository<User>
    {
        public UserRepository() : base("Users")
        {
        }

        public int CreateUser(User user)
        {
            ArgumentNullException.ThrowIfNull(user);

            if (!user.IsValid())
                throw new ArgumentException(
                    "User information is invalid.",
                    nameof(user));

            string username = user.Username.Trim();

            if (UsernameExists(username))
                throw new InvalidOperationException(
                    "Username already exists.");

            if (!string.IsNullOrWhiteSpace(user.Email) &&
                EmailExists(user.Email))
            {
                throw new InvalidOperationException(
                    "Email address already exists.");
            }

            return Insert(user);
        }

        public User? GetUserByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            string normalizedUsername = username.Trim();

            return FindFirst(user =>
                string.Equals(
                    user.Username?.Trim(),
                    normalizedUsername,
                    StringComparison.OrdinalIgnoreCase));
        }

        public User? GetUserByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            string normalizedEmail = email.Trim();

            return FindFirst(user =>
                string.Equals(
                    user.Email?.Trim(),
                    normalizedEmail,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool UsernameExists(string username)
        {
            return GetUserByUsername(username) != null;
        }

        public bool EmailExists(string email)
        {
            return GetUserByEmail(email) != null;
        }

        public List<User> GetActiveUsers()
        {
            return Find(user => user.IsActive);
        }

        public List<User> GetInactiveUsers()
        {
            return Find(user => !user.IsActive);
        }

        public List<User> GetUsersByRole(string role)
        {
            if (string.IsNullOrWhiteSpace(role))
                return new List<User>();

            string normalizedRole = role.Trim();

            return Find(user =>
                string.Equals(
                    user.Role?.Trim(),
                    normalizedRole,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<User> SearchUsers(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            string term = searchTerm.Trim();

            return Find(user =>
                ContainsText(user.Username, term) ||
                ContainsText(user.FullName, term) ||
                ContainsText(user.Email, term) ||
                ContainsText(user.Role, term));
        }

        public bool UpdateUser(User user)
        {
            ArgumentNullException.ThrowIfNull(user);

            if (user.Id <= 0 || !user.IsValid())
                return false;

            User? existingUser = GetById(user.Id);

            if (existingUser == null)
                return false;

            User? usernameOwner = GetUserByUsername(user.Username);

            if (usernameOwner != null &&
                usernameOwner.Id != user.Id)
            {
                throw new InvalidOperationException(
                    "Username is already used.");
            }

            if (!string.IsNullOrWhiteSpace(user.Email))
            {
                User? emailOwner = GetUserByEmail(user.Email);

                if (emailOwner != null &&
                    emailOwner.Id != user.Id)
                {
                    throw new InvalidOperationException(
                        "Email address is already used.");
                }
            }

            return Update(user.Id, user);
        }

        public bool ChangeUserStatus(int userId, bool active)
        {
            if (userId <= 0)
                return false;

            User? user = GetById(userId);

            if (user == null)
                return false;

            if (user.IsActive == active)
                return true;

            if (active)
                user.Activate();
            else
                user.Deactivate();

            return Update(userId, user);
        }

        public bool DeleteUser(int userId)
        {
            if (userId <= 0)
                return false;

            return Delete(userId);
        }

        public int GetActiveUserCount()
        {
            return GetActiveUsers().Count;
        }

        public int GetAdministratorCount()
        {
            return GetUsersByRole("Administrator").Count;
        }

        public bool RecordUserLogin(int userId)
        {
            if (userId <= 0)
                return false;

            User? user = GetById(userId);

            if (user == null || !user.CanLogin())
                return false;

            user.RecordLogin();

            return Update(userId, user);
        }

        public List<User> GetRecentlyCreatedUsers(int count)
        {
            if (count <= 0)
                return new List<User>();

            return GetAll()
                .OrderByDescending(user => user.CreatedAt)
                .Take(count)
                .ToList();
        }

        private static bool ContainsText(
            string? source,
            string searchTerm)
        {
            return !string.IsNullOrWhiteSpace(source) &&
                   source.Contains(
                       searchTerm,
                       StringComparison.OrdinalIgnoreCase);
        }
    }
}
