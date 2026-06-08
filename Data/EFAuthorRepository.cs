using LibraryManagementV3.Application;
using LibraryManagementV3.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lib.Data
{
    public class EFAuthorRepository : IAuthorRepository
    {
        private LibraryDbContext context;

        public EFAuthorRepository(LibraryDbContext context)
        {
            this.context = context;
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Author> GetAll()
        {
            throw new NotImplementedException();
        }

        public Author GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Save(Author author)
        {
            throw new NotImplementedException();
        }
    }
}
