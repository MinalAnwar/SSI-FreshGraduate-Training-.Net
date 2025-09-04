using LibraryManagementActivity.Models;
using LibraryManagementActivity.Repositories;

namespace LibraryManagementActivity.Views
{
    public class LibraryUserService : ILibraryUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<LibraryUserService> _logger;
        public LibraryUserService(IUserRepository userRepository,ILogger<LibraryUserService> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
            _logger.LogInformation("LibraryUserService initialized.");
        }
        public User AddUser(CreateUserDto user)
        {
            _logger.LogInformation("Attempting to add user: {Email}", user.Email);
            var existingUser = _userRepository.FindUserByEmail(user.Email);

            if (existingUser != null)
            {
                _logger.LogWarning("User already exists with email: {Email}", user.Email);
                throw new InvalidOperationException($"A user with email '{user.Email}' already exists.");
            }
            var newuser = new User(user.Name, user.Email);
            _userRepository.AddUser(newuser);
            _userRepository.Save();
            _logger.LogInformation("User '{Name}' added successfully with email {Email}", newuser.Name, newuser.Email);
            return newuser;
        }

        public List<UserDetailsDto> ListUsers()
        {
            _logger.LogInformation("Listing all users. Total count: {Count}", _userRepository.GetAllUsers().Count);
            return _userRepository.GetAllUsers();
        }


        public void UpdateUser(int userId, UpdateUserDto userDto)
        {
            _logger.LogInformation("Attempting to update user with ID: {UserId}", userId);
            var user = _userRepository.GetFullUserById(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found with ID: {UserId}", userId);
                throw new InvalidOperationException("This user is not member of this library.");
            }
            _userRepository.UpdateUser(user, userDto);
            _userRepository.Save();
            _logger.LogInformation("User with ID: {UserId} updated successfully.", userId);
            
        }
        
        public UserDetailsDto? GetUserById(int userId)
        {
            _logger.LogInformation("Fetching user with ID: {UserId}", userId);
            return _userRepository.GetUserById(userId);
        }
        
        public void DeleteUser(int userId)
        {
            _logger.LogInformation("Attempting to delete user with ID: {UserId}", userId);
            var user = _userRepository.GetUserById(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found with ID: {UserId}", userId);
                throw new InvalidOperationException("This user is not member of this library.");
            }
            _userRepository.DeleteUser(user.UserId);
            _userRepository.Save();
            _logger.LogInformation("User with ID: {UserId} deleted successfully.", userId);
        }

    }
}