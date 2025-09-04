using LibraryManagementActivity.Data;
using LibraryManagementActivity.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementActivity.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;

        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public Book AddBook(Book book)
        {
            _context.Books.Add(book);
            return book;
        }

        public Book? GetFullBookById(int id)
        {
            return _context.Books
            .Include(b => b.BorrowedBy)
            .FirstOrDefault(b => b.BookId == id);
        }

        public Book? FindByTitle(String title)
        {
            return _context.Books.FirstOrDefault(b => b.Title.ToLower() == title.ToLower());
        }

        public List<BookDetailsDto> GetAllBooks()
        {
            return _context.Books
            .Include(b => b.BorrowedBy) 
            .Select(b => new BookDetailsDto
            {
                BookId = b.BookId,
                Title = b.Title,
                Author = b.Author,
                Borrowedby = b.BorrowedBy.Select(b => new UserSummaryDto
                {
                    Name = b.Name,
                    Email = b.Email
                }).ToList()
            })
            .ToList();
        }

        public BookDetailsDto? GetBookById(int id)
        {
            var book = _context.Books
            .Include(b => b.BorrowedBy)
            .FirstOrDefault(b => b.BookId == id);

            if (book == null) return null;


            return new BookDetailsDto
            {
                BookId = book.BookId,
                Title = book.Title,
                Author = book.Author,
                Borrowedby = book.BorrowedBy.Select(b => new UserSummaryDto
                {
                    Name = b.Name,
                    Email = b.Email
                }).ToList()
            };
            
        }

        public void DeleteBook(int id)
        {
            var book = GetFullBookById(id);
            if (book != null)
            {
                _context.Books.Remove(book);
            }
        }

        public void UpdateBook(Book book, UpdateBookDto bookDto)
        {
            var title = bookDto.Title;
            var author = bookDto.Author;
            var quantity = bookDto.Quantity;
            if (!string.IsNullOrWhiteSpace(bookDto.Title))
            {
                book.Title = title;
            }
            if (!string.IsNullOrWhiteSpace(bookDto.Title))
            {
                book.Author = author;
            }
            if (bookDto.Quantity.HasValue)
            {
                book.Quantity = quantity.Value;
            }
            if (quantity > 0)
            {
                book.IsAvailable = true;
            }
            else
            {
                book.IsAvailable = false;
            }
        }
        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
