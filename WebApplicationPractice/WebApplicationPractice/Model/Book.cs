using System;

namespace LibraryManagementActivity
{
    public class Book 
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; }

        public int Quantity { get; set; }

        public List<User> BorrowedBy { get; set; }

        public Book(int bookId, string title, string author, int quantity)
        {
            BookId = bookId;
            Title = title;
            Author = author;
            IsAvailable = true;
            Quantity = quantity;
            BorrowedBy = new List<User>();
        }

        public void BorrowBook(User user)
        {
            
            if (!IsAvailable || Quantity <= 0)
            {
                throw new InvalidOperationException("Book is not available for borrowing.");
            }

            if (BorrowedBy.Any(u => u.UserId == user.UserId))
            {
                throw new InvalidOperationException("This user has already borrowed this book.");
            }
            BorrowedBy.Add(user);
            Quantity--;

            if (Quantity == 0)
            {
                IsAvailable = false;
            }
            
        }        
        
        public void ReturnBook(User user)
        {
            if (!BorrowedBy.Contains(user))
            {
                throw new InvalidOperationException("This user did not borrow the book.");
            }

            BorrowedBy.Remove(user);
            Quantity++;
            IsAvailable = true;

            Console.WriteLine($"Book '{Title}' returned by {user.Name}. Quantity now: {Quantity}");
        }
    }
}