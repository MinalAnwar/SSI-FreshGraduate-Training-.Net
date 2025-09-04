using LibraryManagementActivity.Models;

namespace LibraryManagementActivity.Views
{
    public interface ILibraryBookService
    {
        Book AddBook(CreateBookDto bookDto);
        void BorrowBook(int bookId, int userId);
        void ReturnBook(int bookId, int userId);
        Book? GetBookById(int bookId);
        List<BookDetailsDto> ListBooks();
        void UpdateBook(int bookId, UpdateBookDto bookDto);
        void DeleteBook(int bookId);
    
    }
}