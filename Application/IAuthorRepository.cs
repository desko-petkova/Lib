using System.Collections.Generic;
using LibraryManagementV3.Domain.Entities;

namespace LibraryManagementV3.Application
{
    public interface IAuthorRepository
    {
        IReadOnlyList<Author> GetAll();
        Author GetById(int id);
        void Save(Author author);
        void Delete(int id);
    }
}
