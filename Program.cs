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
                    "Server=(localdb)\\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;")
               .Options;

            var context = new LibraryDbContext(options);
            IBookRepository bookRepo = new FileBookRepository(context);
            IAuthorRepository authorRepo = new EFAuthorRepository(context);
            IMemberRepository memberRepo = new FileMemberRepository(context);
            ILoanRepository loanRepo = new FileLoanRepository(context);
            IReservationRepository reservationRepo = new FileReservationRepository(context);

           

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
