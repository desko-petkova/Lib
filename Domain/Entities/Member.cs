using System;

namespace LibraryManagementV3.Domain.Entities
{
    public class Member
    {
        public int Id { get; private set; }
        public string FullName { get; private set; } = string.Empty;
        public ICollection<Loan> Loans { get; private set; } = new List<Loan>();
        public ICollection<Reservation> Reservations { get; private set; } = new List<Reservation>();

        public Member(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Full name is required");

            FullName = fullName;
        }
    }
}
