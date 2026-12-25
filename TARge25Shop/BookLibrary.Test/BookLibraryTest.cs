using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using BookLibrary.Core.ServiceInterface;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace BookLibrary.Test
{
    public class BookLibraryTest : TestBase
    {

        [Fact]
        public async Task Should_CreateNewBookAndSave_WhenIsAvailableIsTrue()
        {
            //arrange
            

            //act

            var result = await Svc<IBookServices>().Create(BookA());
            var check_book = await Svc<IBookServices>().GetBookById(result.Id);

            //assert
            Assert.NotNull(check_book);
            Assert.True(result.IsAvailable == true);
        }

        [Fact]
        public async Task Should_GetBookByTitle_WhenCorrectTitleIsProvided()
        {
            //arrange
            var book = await Svc<IBookServices>().Create(BookB());

            //act
            var check_book_by_title = await Svc<IBookServices>().FindABookByTitle(book.Title);

            //assert
            Assert.NotNull(check_book_by_title);
        }

        [Fact]
        public async Task ShouldNot_GetBookByTitle_WhenTitleDoesntExist()
        {
            //arrange
            var book = await Svc<IBookServices>().Create(BookB());


            //act
            var check_book_by_title = await Svc<IBookServices>().FindABookByTitle("Olive Garden, The Holy Grail Of Bread Sticks");

            //assert
            Assert.Null(check_book_by_title);
        }
        private BookDto BookA()
        {
            return new BookDto
            {
                Id = Guid.NewGuid(),
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishedYear = 2020,
                IsAvailable = true
            };
        }

        private BookDto BookB()
        {
            return new BookDto
            {
                Id = Guid.NewGuid(),
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = true
            };
        }

        private BookDto BookC()
        {
            return new BookDto
            {
                Id = Guid.NewGuid(),
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishedYear = 2020,
                IsAvailable = true
            };
        }

        private ReaderDto ReaderA()
        {
            return new ReaderDto
            {
                Id = Guid.NewGuid(),
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };
        }

        private LoanDto Loan(BookDto BookB, ReaderDto ReaderA)
        {
            return new LoanDto
            {
                Id = Guid.NewGuid(),
                BookId = BookB.Id,
                ReaderId = ReaderA.Id,
                LoanDate = DateTime.Now,
                ReturnDate = null
            };
        }
    }
}
