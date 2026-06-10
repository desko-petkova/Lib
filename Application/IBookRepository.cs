using System.Collections.Generic;
using LibraryManagementV3.Domain.Entities;
using LibraryManagementV3.Domain.Enums;

namespace LibraryManagementV3.Application
{
    public interface IBookRepository
    {
        IReadOnlyList<Book> GetAll();
        Book GetById(int id);
        void Add(Book book);
        void Update(Book book);
        void Delete(Book book);
       
    }
}

