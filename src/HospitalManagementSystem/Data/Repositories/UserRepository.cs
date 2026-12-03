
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
                throw new ArgumentException("User information is invalid.");

            if (UsernameExists(user.Username))
                throw new InvalidOperationException("Username already exists.");

            return Insert(user);
        }

        public User? GetUserByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return null;

            return FindFirst(user =>
                string.Equals(
                    user.Username,
                    username.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        public User? GetUserByEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return FindFirst(user =>
                string.Equals(
                    user.Email,
                    email.Trim(),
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

            return Find(user =>
                string.Equals(
                    user.Role,
                    role,
                    StringComparison.OrdinalIgnoreCase));
        }

        public List<User> SearchUsers(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            string term = searchTerm.Trim().ToLowerInvariant();

            return Find(user =>
                (user.Username ?? "").ToLowerInvariant().Contains(term) ||
                (user.FullName ?? "").ToLowerInvariant().Contains(term) ||
                (user.Email ?? "").ToLowerInvariant().Contains(term) ||
                (user.Role ?? "").ToLowerInvariant().Contains(term));
        }

        public bool UpdateUser(User user)
        {
            ArgumentNullException.ThrowIfNull(user);

            if (user.Id <= 0)
                return false;

            if (!user.IsValid())
                return false;

            var existing = GetUserByUsername(user.Username);

            if (existing != null && existing.Id != user.Id)
                throw new InvalidOperationException("Username is already used.");

            return Update(user.Id, user);
        }

        public bool ChangeUserStatus(int userId, bool active)
        {
            var user = GetById(userId);

            if (user == null)
                return false;

            if (active)
                user.Activate();
            else
                user.Deactivate();

            return Update(userId, user);
        }

        public bool DeleteUser(int userId)
        {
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
            var user = GetById(userId);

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
    }
}
