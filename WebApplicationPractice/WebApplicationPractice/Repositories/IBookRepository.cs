using LibraryManagementActivity.Models;

namespace LibraryManagementActivity.Repositories
{
    public interface IBookRepository
    {
        Book AddBook(Book book);
        Book? GetFullBookById(int id);

        BookDetailsDto? GetBookById(int id);
        List<BookDetailsDto> GetAllBooks();
        void DeleteBook(int id);
        void UpdateBook(Book book, UpdateBookDto bookDto);
        Book? FindByTitle(String title);
        void Save();
    }
}
