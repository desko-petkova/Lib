using LibraryManagementV3.Domain.Enums;
using System;


namespace LibraryManagementV3.Domain.Entities
{
    public class Book
    {
        public int Id { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public int AuthorId { get; private set; }
       

        public Genre Genre { get; private set; }
        public bool IsAvailable { get; private set; } = true;

        public Book(int id, string title, int authorId, Genre genre)
        {
            if (id < 0) throw new ArgumentException("Id must be positive");
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required");

            Id = id;
            Title = title;
            AuthorId = authorId;
            Genre = genre;
        }

        public void MarkAsBorrowed() => IsAvailable = false;
        public void MarkAsReturned() => IsAvailable = true;
    }
}
