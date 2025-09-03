using System;
using System.Collections.Generic;

namespace LibraryManagementActivity
{
    public interface ILibraryBookService
    {
        Book AddBook(CreateBookDto bookDto);
        void BorrowBook(int bookId, int userId);
        void ReturnBook(int bookId, int userId);
        List<Book> ListBooks();
        Book? GetBookById(int bookId);

        void DeleteBook(int bookId);
    
    }
}