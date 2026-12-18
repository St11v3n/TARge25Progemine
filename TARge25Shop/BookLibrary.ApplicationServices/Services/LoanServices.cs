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

    }
}
