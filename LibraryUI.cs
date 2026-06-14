using LibraryManagementV3.Application;
using LibraryManagementV3.Domain.Enums;
using System;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace LibraryManagementSystem.ConsoleUI
{
    public class LibraryUI
    {
        private readonly LibraryService service;

        public LibraryUI(LibraryService service)
        {
            this.service = service;
        }

        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("==== Library Management System ====");
                Console.WriteLine("1. Add book");
                Console.WriteLine("2. Edit book");
                Console.WriteLine("3. Delete book");
                Console.WriteLine("4. Search books");
                Console.WriteLine("5. Add member");
                Console.WriteLine("6. Edit member");
                Console.WriteLine("7. Borrow book");
                Console.WriteLine("8. Return book");
                Console.WriteLine("9. Check availability");
                Console.WriteLine("10. Calculate fine");
                Console.WriteLine("11. Reserve book");
                Console.WriteLine("12. Cancel reservation");
                Console.WriteLine("13. Overdue loans");
                Console.WriteLine("14. Most read books");
                Console.WriteLine("15. Member loan history");
                Console.WriteLine("16. Active reservations");
                Console.WriteLine("17. Occupancy report");
                Console.WriteLine("18. Manage authors");
                Console.WriteLine("x. Exit");
                Console.Write("Choose: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1": AddBook(); break;
                    case "2": EditBook(); break;
                    case "3": DeleteBook(); break;
                    case "4": SearchBooks(); break;
                    case "5": AddMember(); break;
                    case "6": EditMember(); break;
                    case "7": BorrowBook(); break;
                    case "8": ReturnBook(); break;
                    case "9": CheckAvailability(); break;
                    case "10": CalculateFine(); break;
                    case "11": ReserveBook(); break;
                    case "12": CancelReservation(); break;
                    case "13": ShowOverdueLoans(); break;
                    case "14": ShowMostReadBooks(); break;
                    case "15": ShowMemberHistory(); break;
                    case "16": ShowActiveReservations(); break;
                    case "17": ShowOccupancy(); break;
                    case "18": ManageAuthors(); break;
                    case "x": running = false; break;
                }
            }
        }

        private void AddBook()
        {
            Console.Write("Title: ");
            string title = Console.ReadLine();

            Console.Write("Author Id: ");
            if (!int.TryParse(Console.ReadLine(), out int authorId))
            { Console.WriteLine("Invalid author Id."); Pause(); return; }

            //if (!AuthorExists(authorId))
            //{
            //    Console.WriteLine("Author does not exist.");
            //    Pause();
            //    return;
            //}

            Console.WriteLine("Genre:");
            foreach (var g in Enum.GetValues(typeof(Genre)))
                Console.WriteLine($"{(int)g}. {g}");

            Console.Write("Choose genre: ");
            int genre = int.Parse(Console.ReadLine());

            if (!GenreExists(genre))
            {
                Console.WriteLine("Genre does not exist.");
                Pause();
                return;
            }

            try
            {
                service.AddBook(title, authorId, (Genre)genre);
                Console.WriteLine("Book added!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to add book.");
                Console.WriteLine("Reason: " + ex.Message);
            }



            Pause();
        }

        private void EditBook()
        {
            var books = service.GetAllBooks();
            foreach (var book in books)
            {
                Console.WriteLine($"{book.Id}. {book.Title}\t| {book.Author.Name}({book.AuthorId})");
            }

            Console.Write("Book Id: ");
            int id = int.Parse(Console.ReadLine());

            //if (!BookExists(id))
            //{
            //    Console.WriteLine("Book does not exist.");
            //    Pause();
            //    return;
            //}
            

            Console.Write("New title: ");
            string title = Console.ReadLine();

            Console.Write("New author Id: ");
            if (!int.TryParse(Console.ReadLine(), out int authorId))
            { Console.WriteLine("Invalid author Id."); Pause(); return; }

            //if (!AuthorExists(authorId))
            //{
            //    Console.WriteLine("Author does not exist.");
            //    Pause();
            //    return;
            //}

            Console.WriteLine("Genre:");
            foreach (var g in Enum.GetValues(typeof(Genre)))
                Console.WriteLine($"{(int)g}. {g}");

            Console.Write("Choose genre: ");
            if (!int.TryParse(Console.ReadLine(), out int genre) || !GenreExists(genre))
            {
                Console.WriteLine("Genre does not exist.");
                Pause();
                return;
            }

            try
            {
                service.EditBook(id, title, authorId, (Genre)genre);
                Console.WriteLine("Book updated!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to update book.");
                Console.WriteLine("Reason: " + ex.Message);
            }

            Pause();
        }

        private void DeleteBook()
        {
            Console.Write("Book Id: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            { Console.WriteLine("Book Id must be number."); Pause(); return; }

            //if (!BookExists(id))
            //{
            //    Console.WriteLine("Book does not exist.");
            //    Pause();
            //    return;
            //}

            try
            {
                service.DeleteBook(id);
                Console.WriteLine("Book deleted!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to delete book.");
                Console.WriteLine("Reason: " + ex.Message);
            }

            Pause();
        }

        private void SearchBooks()
        {
            Console.WriteLine("1. By title");
            Console.WriteLine("2. By author");
            Console.WriteLine("3. By genre");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Title: ");
                    string title = Console.ReadLine();
                    var byTitle = service.SearchByTitle(title);
                    foreach (var b in byTitle)
                        Console.WriteLine($"{b.Id} | {b.Title} | {b.Author.Name} | {b.Genre}");
                    break;

                case "2":
                    Console.Write("Author Name: ");
                    string authorName = Console.ReadLine();


                    var byAuthor = service.SearchByAuthor(authorName);
                    foreach (var b in byAuthor)
                        Console.WriteLine($"{b.Id} | {b.Title} | {b.AuthorId} | {b.Genre}");
                    break;

                case "3":
                    Console.WriteLine("Genre:");
                    foreach (var g in Enum.GetValues(typeof(Genre)))
                        Console.WriteLine($"{(int)g}. {g}");

                    Console.Write("Choose: ");
                    if (!int.TryParse(Console.ReadLine(), out int genre) || !GenreExists(genre))
                    { Console.WriteLine("Invalid genre."); Pause(); return; }

                    var byGenre = service.SearchByGenre((Genre)genre);
                    foreach (var b in byGenre)
                        Console.WriteLine($"{b.Id} | {b.Title} | {b.AuthorId} | {b.Genre}");
                    break;
                default: Console.WriteLine("Invalid choice."); break;
            }

            Pause();
        }

        private void AddMember()
        {
            Console.Write("Full name: ");
            string name = Console.ReadLine();

            try
            {
                service.AddMember(name);
                Console.WriteLine("Member added!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to add member.");
                Console.WriteLine("Reason: " + ex.Message);
            }

            Pause();
        }

        private void EditMember()
        {
            Console.Write("Member Id: ");
            int id = int.Parse(Console.ReadLine());

            if (!MemberExists(id))
            {
                Console.WriteLine("Member does not exist.");
                Pause();
                return;
            }

            Console.Write("New name: ");
            string name = Console.ReadLine();

            try
            {
                service.EditMember(id, name);
                Console.WriteLine("Member updated!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Member cannot be updated.");
                Console.WriteLine("Reason: " + ex.Message);
            }

            Pause();
        }

        private void BorrowBook()
        {
            Console.Write("Book Id: ");
            int bookId = int.Parse(Console.ReadLine());

            if (!BookExists(bookId))
            {
                Console.WriteLine("Book does not exist.");
                Pause();
                return;
            }

            Console.Write("Member Id: ");
            int memberId = int.Parse(Console.ReadLine());

            if (!MemberExists(memberId))
            {
                Console.WriteLine("Member does not exist.");
                Pause();
                return;
            }

            try
            {
                service.BorrowBook(bookId, memberId);
                Console.WriteLine("Book borrowed!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Book cannot be borrowed.");
                Console.WriteLine("Reason: " + ex.Message);
            }

            Pause();
        }

        private void ReturnBook()
        {
            Console.Write("Loan Id: ");
            int loanId = int.Parse(Console.ReadLine());

            if (!LoanExists(loanId))
            {
                Console.WriteLine("Loan does not exist.");
                Pause();
                return;
            }

            try
            {
                service.ReturnBook(loanId);
                Console.WriteLine("Book returned!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Book return failed.");
                Console.WriteLine("Reason: " + ex.Message);
            }

            Pause();
        }

        private void CheckAvailability()
        {
            Console.Write("Book Id: ");
            int id = int.Parse(Console.ReadLine());

            if (!BookExists(id))
            {
                Console.WriteLine("Book does not exist.");
                Pause();
                return;
            }

            bool available = service.IsAvailable(id);
            Console.WriteLine(available ? "Available" : "Not available");

            Pause();
        }

        private void CalculateFine()
        {
            Console.Write("Loan Id: ");
            int id = int.Parse(Console.ReadLine());

            if (!LoanExists(id))
            {
                Console.WriteLine("Loan does not exist.");
                Pause();
                return;
            }

            decimal fine = service.CalculateFine(id);
            Console.WriteLine($"Fine: {fine} lv");

            Pause();
        }

        private void ReserveBook()
        {
            Console.Write("Book Id: ");
            int bookId = int.Parse(Console.ReadLine());

            if (!BookExists(bookId))
            {
                Console.WriteLine("Book does not exist.");
                Pause();
                return;
            }

            Console.Write("Member Id: ");
            int memberId = int.Parse(Console.ReadLine());

            if (!MemberExists(memberId))
            {
                Console.WriteLine("Member does not exist.");
                Pause();
                return;
            }

            try
            {
                service.ReserveBook(bookId, memberId);
                Console.WriteLine("Book reserved!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Reservation failed.");
                Console.WriteLine("Reason: " + ex.Message);
            }

            Pause();
        }

        private void CancelReservation()
        {
            Console.Write("Reservation Id: ");
            int id = int.Parse(Console.ReadLine());

            if (!ReservationExists(id))
            {
                Console.WriteLine("Reservation does not exist.");
                Pause();
                return;
            }

            try
            {
                service.CancelReservation(id);
                Console.WriteLine("Reservation cancelled!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to cancel reservation.");
                Console.WriteLine("Reason: " + ex.Message);
            }

            Pause();
        }

        private void ShowOverdueLoans()
        {
            var loans = service.GetOverdueLoans();

            foreach (var l in loans)
                Console.WriteLine($"{l.Id} | Book {l.BookId} | Member {l.MemberId} | {l.LoanDate}");

            Pause();
        }

        private void ShowMostReadBooks()
        {
            var list = service.GetMostReadBooks();

            foreach (var item in list)
                Console.WriteLine($"{item.book.Id} | {item.book.Title} | Reads: {item.count}");

            Pause();
        }

        private void ShowMemberHistory()
        {
            Console.Write("Member Id: ");
            int id = int.Parse(Console.ReadLine());

            if (!MemberExists(id))
            {
                Console.WriteLine("Member does not exist.");
                Pause();
                return;
            }

            var loans = service.GetMemberHistory(id);

            foreach (var l in loans)
                Console.WriteLine($"{l.Id} | Book {l.BookId} | {l.LoanDate} | {l.Status}");

            Pause();
        }

        private void ShowActiveReservations()
        {
            Console.Write("Member Id: ");
            int id = int.Parse(Console.ReadLine());

            if (!MemberExists(id))
            {
                Console.WriteLine("Member does not exist.");
                Pause();
                return;
            }

            var res = service.GetActiveReservations(id);

            foreach (var r in res)
                Console.WriteLine($"{r.Id} | Book {r.BookId} | {r.Date}");

            Pause();
        }

        private void ShowOccupancy()
        {
            int count = service.GetBorrowedBooksCount();
            Console.WriteLine($"Borrowed books: {count}");

            Pause();
        }

        private void ManageAuthors()
        {
            Console.WriteLine("1. Add author");
            Console.WriteLine("2. Edit author");
            Console.WriteLine("3. Delete author");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    try
                    {
                        service.AddAuthor(name);
                        Console.WriteLine("Author added!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Failed to add author.");
                        Console.WriteLine("Reason: " + ex.Message);
                    }
                    
                    break;

                case "2":
                    Console.Write("Author Id: ");
                    if (!int.TryParse(Console.ReadLine(), out int editId))
                    { Console.WriteLine("Invalid author Id."); break; }

                    //if (!AuthorExists(id))
                    //{
                    //    Console.WriteLine("Author does not exist.");
                    //    Pause();
                    //    return;
                    //}

                    Console.Write("New name: ");
                    string newName = Console.ReadLine();
                    try
                    {
                        service.EditAuthor(editId, newName);
                        Console.WriteLine("Author updated!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Failed to updated author.");
                        Console.WriteLine("Reason: " + ex.Message);
                    }
                    
                    break;

                case "3":
                    Console.Write("Author Id: ");
                    if (!int.TryParse(Console.ReadLine(), out int delId))
                    { Console.WriteLine("Author Id must be number."); break; }

                    //if (!AuthorExists(delId))
                    //{
                    //    Console.WriteLine("Author does not exist.");
                    //    Pause();
                    //    return;
                    //}

                    try
                    {
                        service.DeleteAuthor(delId);
                        Console.WriteLine("Author deleted!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Failed to delete author.");
                        Console.WriteLine("Reason: " + ex.Message);
                    }
                    break;
                default: Console.WriteLine("Invalid choice."); break;
            }

            Pause();
        }

        private bool GenreExists(int genre)
        {
            return Enum.IsDefined(typeof(Genre), genre);
        }

        private bool BookExists(int id)
        {
            try
            {
                service.IsAvailable(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        //private bool AuthorExists(int id)
        //{
        //    try
        //    {
        //        service.SearchByAuthor(id);
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}

        private bool MemberExists(int id)
        {
            try
            {
                service.GetMemberHistory(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool LoanExists(int id)
        {
            try
            {
                service.CalculateFine(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private bool ReservationExists(int id)
        {
            try
            {
                service.CancelReservation(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
