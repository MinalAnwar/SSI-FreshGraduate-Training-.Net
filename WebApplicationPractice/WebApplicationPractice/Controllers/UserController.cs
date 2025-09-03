using Microsoft.AspNetCore.Mvc;
using LibraryManagementActivity;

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
    public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
    {
        if (updatedUser == null || id != updatedUser.UserId || string.IsNullOrEmpty(updatedUser.Name))
        {
            return BadRequest("Invalid user data.");
        }
        _libraryUserService.UpdateUser(id, updatedUser.Name, updatedUser.Email);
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