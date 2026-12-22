using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using BookLibrary.Core.ServiceInterface;
using BookLibrary.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.ApplicationServices.Services
{
    public class LoanServices : ILoanServices
    {
        private readonly BookLibraryContext _context;

        public LoanServices( BookLibraryContext context)
        {
            _context = context;
        }

        public async Task<List<Loan>> FindAllLoansByReaderId(Guid ReaderId)
        {
            var loans_by_readerid = await _context.Loans
                .Where(x => x.ReaderId == ReaderId)
                .ToListAsync();

            return loans_by_readerid;
        }

        public async Task<Loan> MarkTheBookAsReturnedAndSaveTheReturnDate(Guid id)
        {
            var loan = await _context.Loans.FirstOrDefaultAsync(x => x.Id == id);

            loan.ReturnDate = DateTime.Now;

            _context.Loans.Update(loan);

            var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == loan.BookId);

            

            book.IsAvailable = true;

            await _context.SaveChangesAsync();

            return loan;


        }

        public async Task <List<Loan>> GetAllLoans()
        {
            var get_all_loans = await _context.Loans.ToListAsync();

            return get_all_loans;
        }

        public async Task <Loan> GetLoanById(Guid id)
        {
            var get_loan_by_id = await _context.Loans
                .FirstOrDefaultAsync(x => x.Id == id);

            return get_loan_by_id;
        }

        public async Task<Loan> Create(LoanDto dto)

        {
            Loan loan = new();

            loan.Id = Guid.NewGuid();
            loan.BookId = dto.BookId;
            loan.ReaderId = dto.ReaderId;
            loan.LoanDate = dto.LoanDate;
            loan.ReturnDate = null;

            var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == loan.BookId);

            if (book == null || !book.IsAvailable)
            {
                return null;
            }

            book.IsAvailable = false;

            _context.Loans.Add(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task<Loan> Delete(Guid id)
        {
            var result = await _context.Loans.FirstOrDefaultAsync(x =>x.Id == id);

            _context.Loans.Remove(result);

            var book = await _context.Books.FirstOrDefaultAsync(x =>x.Id == result.BookId);

            if (result.ReturnDate == null)
            { 
                book.IsAvailable = true;
            }

            await _context.SaveChangesAsync();

            return result;
        }



    }
}
