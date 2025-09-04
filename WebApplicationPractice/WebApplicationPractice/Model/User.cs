
namespace LibraryManagementActivity.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        
        public List<Book> BorrowedBooks { get; set; }

        public User()
        {
            BorrowedBooks = new List<Book>();
        }

        public User(string name, string email)
        {
            Name = name;
            Email = email;
        }        
    }
}