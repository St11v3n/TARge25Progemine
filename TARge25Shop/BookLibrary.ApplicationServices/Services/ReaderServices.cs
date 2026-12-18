using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using BookLibrary.Core.ServiceInterface;
using BookLibrary.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.ApplicationServices.Services
{
    public class ReaderServices : IReaderServices
    {
        private readonly BookLibraryContext _context;

        public ReaderServices(BookLibraryContext context)
        {
            _context = context;
        }
    }
}
