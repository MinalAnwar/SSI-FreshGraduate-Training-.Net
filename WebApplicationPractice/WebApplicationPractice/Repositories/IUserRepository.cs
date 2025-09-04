using LibraryManagementActivity.Models;

namespace LibraryManagementActivity.Repositories
{
    public interface IUserRepository
    {
        User AddUser(User user);
        UserDetailsDto? GetUserById(int id);
        User? FindUserByEmail(string email);
        User? GetFullUserById(int id);
        List<UserDetailsDto> GetAllUsers();

        void UpdateUser(User user, UpdateUserDto userDto);
        void DeleteUser(int id);
        void Save();
    }
}
