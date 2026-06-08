using System.Collections.Generic;
using System.Linq;
using System;
using LibraryManagementV3.Application;
using LibraryManagementV3.Domain.Entities;
using Lib.Data;

namespace LibraryManagementV3.Infrastructure
{
    public class FileMemberRepository : IMemberRepository
    {
        private LibraryDbContext context;

        public FileMemberRepository(LibraryDbContext context)
        {
            this.context = context;
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Member> GetAll()
        {
            throw new NotImplementedException();
        }

        public Member GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Save(Member member)
        {
            throw new NotImplementedException();
        }
    }
}

