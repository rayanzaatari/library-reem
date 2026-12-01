using System;

namespace LibrarySystem.Domain
{
    public class Loan
    {
        public Guid Id { get; private set; }
        public Guid BookId { get; private set; }
        public DateTime LoanDate { get; private set; }
        public DateTime? ReturnDate { get; private set; }
        public bool IsReturned { get; private set; }

        public Loan(Guid bookId)
        {
            Id = Guid.NewGuid();
            BookId = bookId;
            LoanDate = DateTime.UtcNow;
            IsReturned = false;
        }

        public void CompleteReturn()
        {
            if (IsReturned) throw new DomainException("Loan_AlreadyReturned", "This loan has already been returned.");
            ReturnDate = DateTime.UtcNow;
            IsReturned = true;
        }
    }
}
