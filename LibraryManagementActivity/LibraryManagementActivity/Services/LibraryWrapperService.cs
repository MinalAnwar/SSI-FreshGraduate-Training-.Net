using Microsoft.Extensions.Options;
using System;

namespace LibraryManagementActivity
{
    public class LibraryWrapperService
    {
        private readonly ILibraryService _libraryService;
        private readonly AppInfo _appInfo;

        public LibraryWrapperService(ILibraryService libraryService, IOptions<AppInfo> options)
        {
            _libraryService = libraryService;
            _appInfo = options.Value;
        }

        public void Run()
        {
            Console.WriteLine($"App Name: {_appInfo.AppName}, Version: {_appInfo.Version}");
            User user1 = new User(1, "Ahmad", "ahamd@example.com");
            User user2 = new User(2, "saba", "saba@example.com");
            User user3 = new User(3, "zain", "zain@example.com");
            User user4 = new User(4, "minal", "minal@example.com");
            User user5 = new User(5, "fahad", "fahad@example.com");

            _libraryService.AddUser(user1);
            _libraryService.AddUser(user2);
            _libraryService.AddUser(user3);
            _libraryService.AddUser(user4);
            _libraryService.AddUser(user5);

            Book book1 = new Book(1, "The Great Gatsby", "F. Scott Fitzgerald", 3);
            Book book2 = new Book(2, "To Kill a Mockingbird", "Harper Lee", 2);
            Book book3 = new Book(3, "1984", "George Orwell", 4);
            Book book4 = new Book(4, "Pride and Prejudice", "Jane Austen", 5);
            Book book5 = new Book(5, "Moby Dick", "Herman Melville", 1);

            _libraryService.AddBook(book1);
            _libraryService.AddBook(book2);
            _libraryService.AddBook(book3);
            _libraryService.AddBook(book4);
            _libraryService.AddBook(book5);

            _libraryService.ListBooks();

            _libraryService.BorrowBook(1, 1); // Ahmad borrows book 1
            _libraryService.BorrowBook(5, 3); // zain borrows book 5
            _libraryService.BorrowBook(2, 2); // saba borrows book 2
            _libraryService.BorrowBook(5, 4); // try to borrow book 5 already borrowed

            _libraryService.ListBooks();

            _libraryService.ReturnBook(5); // return a book with one quantity and then try to borrow again
            _libraryService.BorrowBook(5, 4); // minal borrows book
        }
        
    }

}