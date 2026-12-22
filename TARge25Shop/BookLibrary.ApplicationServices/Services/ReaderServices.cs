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
    public class ReaderServices : IReaderServices
    {
        private readonly BookLibraryContext _context;

        public ReaderServices(BookLibraryContext context)
        {
            _context = context;
        }

        public async Task<Reader> Create(ReaderDto dto)
        {
            Reader reader = new();

            reader.Id = Guid.NewGuid();
            reader.FullName = dto.FullName;
            reader.Email = dto.Email;

            _context.Readers.Add(reader);
            await _context.SaveChangesAsync();
            return reader;
        }

        public async Task<List<Reader>> GetAllReaders()
        {
            var get_all_readers = await _context.Readers.ToListAsync();

            return get_all_readers;
        }

        public async Task<Reader> GetReaderById(Guid id)
        {
            var get_reader_by_id = await _context.Readers.FirstOrDefaultAsync(x => x.Id == id);

            return get_reader_by_id;
        }

        public async Task<Reader> Delete(Guid id)
        {
            var result = await _context.Readers.FirstOrDefaultAsync(x => x.Id == id);

            _context.Readers.Remove(result);
            await _context.SaveChangesAsync();
            return result;
        }
    }
}
