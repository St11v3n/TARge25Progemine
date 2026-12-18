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

        public async Task<Reader> AddReader(ReaderDto dto)
        {
            Reader reader = new();

            reader.Id = Guid.NewGuid();
            reader.FullName = dto.FullName;
            reader.Email = dto.Email;

            _context.Readers.Add(reader);
            await _context.SaveChangesAsync();
            return reader;
        }
    }
}
