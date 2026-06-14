using System.Collections.Generic;
using System.Linq;
using System;
using LibraryManagementV3.Domain.Entities;
using LibraryManagementV3.Domain.Enums;

namespace LibraryManagementV3.Application
{
    public class LibraryService
    {
        private readonly IBookRepository bookRepo;
        private readonly IAuthorRepository authorRepo;
        private readonly IMemberRepository memberRepo;
        private readonly ILoanRepository loanRepo;
        private readonly IReservationRepository reservationRepo;

        public LibraryService(
            IBookRepository bookRepo,
            IAuthorRepository authorRepo,
            IMemberRepository memberRepo,
            ILoanRepository loanRepo,
            IReservationRepository reservationRepo)
        {
            this.bookRepo = bookRepo;
            this.authorRepo = authorRepo;
            this.memberRepo = memberRepo;
            this.loanRepo = loanRepo;
            this.reservationRepo = reservationRepo;
        }
        public IReadOnlyList<Book> GetAllBooks()
        {
            return bookRepo.GetAll();
        }
        // 1. Add new book
        public void AddBook(string title, int authorId, Genre genre)
        {
            var book = new Book(title, authorId, genre);
            var author = authorRepo.GetById(authorId);

            bookRepo.Add(book);
        }

        // 2. Edit book
        public void EditBook(int id, string title, int authorId, Genre genre)
        {
            var book = bookRepo.GetById(id);
            var author = authorRepo.GetById(authorId);      


            book.Edit(title, authorId, genre);

            bookRepo.Update(book);
        }

        // 3. Delete book
        public void DeleteBook(int id)
        {
            var book = bookRepo.GetById(id);
            bookRepo.Delete(book);
        }

        // 4. Филтри
        public IReadOnlyList<Book> SearchByAuthor(string authorName)
        {
            // return bookRepo.GetAll().Where(b => b.AuthorId == authorId).ToList();
            if (string.IsNullOrWhiteSpace(authorName))
                return Array.Empty<Book>();

            string searchedName = authorName.Trim();

            return bookRepo.GetAll()
                .Where(b => b.Author != null &&
                            b.Author.Name.Contains(
                                searchedName,
                                StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public IReadOnlyList<Book> SearchByGenre(Genre genre)
        {
            return bookRepo.GetAll().Where(b => b.Genre == genre).ToList();
        }

        public IReadOnlyList<Book> SearchByTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return Array.Empty<Book>();

            return bookRepo.GetAll()
                .Where(b => b.Title.Contains(
                    title.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // 7. Register member
        public void AddMember(string name)
        {
            var member = new Member(name);
            memberRepo.Save(member);
        }

        // 8. Edit member
        public void EditMember(int id, string name)
        {
            var updated = new Member(name);
            memberRepo.Save(updated);
        }

        // 9. Create loan
        public void BorrowBook(int bookId, int memberId)
        {
            var book = bookRepo.GetById(bookId);
            if (!book.IsAvailable)
                throw new Exception("Book is not available.");

            book.MarkAsBorrowed();
            bookRepo.Update(book);

            var loan = new Loan(bookId, memberId, DateTime.Now);
            loanRepo.Save(loan);
        }

        // 10. Return book
        public void ReturnBook(int loanId)
        {
            var loan = loanRepo.GetAll().First(l => l.Id == loanId);
            loan.ReturnBook();
            loanRepo.Update(loan);

            var book = bookRepo.GetById(loan.BookId);
            book.MarkAsReturned();
            bookRepo.Update(book);
        }

        // 11. Check availability
        public bool IsAvailable(int bookId)
        {
            return bookRepo.GetById(bookId).IsAvailable;
        }

        // 12. Calculate fine
        public decimal CalculateFine(int loanId)
        {
            var loan = loanRepo.GetAll().First(l => l.Id == loanId);
            if (loan.Status != LoanStatus.Active)
                return 0;

            int days = (DateTime.Now - loan.LoanDate).Days;
            if (days <= 14) return 0;

            return (days - 14) * 0.50m;
        }

        // 13. Create reservation
        public void ReserveBook(int bookId, int memberId)
        {
            var reservation = new Reservation(bookId, memberId, DateTime.Now);
            reservationRepo.Save(reservation);
        }

        // 14. Cancel reservation
        public void CancelReservation(int id)
        {
            reservationRepo.Delete(id);
        }

        // 15. Overdue loans
        public IReadOnlyList<Loan> GetOverdueLoans()
        {
            return loanRepo.GetAll()
                .Where(l => l.Status == LoanStatus.Active &&
                            (DateTime.Now - l.LoanDate).Days > 14)
                .ToList();
        }

        // 16. Most read books
        public IReadOnlyList<(Book book, int count)> GetMostReadBooks()
        {
            var loans = loanRepo.GetAll();
            return loans
                .GroupBy(l => l.BookId)
                .Select(g => (bookRepo.GetById(g.Key), g.Count()))
                .OrderByDescending(x => x.Item2)
                .ToList();
        }

        // 17. Member loan history
        public IReadOnlyList<Loan> GetMemberHistory(int memberId)
        {
            return loanRepo.GetByMember(memberId);
        }

        // 18. Active reservations
        public IReadOnlyList<Reservation> GetActiveReservations(int memberId)
        {
            return reservationRepo.GetByMember(memberId);
        }

        // 19. Occupancy report
        public int GetBorrowedBooksCount()
        {
            return loanRepo.GetAll().Count(l => l.Status == LoanStatus.Active);
        }

        // 20. CRUD Authors
        public void AddAuthor(string name)
        {
            authorRepo.Add(new Author(name));
        }

        public void EditAuthor(int id, string name)
        {
            var author = authorRepo.GetById(id);

            author.ChangeName(name);

            authorRepo.Update(author);
        }

        public void DeleteAuthor(int id)
        {
            var author = authorRepo.GetById(id);
            authorRepo.Delete(author);
        }
    }
}

