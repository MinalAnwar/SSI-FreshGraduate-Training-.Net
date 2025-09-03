using System;

namespace LibraryManagementActivity
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }

        public User(int userId, string name, string email)
        {
            UserId = userId;
            Name = name;
            Email = email;
        }

        public void UpdateDetails(string name, string email)
        {
            Name = name;
            Email = email;
        }

        
        
    }
}