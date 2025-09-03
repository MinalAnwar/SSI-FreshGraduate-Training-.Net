using System;
using System.Collections.Generic;

namespace LibraryManagementActivity
{
    public interface ILibraryUserService
    {
        User AddUser(CreateUserDto user);
        List<User> ListUsers();
        User? GetUserById(int userId);
        void UpdateUser(int userId, string name, string email);

        void DeleteUser(int userId);

    }
}