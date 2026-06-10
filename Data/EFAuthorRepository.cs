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

        public void Delete(Author author)
        {
            context.Authors.Remove(author);
            context.SaveChanges();
        }

        public IReadOnlyList<Author> GetAll()
        {
           return context.Authors.ToList();
        }

        public Author GetById(int id)
        {
            var author = context.Authors.FirstOrDefault(a => a.Id == id);
            if (author == null)
                throw new Exception($"Author with id {id} was not found.");

            return author;
        }

        public void Add(Author author)
        {
            context.Authors.Add(author);
            context.SaveChanges();
        }

        public void Update(Author author)
        {
            context.Authors.Update(author);
            context.SaveChanges();
        }
    }
}
