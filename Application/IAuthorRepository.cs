using System.Collections.Generic;
using LibraryManagementV3.Domain.Entities;

namespace LibraryManagementV3.Application
{
    public interface IAuthorRepository
    {
        IReadOnlyList<Author> GetAll();
        Author GetById(int id);
        void Add(Author author);
        void Update(Author author);
        void Delete(Author author);
    }
}
