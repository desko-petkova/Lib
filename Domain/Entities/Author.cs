using System;

namespace LibraryManagementV3.Domain.Entities
{
    public class Author
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;

        public Author(int id, string name)
        {
            if (id < 0) throw new ArgumentException("Id must be positive");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required");

            Id = id;
            Name = name;
        }
    }
}
