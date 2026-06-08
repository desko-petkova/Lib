using System;

namespace LibraryManagementV3.Domain.Entities
{
    public class Member
    {
        public int Id { get; private set; }
        public string FullName { get; private set; } = string.Empty;

        public Member(int id, string fullName)
        {
            if (id < 0) throw new ArgumentException("Id must be positive");
            if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("Full name is required");

            Id = id;
            FullName = fullName;
        }
    }
}
