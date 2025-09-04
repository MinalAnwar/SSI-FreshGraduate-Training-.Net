using Microsoft.AspNetCore.Mvc;
using LibraryManagementActivity.Views;
using LibraryManagementActivity.Models;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ILibraryUserService _libraryUserService;

    public UsersController(ILibraryUserService libraryUserService)
    {
        _libraryUserService = libraryUserService;
    }

    [HttpPost]
    public IActionResult AddUser([FromBody] CreateUserDto user)
    {
        if (user == null || string.IsNullOrEmpty(user.Name))
        {
            return BadRequest("Invalid user data.");
        }

        var newuser = _libraryUserService.AddUser(user);
        return CreatedAtAction(nameof(AddUser), new { id = newuser.UserId }, user);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateUser(int id, [FromBody] UpdateUserDto userDto)
    {
        _libraryUserService.UpdateUser(id, userDto);
        return NoContent();


    }

    [HttpGet("{id}")]
    public IActionResult GetUserById(int id)
    {
        var user = _libraryUserService.GetUserById(id);
        if (user == null)
        {
            return NotFound();
        }
        return Ok(user);
    }

    [HttpGet]
    public IActionResult GetAllUsers()
    {
        var users = _libraryUserService.ListUsers();
        return Ok(users);
    }
    
    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        _libraryUserService.DeleteUser(id);
        return NoContent();
    }
    
}