using System;

namespace LibrarySystem.Domain
{
    public class Author
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }

        public Author(string name)
        {
            Id = Guid.NewGuid();
            Name = !string.IsNullOrWhiteSpace(name) ? name : throw new ArgumentException("Author name cannot be empty");
        }
    }
}
