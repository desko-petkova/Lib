
using System;

using LibraryManagementV3.Domain.Enums;

namespace LibraryManagementV3.Domain.Entities
{
    public class Loan
    {
        public int Id { get; private set; }
        public int BookId { get; private set; }
        public int MemberId { get; private set; }
        public DateTime LoanDate { get; private set; }
        public DateTime? ReturnDate { get; private set; }
        public LoanStatus Status { get; private set; }
        public Book Book { get; private set; } = null!;
        public Member Member { get; private set; } = null!;

        public Loan(int bookId, int memberId, DateTime loanDate)
        {
            BookId = bookId;
            MemberId = memberId;
            LoanDate = loanDate;
            Status = LoanStatus.Active;
        }

        public void ReturnBook()
        {
            Status = LoanStatus.Returned;
            ReturnDate = DateTime.Now;
        }
    }
}

