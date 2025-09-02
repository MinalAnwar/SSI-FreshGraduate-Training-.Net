using System;
using System.Collections.Generic;

namespace LibraryManagementActivity
{
    public class LibraryService : ILibraryService
    {
        private List<User> _users { get; set; }
        private List<Book> _books { get; set; }
        public LibraryService()
        {
            _users = new List<User>();
            _books = new List<Book>();
        }

        public void AddUser(User user)
        {
            _users.Add(user);
            Console.WriteLine("User added successfully.");
        }
        public void AddBook(Book book)
        {
            _books.Add(book);
            Console.WriteLine("Book added successfully.");
        }

        public void BorrowBook(int bookId, int userId)
        {
            var book = _books.Find(b => b.BookId == bookId);
            var user = _users.Find(u => u.UserId == userId);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }
            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            try
            {
                book.BorrowBook(user);
                Console.WriteLine($"Book '{book.Title}' borrowed by {user.Name}.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void ReturnBook(int bookId)
        {
            var book = _books.Find(b => b.BookId == bookId);

            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return;
            }

            try
            {
                book.ReturnBook();
                Console.WriteLine($"Book '{book.Title}' returned successfully.");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        
        public void ListBooks()
        {
            Console.WriteLine("Books in Library:");
            foreach (var book in _books)
            {
                string status = book.IsAvailable ? "Available" : $"Borrowed by {book.BorrowedBy.Name}";
                Console.WriteLine($"ID: {book.BookId}, Title: {book.Title}, Author: {book.Author}, Quantity: {book.Quantity}, Status: {status}");
            }
        }

    }
}