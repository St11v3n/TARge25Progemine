using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.Core.ServiceInterface
{
    public interface IReaderServices
    {
        Task<Reader> AddReader(ReaderDto dto);
    }
}
