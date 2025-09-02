using System;

namespace LibraryManagementActivity
{
    public interface ILibraryService
    {
        void AddUser(User user);
        void AddBook(Book book);
        void BorrowBook(int bookId, int userId);
        void ReturnBook(int bookId);
        void ListBooks();
    }
}