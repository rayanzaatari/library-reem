using System;

namespace LibrarySystem.Domain
{
    public class Book
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public Guid AuthorId { get; private set; }
        public Guid CategoryId { get; private set; }
        public int AvailableCopies { get; private set; }

        public Book(string title, Guid authorId, Guid categoryId, int initialCopies)
        {
            Id = Guid.NewGuid();
            Title = !string.IsNullOrWhiteSpace(title) ? title : throw new ArgumentException("Title cannot be empty");
            AuthorId = authorId;
            CategoryId = categoryId;

            if (initialCopies < 0) throw new ArgumentException("Initial copies cannot be negative");
            AvailableCopies = initialCopies;
        }

        // State changes only through explicit methods
        public void BorrowCopy()
        {
            if (AvailableCopies <= 0)
            {
                throw new DomainException("Loan_NoCopies", "There are no available copies of this book to borrow.");
            }
            AvailableCopies--;
        }

        public void ReturnCopy()
        {
            AvailableCopies++;
        }
    }
}
