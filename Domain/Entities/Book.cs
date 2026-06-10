using LibraryManagementV3.Domain.Enums;
using System;


namespace LibraryManagementV3.Domain.Entities
{
    public class Book
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public int AuthorId { get; private set; }
        public Author Author { get; private set; } // navigation property

        public Genre Genre { get; private set; }
        public bool IsAvailable { get; private set; } = true;

        public ICollection<Loan> Loans { get; private set; } = new List<Loan>();// navigation property
        public ICollection<Reservation> Reservations { get; private set; } = new List<Reservation>();// navigation property

        public Book(string title, int authorId, Genre genre)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required");

            Title = title;
            AuthorId = authorId;
            Genre = genre;
        }

        public void Edit(string title, int authorId, Genre genre)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required.", nameof(title));

            Title = title.Trim();
            AuthorId = authorId;
            Genre = genre;
        }

        public void MarkAsBorrowed() => IsAvailable = false;
        public void MarkAsReturned() => IsAvailable = true;
    }
}
