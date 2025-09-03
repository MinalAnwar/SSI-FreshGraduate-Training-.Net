using System;
using System.Collections.Generic;

namespace LibraryManagementActivity
{
    public class LibraryBookService : ILibraryBookService
    {
        private List<Book> _books { get; set; }
        private readonly ILibraryUserService _userService;
        public LibraryBookService(ILibraryUserService userService)
        {
            _books = new List<Book>();
            _userService = userService;
        }

        public Book AddBook(CreateBookDto bookDto)
        {
             var existingBook = _books.Find(u => u.Title.Equals(bookDto.Title, StringComparison.OrdinalIgnoreCase));

            if (existingBook != null)
            {
                throw new InvalidOperationException($"A book with this name '{bookDto.Title}' already exists.");
            }
            var newBookId = _books.Count + 1;
            var book = new Book(newBookId, bookDto.Title, bookDto.Author, bookDto.Quantity);
            _books.Add(book);
            Console.WriteLine("Book added successfully.");
            return book;
        }

        public void BorrowBook(int bookId, int userId)
        {
            var book = GetBookById(bookId);
            var user = _userService.GetUserById(userId);

           if (book == null)
                throw new InvalidOperationException("This book is not available in library.");

            if (user == null)
                throw new InvalidOperationException("You are not member of this library.");

            try
            {
                book.BorrowBook(user);
                Console.WriteLine($"Book '{book.Title}' borrowed by {user.Name}.");
            }
            catch (InvalidOperationException ex)
            {
               throw new InvalidOperationException(ex.Message);
                
            }
        }

        public void ReturnBook(int bookId, int userId)
        {
            var user = _userService.GetUserById(userId);
            var book = GetBookById(bookId);

            if (book == null)
                throw new InvalidOperationException("This is not book of this library.");

            if (user == null)
                throw new InvalidOperationException("User didn't borrow this book.");

            try
            {
                book.ReturnBook(user);
                Console.WriteLine($"Book '{book.Title}' returned successfully.");
            }
            catch (InvalidOperationException ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

        public List<Book> ListBooks()
        {
            return _books;
        }

        public Book? GetBookById(int bookId)
        {
            return _books.Find(b => b.BookId == bookId);
        }

        public void DeleteBook(int bookId)
        {
            var book = GetBookById(bookId);
            if (book == null)
                throw new InvalidOperationException("This is not book of this library.");

            _books.Remove(book);
        
        }
    }
}