using Lib.Data;
using LibraryManagementSystem.ConsoleUI;
using LibraryManagementV3.Application;
using LibraryManagementV3.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.Extensions.Msal;
using System;

namespace Lib
{
    internal class Program
    {
        static void Main(string[] args)
        {

            var options = new DbContextOptionsBuilder<LibraryDbContext>()
               .UseSqlServer(
                    "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDb;TrustServerCertificate=True;Integrated Security = True;")
               .Options;

            var context = new LibraryDbContext(options);
            IBookRepository bookRepo = new EfBookRepository(context);
            IAuthorRepository authorRepo = new EfAuthorRepository(context);
            IMemberRepository memberRepo = new EfMemberRepository(context);
            ILoanRepository loanRepo = new EfLoanRepository(context);
            IReservationRepository reservationRepo = new EfReservationRepository(context);

           

            var service = new LibraryService(
                bookRepo,
                authorRepo,
                memberRepo,
                loanRepo,
                reservationRepo
            );

            var ui = new LibraryUI(service);
            ui.Run();
        }
    }
}
