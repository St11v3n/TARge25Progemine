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

        public async Task<Loan> MarkTheBookAsReturnedAndSaveTheReturnDate(LoanDto dto)
        {
            Loan loan = new();

            loan.Id = dto.Id;
            loan.BookId = dto.BookId;
            loan.ReaderId = dto.ReaderId;
            loan.LoanDate = dto.LoanDate;
            loan.ReturnDate = DateTime.Now;

            _context.Loans.Update(loan);

            var book = await _context.Books.FirstOrDefaultAsync(x => x.Id == dto.BookId);

            

            book.IsAvailable = true;

            await _context.SaveChangesAsync();

            return loan;







        }

        
    }
}
