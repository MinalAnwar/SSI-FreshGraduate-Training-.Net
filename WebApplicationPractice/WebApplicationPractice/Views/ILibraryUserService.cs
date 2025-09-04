using LibraryManagementActivity.Models;

namespace LibraryManagementActivity.Views
{
    public interface ILibraryUserService
    {
        User AddUser(CreateUserDto user);
        List<UserDetailsDto> ListUsers();
        UserDetailsDto? GetUserById(int userId);
        void UpdateUser(int userId, UpdateUserDto userDto);
        void DeleteUser(int userId);

    }
}