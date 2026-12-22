using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.Core.ServiceInterface
{
    public interface IReaderServices
    {
        Task<Reader> Create(ReaderDto dto);

        Task<List<Reader>> GetAllReaders();

        Task<Reader> GetReaderById(Guid id);

        Task<Reader> Delete(Guid id);
    }
}
