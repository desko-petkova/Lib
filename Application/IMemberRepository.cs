using System.Collections.Generic;
using LibraryManagementV3.Domain.Entities;

namespace LibraryManagementV3.Application
{
    public interface IMemberRepository
    {
        IReadOnlyList<Member> GetAll();
        Member GetById(int id);
        void Save(Member member);
        void Delete(int id);
    }
}

