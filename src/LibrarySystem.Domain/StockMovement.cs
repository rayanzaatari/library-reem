using System;

namespace LibrarySystem.Domain
{
    public class StockMovement
    {
        public Guid Id { get; private set; }
        public Guid BookId { get; private set; }
        public int QuantityChanged { get; private set; }
        public DateTime Timestamp { get; private set; }
        public string Notes { get; private set; }

        public StockMovement(Guid bookId, int quantityChanged, string notes)
        {
            Id = Guid.NewGuid();
            BookId = bookId;
            QuantityChanged = quantityChanged;
            Timestamp = DateTime.UtcNow;
            Notes = notes;
        }
    }
}
