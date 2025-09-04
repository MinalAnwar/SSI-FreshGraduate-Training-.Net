using Microsoft.AspNetCore.Mvc;
using LibraryManagementActivity.Views;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly ILibraryBookService _libraryBookService;

    public BooksController(ILibraryBookService libraryBookService)
    {
        _libraryBookService = libraryBookService;
    }

    [HttpGet]
    public IActionResult GetAllBooks()
    {
        var books = _libraryBookService.ListBooks();
        return Ok(books);
    }

    [HttpGet("{id}")]
    public IActionResult GetBookById(int id)
    {
        var book = _libraryBookService.GetBookById(id);
        if (book == null)
        {
            return NotFound();
        }
        return Ok(book);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateBook(int id, [FromBody] UpdateBookDto bookDto)   
    {
        try
        {
            _libraryBookService.UpdateBook(id,bookDto);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteBook(int id)
    {
        _libraryBookService.DeleteBook(id);
        return NoContent();
    }
    [HttpPost]
    public IActionResult AddBook([FromBody] CreateBookDto book)
    {
        if (book == null || string.IsNullOrEmpty(book.Title) || string.IsNullOrEmpty(book.Author))
        {
            return BadRequest("Invalid book data.");
        }

        var newBook = _libraryBookService.AddBook(book);
        return CreatedAtAction(nameof(GetBookById), new { id = newBook.BookId }, newBook);
    }

    [HttpPost("borrow")]
    public IActionResult BorrowBook(int bookId, int userId)
    {
        try
        {
            _libraryBookService.BorrowBook(bookId, userId);
            return Ok($"Book with ID {bookId} borrowed by user with ID {userId}.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("return")]
    public IActionResult ReturnBook(int bookId, int userId)
    {
        try
        {
            _libraryBookService.ReturnBook(bookId, userId);
            return Ok($"Book with ID {bookId} returned successfully.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }   

    
    

}