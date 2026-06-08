using System.Collections.Generic;
using LibraryManagementV3.Domain.Entities;

namespace LibraryManagementV3.Application
{
    public interface ILoanRepository
    {
        IReadOnlyList<Loan> GetAll();
        IReadOnlyList<Loan> GetByMember(int memberId);
        IReadOnlyList<Loan> GetByBook(int bookId);
        void Save(Loan loan);
        void Update(Loan loan);
    }
}
