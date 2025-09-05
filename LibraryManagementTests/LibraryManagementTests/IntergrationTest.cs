using Xunit;
using LibraryManagementActivity.Models;
using LibraryManagementActivity.Repositories;
using LibraryManagementActivity.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

public class IntegrationTests
{
    private LibraryDbContext GetInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseInMemoryDatabase(databaseName: "TestLibraryDB")
            .Options;

        return new LibraryDbContext(options);
    }

    [Fact]
    public void AddUser_And_RetrieveUser()
    {
        var context = GetInMemoryDbContext();
        var userRepo = new UserRepository(context);
        var user = new User { Name = "Minal", Email = "minal@example.com" };

        userRepo.AddUser(user);
        userRepo.Save();

        var savedUser = context.Users.FirstOrDefault(u => u.Email == "minal@example.com");
        Assert.NotNull(savedUser);
        Assert.Equal("Minal", savedUser.Name);
    }

    [Fact]
    public void AddBook_And_RetrieveBook()
    {
        var context = GetInMemoryDbContext();
        var bookRepo = new BookRepository(context);
        var book = new Book("C# in Depth", "Jon Skeet", 3);

        bookRepo.AddBook(book);
        bookRepo.Save();

        var savedBook = context.Books.FirstOrDefault(b => b.Title == "C# in Depth");
        Assert.NotNull(savedBook);
        Assert.Equal("Jon Skeet", savedBook.Author);
        Assert.Equal(3, savedBook.Quantity);
    }
}
