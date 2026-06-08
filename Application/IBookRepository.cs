using System.Collections.Generic;
using LibraryManagementV3.Domain.Entities;
using LibraryManagementV3.Domain.Enums;

namespace LibraryManagementV3.Application
{
    public interface IBookRepository
    {
        IReadOnlyList<Book> GetAll();
        Book GetById(int id);
        void Save(Book book);
        void Delete(int id);
        IReadOnlyList<Book> SearchByTitle(string title);
        IReadOnlyList<Book> SearchByAuthor(int authorId);
        IReadOnlyList<Book> SearchByGenre(Genre genre);
    }
}

