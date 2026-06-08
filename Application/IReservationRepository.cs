using System.Collections.Generic;
using LibraryManagementV3.Domain.Entities;

namespace LibraryManagementV3.Application
{
    public interface IReservationRepository
    {
        IReadOnlyList<Reservation> GetAll();
        IReadOnlyList<Reservation> GetByMember(int memberId); 
        IReadOnlyList<Reservation> GetByBook(int bookId);
        void Save(Reservation reservation);
        void Delete(int id);
    }
}
