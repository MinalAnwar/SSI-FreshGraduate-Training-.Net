using System.Data;
using LibraryManagementActivity.Models;
using LibraryManagementActivity.Repositories;


namespace LibraryManagementActivity.Views
{
    public class LibraryBookService : ILibraryBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly ILogger<LibraryBookService> _logger;
        private readonly IUserRepository _userRepository;
        public LibraryBookService(IUserRepository userRepository, ILogger<LibraryBookService> logger, IBookRepository bookRepository)
        {
            _userRepository = userRepository;
            _bookRepository = bookRepository;
            _logger = logger;
            _logger.LogInformation("LibraryBookService initialized.");
        }

        public Book AddBook(CreateBookDto bookDto)
        {
            _logger.LogInformation("Attempting to add book: {Title}", bookDto.Title);

            var existingBook = _bookRepository.FindByTitle(bookDto.Title);

            if (existingBook != null)
            {
                _logger.LogWarning("Book already exists with title: {Title}", bookDto.Title);
                throw new InvalidOperationException($"A book with this name '{bookDto.Title}' already exists.");
            }

            var book = new Book(bookDto.Title, bookDto.Author, bookDto.Quantity);
            _bookRepository.AddBook(book);
            _bookRepository.Save();

            _logger.LogInformation("Book '{Title}' added successfully with quantity {Quantity}", book.Title, book.Quantity);

            return book;
        }


        public void BorrowBook(int bookId, int userId)
        {
            _logger.LogInformation("Attempting to borrow bookId={BookId} by userId={UserId}", bookId, userId);

            var book = _bookRepository.GetFullBookById(bookId);
            var user = _userRepository.GetFullUserById(userId);

            if (book == null)
            {
                _logger.LogWarning("Borrow failed: Book with ID {BookId} not found.", bookId);
                throw new InvalidOperationException("This book is not available in library.");
            }

            if (user == null)
            {
                _logger.LogWarning("Borrow failed: User with ID {UserId} not found.", userId);
                throw new InvalidOperationException("You are not member of this library.");
            }

            try
            {
                book.BorrowBook(user);
                _bookRepository.Save();
                _logger.LogInformation("Book '{Title}' borrowed by {User}", book.Title, user.Name);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Borrow failed: {Message}", ex.Message);
                throw;
            }
        }

        public void UpdateBook(int bookId, UpdateBookDto bookDto)
        {
            _logger.LogInformation("Attempting to update book with ID: {BookId}", bookId);
            var book = _bookRepository.GetFullBookById(bookId);
            if (book == null)
            {
                _logger.LogWarning("Book not found with ID: {BookId}", bookId);
                throw new InvalidOperationException("This is not book of this library.");
            }
            _bookRepository.UpdateBook(book, bookDto);
            _bookRepository.Save();
            _logger.LogInformation("Book with ID: {BookId} updated successfully.", bookId);

        }
        public void ReturnBook(int bookId, int userId)
        {
            _logger.LogInformation("Attempting to return bookId={BookId} by userId={UserId}", bookId, userId);
            var user = _userRepository.GetFullUserById(userId);
            var book = _bookRepository.GetFullBookById(bookId);

            if (book == null)
            {
                _logger.LogWarning("Return failed: Book with ID {BookId} not found.", bookId);
                throw new InvalidOperationException("This is not book of this library.");
            }
            if (user == null)
            {
                _logger.LogWarning("Return failed: User with ID {UserId} not found.", userId);
                throw new InvalidOperationException("You are not member of this library.");
            }
            try
            {
                book.ReturnBook(user);
                _bookRepository.Save();
                _logger.LogInformation("Book '{Title}' returned by {User}", book.Title, user.Name);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "Return failed: {Message}", ex.Message);
                throw new InvalidOperationException(ex.Message);
            }
        }
        public Book? GetBookById(int bookId)
        {
            _logger.LogInformation("Fetching book with ID {BookId}", bookId);
            return _bookRepository.GetFullBookById(bookId);
        }
        public List<BookDetailsDto> ListBooks()
        {
            _logger.LogInformation("Listing all books. Total count: {Count}", _bookRepository.GetAllBooks().Count);
            return _bookRepository.GetAllBooks();
        }

        public void DeleteBook(int bookId)
        {
            _logger.LogInformation("Attempting to delete book with ID {BookId}", bookId);

            var book = _bookRepository.GetFullBookById(bookId);
            if (book == null)
            {
                _logger.LogWarning("Delete failed: Book with ID {BookId} not found.", bookId);
                throw new InvalidOperationException("This is not book of this library.");
            }

            _bookRepository.DeleteBook(bookId);
            _bookRepository.Save();
            _logger.LogInformation("Book '{Title}' with ID {BookId} deleted.", book.Title, book.BookId);
        }

    }
}