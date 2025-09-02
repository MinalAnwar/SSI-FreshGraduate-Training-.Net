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

        public User BorrowedBy { get; set; }

        public Book(int bookId, string title, string author, int quantity)
        {
            BookId = bookId;
            Title = title;
            Author = author;
            IsAvailable = true;
            Quantity = quantity;
            BorrowedBy = null;
        }

        public void BorrowBook(User user)
        {
            try
            {
                if (IsAvailable && Quantity > 0)
                {
                    BorrowedBy = user;
                    Quantity--;
                    if (Quantity == 0)
                    {
                        IsAvailable = false;
                    }
                }
            }
            catch (Exception)
            {
                throw new InvalidOperationException("Book is not available for borrowing.");
            }
        }
        
        public void ReturnBook()
        {
            try
            {
                if (BorrowedBy != null)
                {
                    BorrowedBy = null;
                    Quantity++;
                    IsAvailable = true;
                }
            }
            catch (Exception)
            {
                throw new InvalidOperationException("Book was not borrowed.");
            }
        }
    }
}