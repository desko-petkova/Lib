using Lib.Data;
using LibraryManagementV3.Application;
using LibraryManagementV3.Domain.Entities;
using LibraryManagementV3.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementV3.Infrastructure
{
    public class FileBookRepository : IBookRepository
    {
        private LibraryDbContext context;

        public FileBookRepository(LibraryDbContext context)
        {
            this.context = context;
        }

        public void Delete(Book book)
        { 
            context.Books.Remove(book);
            context.SaveChanges();
        }

        public void Update(Book book)
        {
            context.Books.Update(book);
            context.SaveChanges();
        }

        public IReadOnlyList<Book> GetAll()
        {
            // return context.Books.ToList();
            return context.Books.Include(b => b.Author).ToList();
        }

        public Book GetById(int id)
        {
            var book = context.Books.FirstOrDefault(x => x.Id == id);

            if (book == null) 
                throw new Exception($"Book with id {id} was not found.");

            return book;
        }

        public void Add(Book book)
        {
            context.Books.Add(book);
            context.SaveChanges();
        }

       
    }
}
