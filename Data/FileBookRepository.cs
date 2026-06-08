using System.Collections.Generic;
using System.Linq;
using System;
using LibraryManagementV3.Application;
using LibraryManagementV3.Domain.Entities;
using LibraryManagementV3.Domain.Enums;
using Lib.Data;

namespace LibraryManagementV3.Infrastructure
{
    public class FileBookRepository : IBookRepository
    {
        private LibraryDbContext context;

        public FileBookRepository(LibraryDbContext context)
        {
            this.context = context;
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Book> GetAll()
        {
            throw new NotImplementedException();
        }

        public Book GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Save(Book book)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Book> SearchByAuthor(int authorId)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Book> SearchByGenre(Genre genre)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Book> SearchByTitle(string title)
        {
            throw new NotImplementedException();
        }
    }
}
