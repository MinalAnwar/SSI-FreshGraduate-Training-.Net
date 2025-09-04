public class UserDetailsDto
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public List<BookSummaryDto> BorrowedBooks { get; set; } = new();
}

public class UserSummaryDto
{
    public string? Name { get; set; }
    public string? Email { get; set; }
}