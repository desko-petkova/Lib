using System.Collections.Generic;
using System.Linq;
using Lib.Data;
using LibraryManagementV3.Application;
using LibraryManagementV3.Domain.Entities;

namespace LibraryManagementV3.Infrastructure
{
    public class EfReservationRepository : IReservationRepository
    {
        private LibraryDbContext context;

        public EfReservationRepository(LibraryDbContext context)
        {
            this.context = context;
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Reservation> GetAll()
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Reservation> GetByBook(int bookId)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Reservation> GetByMember(int memberId)
        {
            throw new NotImplementedException();
        }

        public void Save(Reservation reservation)
        {
            throw new NotImplementedException();
        }
    }
}

