using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.Core.ServiceInterface
{
    public interface IBookServices
    {
        Task<Book> Create(BookDto dto);

        Task<List<Book>> FindBooksByPublishedYear(int PublishedYear);

        Task<Book> FindABookByTitle(string Title);

        Task<List<Book>> FindBooksByIsNotAvailable(bool IsAvailable);

        Task<Book> ChangeTitle(BookDto dto);

        Task<Book> Delete(Guid id);

        Task<List<Book>> GetAllBooks();

        Task<Book> GetBookById(Guid id);






    }
}
