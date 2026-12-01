using System;
using System.Collections.Generic;

namespace LibraryDemo
{
    class Program
    {
        static void Main(string[] sender)
        {
            // The Main Printing Loop (Must remain unedited per task rules)
            List<LibraryItem> inventory = new List<LibraryItem>
            {
                new Book("The C# Player's Guide", "RB", "978-0985580131"),
                new Dvd("Inception", "Sci-Fi", 148)
            };

            Console.WriteLine("--- Library Inventory System ---");
            foreach (LibraryItem item in inventory)
            {
                item.PrintDetails();
            }
        }
    }

    // 1. ABSTRACTION: Base class hiding complex generic data structures
    public abstract class LibraryItem
    {
        // 2. ENCAPSULATION: Secure private storage exposed safely via properties
        private string _title;
        private string _genre;

        public string Title
        {
            get => _title;
            set => _title = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Title cannot be empty");
        }

        public string Genre { get => _genre; set => _genre = value; }

        protected LibraryItem(string title, string genre)
        {
            Title = title;
            Genre = genre;
        }

        // 3. POLYMORPHISM: Virtual template method to allow custom dynamic child rendering
        public virtual void PrintDetails()
        {
            Console.WriteLine($"[Item] Title: {Title} | Genre: {Genre}");
        }
    }

    // 4. INHERITANCE: Creating specialized child structures extending base characteristics
    public class Book : LibraryItem
    {
        public string Isbn { get; set; }

        public Book(string title, string author, string isbn) : base(title, "Book")
        {
            Isbn = isbn;
        }

        // POLYMORPHISM IN ACTION: Overriding base details cleanly
        public override void PrintDetails()
        {
            Console.WriteLine($"[📖 Book] Title: {Title} | Format: {Genre} | ISBN: {Isbn}");
        }
    }

    // 5. TASK REQUIRED REFINEMENT: Adding the specialized Dvd class without altering the loop
    public class Dvd : LibraryItem
    {
        public int DurationMinutes { get; set; }

        public Dvd(string title, string category, int durationMinutes) : base(title, "DVD")
        {
            DurationMinutes = durationMinutes;
        }

        // POLYMORPHISM IN ACTION: Overriding details dynamically for video storage nodes
        public override void PrintDetails()
        {
            Console.WriteLine($"[💿 DVD] Title: {Title} | Format: {Genre} | Runtime: {DurationMinutes} mins");
        }
    }
}

