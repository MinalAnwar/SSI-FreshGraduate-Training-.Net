namespace LibraryManagementActivity.Models
{
    public class Book 
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; }

        public int Quantity { get; set; }
        
        public List<User> BorrowedBy { get; set; }


        public Book()
        {
            IsAvailable = true;
            BorrowedBy = new List<User>();
        }

        public Book(string title, string author, int quantity)
        {
            IsAvailable = true;
            BorrowedBy = new List<User>();
            Title = title;
            Author = author;
            Quantity = quantity;
        }

        public void BorrowBook(User user)
        {
            
            if (!IsAvailable || Quantity <= 0)
                throw new InvalidOperationException("Book is not available for borrowing.");

            if (BorrowedBy.Any(u => u.UserId == user.UserId))
                throw new InvalidOperationException("This user has already borrowed this book.");
    
            BorrowedBy.Add(user);
            Quantity--;

            if (Quantity == 0)
            {
                IsAvailable = false;
            }
            
        }        
        
        public void ReturnBook(User user)
        {
            if (BorrowedBy == null)
                throw new InvalidOperationException("BorrowedBy list is empty.");

            var borrowedUser = BorrowedBy.FirstOrDefault(u => u.UserId == user.UserId);

            if (borrowedUser == null)
                throw new InvalidOperationException("This user did not borrow the book.");

            BorrowedBy.Remove(borrowedUser);
            Quantity++;
            IsAvailable = true;
        }

    }
}