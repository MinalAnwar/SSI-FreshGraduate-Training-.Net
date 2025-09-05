using Xunit;
using Moq;
using LibraryManagementActivity.Views;      
using LibraryManagementActivity.Repositories;
using LibraryManagementActivity.Models;
using Microsoft.Extensions.Logging;
public class LibraryBookServiceTests
{
   
    [Fact]
    public void BorrowBook_Should_AddUserAndDecreaseQuantity_AndCallSave()
    {
        var user = new User { UserId = 1, Name = "Test User", Email = "a@b.com" };
        var book = new Book("Test", "Author", 2);
        var bookRepoMock = new Mock<IBookRepository>();
        var userRepoMock = new Mock<IUserRepository>(); 

        bookRepoMock.Setup(r => r.GetFullBookById(1)).Returns(book);
        userRepoMock.Setup(s => s.GetFullUserById(1)).Returns(user);

        var loggerMock = new Mock<ILogger<LibraryBookService>>();

        var service = new LibraryBookService(userRepoMock.Object, loggerMock.Object, bookRepoMock.Object);
        service.BorrowBook(1, 1);
        Assert.Equal(1, book.Quantity);                  
        Assert.Contains(book.BorrowedBy, u => u.UserId == 1); 
        bookRepoMock.Verify(r => r.Save(), Times.Once);     
    }
}
