using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.IO;


namespace LibraryManagementActivity
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // //Driver to run the library system 
            // LibraryService LibraryService = new LibraryService();

            // User user1 = new User(1, "Ahmad", "ahamd@example.com");
            // User user2 = new User(2, "saba", "saba@example.com");
            // User user3 = new User(3, "zain", "zain@example.com");
            // User user4 = new User(4, "minal", "minal@example.com");
            // User user5 = new User(5, "fahad", "fahad@example.com");

            // LibraryService.AddUser(user1);
            // LibraryService.AddUser(user2);
            // LibraryService.AddUser(user3);
            // LibraryService.AddUser(user4);
            // LibraryService.AddUser(user5);

            // Book book1 = new Book(1, "The Great Gatsby", "F. Scott Fitzgerald", 3);
            // Book book2 = new Book(2, "To Kill a Mockingbird", "Harper Lee", 2);
            // Book book3 = new Book(3, "1984", "George Orwell", 4);
            // Book book4 = new Book(4, "Pride and Prejudice", "Jane Austen", 5);
            // Book book5 = new Book(5, "Moby Dick", "Herman Melville", 1);

            // LibraryService.AddBook(book1);
            // LibraryService.AddBook(book2);
            // LibraryService.AddBook(book3);
            // LibraryService.AddBook(book4);
            // LibraryService.AddBook(book5);

            // LibraryService.ListBooks();

            // LibraryService.BorrowBook(1, 1); // Ahmad borrows book 1
            // LibraryService.BorrowBook(5, 3); // zain borrows book 5
            // LibraryService.BorrowBook(2, 2); // saba borrows book 2
            // LibraryService.BorrowBook(5, 4); // try to borrow book 5 already borrowed

            // LibraryService.ListBooks();

            // LibraryService.ReturnBook(5); // return a book with one quantity and then try to borrow again
            // LibraryService.BorrowBook(5, 4); // minal borrows book

            var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

            var services = new ServiceCollection()
            .Configure<AppInfo>(configuration.GetSection("AppInfo"))
            .AddSingleton<LibraryService>()
            .AddSingleton<LibraryStore>()
            .BuildServiceProvider();


            var libraryService = services.GetRequiredService<LibraryService>();
            var wrapper = new LibraryWrapperService(libraryService, services.GetRequiredService<Microsoft.Extensions.Options.IOptions<AppInfo>>());
            wrapper.Run();

            Console.WriteLine("\nThis is the second version of library service from library store within wrapper\n");
            var libraryStore = services.GetRequiredService<LibraryStore>();
            var wrapper2 = new LibraryWrapperService(libraryStore, services.GetRequiredService<Microsoft.Extensions.Options.IOptions<AppInfo>>());
            wrapper2.Run();
        }
    }
}
