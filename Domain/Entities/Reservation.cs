using System;

namespace LibraryManagementV3.Domain.Entities
{
    public class Reservation
    {
        public int Id { get; private set; }
        public int BookId { get; private set; }
        public int MemberId { get; private set; }
        public DateTime Date { get; private set; }

        public Reservation(int id, int bookId, int memberId, DateTime date)
        {
            Id = id;
            BookId = bookId;
            MemberId = memberId;
            Date = date;
        }
    }
}

