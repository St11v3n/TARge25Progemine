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
    }
}
