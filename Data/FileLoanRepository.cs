using System.Collections.Generic;
using System.Linq;
using System;
using LibraryManagementV3.Application;
using LibraryManagementV3.Domain.Entities;
using Lib.Data;

namespace LibraryManagementV3.Infrastructure
{
    public class FileLoanRepository : ILoanRepository
    {
        private LibraryDbContext context;

        public FileLoanRepository(LibraryDbContext context)
        {
            this.context = context;
        }

        public IReadOnlyList<Loan> GetAll()
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Loan> GetByBook(int bookId)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Loan> GetByMember(int memberId)
        {
            throw new NotImplementedException();
        }

        public void Save(Loan loan)
        {
            throw new NotImplementedException();
        }

        public void Update(Loan loan)
        {
            throw new NotImplementedException();
        }
    }
}

