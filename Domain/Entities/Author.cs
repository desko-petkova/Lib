using System;

namespace LibraryManagementV3.Domain.Entities
{
    public class Author
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;

        public ICollection<Book> Books { get; private set; } = new List<Book>();//навигационно свойство

        public Author(string name)
        {   
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required"); 
            Name = name;
        }

        public void ChangeName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Author name is required.", nameof(name));

            Name = name.Trim();
        }
    }
}
