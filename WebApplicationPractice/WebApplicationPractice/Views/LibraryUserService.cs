using System;
using System.Collections.Generic;

namespace LibraryManagementActivity
{
    public class LibraryUserService : ILibraryUserService
    {
        private List<User> _users { get; set; }
        public LibraryUserService()
        {
            _users = new List<User>();
        }

        public User AddUser(CreateUserDto user)
        {
            var existingUser = _users.Find(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase));

            if (existingUser != null)
            {
                throw new InvalidOperationException($"A user with email '{user.Email}' already exists.");
            }
            var newUserId = _users.Count + 1;
            var newuser = new User(newUserId, user.Name, user.Email);
            _users.Add(newuser);
            Console.WriteLine("User added successfully.");
            return newuser;
        }

        public List<User> ListUsers()
        {
            return _users;
        }

        public User? GetUserById(int userId)
        {
            return _users.Find(u => u.UserId == userId);
        }

        public void UpdateUser(int userId, string name, string email)
        {
            var user = GetUserById(userId);
            if (user == null)
                throw new InvalidOperationException("This user is not member of this library.");
            user.UpdateDetails(name, email);
            Console.WriteLine("User details updated successfully.");
            
        }
        
        public void DeleteUser(int userId)
        {
            var user = GetUserById(userId);
            if (user == null)
                throw new InvalidOperationException("This user is not member of this library.");
            _users.Remove(user);
            Console.WriteLine("User deleted successfully.");
        }

    }
}