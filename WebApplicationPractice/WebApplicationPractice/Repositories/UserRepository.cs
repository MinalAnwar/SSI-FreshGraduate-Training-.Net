using LibraryManagementActivity.Data;
using LibraryManagementActivity.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementActivity.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LibraryDbContext _context;

        public UserRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public User AddUser(User user)
        {
            _context.Users.Add(user);
            return user;
        }

        public User? GetFullUserById(int id)
        {
            return _context.Users
            .Include(u => u.BorrowedBooks)
            .FirstOrDefault(u => u.UserId == id);
        }

        public UserDetailsDto? GetUserById(int id)
        {
            var user = _context.Users
            .Include(u => u.BorrowedBooks)
            .FirstOrDefault(u => u.UserId == id);

            if (user == null) return null;

            return new UserDetailsDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                BorrowedBooks = user.BorrowedBooks.Select(b => new BookSummaryDto
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Author = b.Author
                }).ToList()
            };
        }   

        public User? FindUserByEmail(string email)
        {
            return _context.Users.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());
        }
        
        public void UpdateUser(User user, UpdateUserDto userDto)
        {
            var name = userDto.Name;
            var email = userDto.Email;
            if (!String.IsNullOrWhiteSpace(name))
            {
                user.Name = name;
            }
            if (!String.IsNullOrWhiteSpace(email))
            {
                user.Email = email;
            }
        }
        public List<UserDetailsDto> GetAllUsers()
        {

            return _context.Users
            .Include(u => u.BorrowedBooks) 
            .Select(u => new UserDetailsDto
            {
                UserId = u.UserId,
                Name = u.Name,
                Email = u.Email,
                BorrowedBooks = u.BorrowedBooks.Select(b => new BookSummaryDto
                {
                    BookId = b.BookId,
                    Title = b.Title,
                    Author = b.Author
                }).ToList()
            })
            .ToList();
        
        }

        public void DeleteUser(int id)
        {
            var user = GetFullUserById(id);
            if (user != null)
            {
                _context.Users.Remove(user);
            }
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
