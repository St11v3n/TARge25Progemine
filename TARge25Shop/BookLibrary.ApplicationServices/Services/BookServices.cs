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
    
    public class BookServices : IBookServices
    {
       //See siis loob tühja muutujat _context, mille andmetüüp on BookLibraryContext, see on nagu konteiner.
        private readonly BookLibraryContext _context;

        //Faili konstruktor, mis siis võtab muutuja context, mille sees on siis BookLibraryContext parameetrid võetud ning pantakse seda _context muutuja sisse.
        public BookServices (BookLibraryContext context)
        {
            _context = context;
        }

        //Siin on siis raamatu loomise meetod. Async on olemas, et selle meetodi tegemisel, kõik muud protsessid saavad edasi jätkata isegi kui see meetod ei ole oam tegevusi lõpetanud
        //veel. Koostakse muutuja book, mille andmetüüp on siis Book, ning vajab Create parameetreid, mis tuleb andmetüübilt BookDto ning selle muutuja on siis dto. Kui kõik vajaminevaid andmed
        //on saanud oma andmed, siis lisatakse see book _contextile, spetsiifiliselt listile Books ning salvestatakse muudatused _context muutujale ja siis tagastakse
        //muutujat book.
        public async Task<Book> Create(BookDto dto)
        {

            Book book = new();

            book.Id = Guid.NewGuid();

            book.Title = dto.Title;

            book.Author = dto.Author;

            book.PublishedYear = dto.PublishedYear;

            book.IsAvailable = true;

            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return book;

        }

        //Siin on siis meetod raamatute leidmiseks ilmumisaasta kaudu. Ehk siis otsitakse Books listist kõik raamatud,
        //millel on sama ilmumisaasta, mida kasutaja on valinud ning pantakse neid listina ja siis seda listi tagastakse.
        public async Task<List<Book>> FindBooksByPublishedYear(int PublishedYear)
        {
            var books = await _context.Books
                .Where(x => x.PublishedYear == PublishedYear)
                .ToListAsync();

            return books;
        }

        //Siin on meetod raamatu leidmiseks pealkirja kaudu. Otsitakse Books listist kõige esimese raamatu, mis tuleb selle pealkirjaga, mida
        //kasutaja on valinud ning tagastakse seda.
        public async Task<Book> FindABookByTitle(string Title)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x  => x.Title == Title);

            return book;
        }

        //Siin on meetod raamatute leidmiseks, mis on laenatud. Otsitakse Books listist raamatuid, filtriga, kus IsAvailable on false. Siis, neid kõik pantakse listi ja siis
        //seda listi tagastakse.
        public async Task<List<Book>> FindBooksByIsNotAvailable(bool IsAvailable)
        {
            var is_not_available = await _context.Books
            .Where(x => x.IsAvailable == false)
            .ToListAsync();
            return is_not_available;
        }

        
        public async Task<Book> ChangeTitle(BookDto dto)
        {
            var result = await _context.Books
                 .FirstOrDefaultAsync(x => x.Id == dto.Id);

            result.Title = dto.Title;

            _context.Books.Update(result);

            await _context.SaveChangesAsync();

            return result;

        }

        public async Task<Book> Delete(Guid id)
        {
            var result = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == id);

            if (result.IsAvailable == false)
            {
                throw new Exception("Book is being borrowed, hence cant be deleted.");
            }

            _context.Books.Remove(result);

            await _context.SaveChangesAsync();

            return result;
        }

        public async Task<List<Book>> GetAllBooks()
        {
            var get_all_books = await _context.Books.ToListAsync();

            return get_all_books;
        }

        public async Task<Book> GetBookById(Guid id)
        {
            var get_book_by_id = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == id);

            return get_book_by_id;
        }


    }
}
