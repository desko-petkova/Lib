using System;

namespace LibraryManagementV3.Domain.Entities
{
    public class Reservation
    {
        public int Id { get; private set; }
        public int BookId { get; private set; }
        public int MemberId { get; private set; }
        public DateTime Date { get; private set; }


        public Book Book { get; private set; } = null!;
        public Member Member { get; private set; } = null!;
        public Reservation(int bookId, int memberId, DateTime date)
        {
            BookId = bookId;
            MemberId = memberId;
            Date = date;
        }
    }
}

