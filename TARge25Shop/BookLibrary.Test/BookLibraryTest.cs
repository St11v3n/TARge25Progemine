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

        //Ei ole olemas meetod, mis otsib laenutusi selle järgi, et neil ReturnDate on puudu, seetõttu võtsin abiks GetAllLoans() meetodi ning koostasin muutujat, mis paneb paika
        //filtreerimist, mis otsib laenutusi, kus ReturnDate- i väärtus on null.
        [Fact]
        public async Task Should_FindLoansWithMissingReturnDate_WhenLoanIsActive()
        {
            //arrange

            var bookA = await Svc<IBookServices>().Create(BookA());

            var bookB = await Svc<IBookServices>().Create(BookB());

            var readerA = await Svc<IReaderServices>().Create(ReaderA());

            var active_loan = await Svc<ILoanServices>().Create(Loan(bookB, readerA));

            var returned_loan = await Svc<ILoanServices>().Create(Loan(bookA, readerA));

            await Svc<ILoanServices>().MarkTheBookAsReturnedAndSaveTheReturnDate(returned_loan.Id);

            //act
            var all_loans = await Svc<ILoanServices>().GetAllLoans();

            var active_loans = all_loans.Where(x => x.ReturnDate == null).ToList();

            //assert
            Assert.Single(active_loans);
            Assert.Equal(active_loan.Id, active_loans[0].Id);
            Assert.DoesNotContain(active_loans, x => x.Id == returned_loan.Id);
        }

        [Fact]
        public async Task Should_ChangeTitleOfAnExistingBook_WhenExecutingChangeTitleMethod()
        {
            //arrange
            var book = await Svc<IBookServices>().Create(BookA());

            //act
            await Svc<IBookServices>().ChangeTitle(new BookDto 
            { 
                Id = book.Id,
                Title = "Olive Garden, The Holy Grail Of Bread Sticks",
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = true
            });

            var updated_book = await Svc<IBookServices>().GetBookById(book.Id);

            //assert
            Assert.NotNull(updated_book);
            Assert.Equal("Olive Garden, The Holy Grail Of Bread Sticks", updated_book.Title);



        }

        [Fact]
        public async Task Should_ChangeIsAvailableToTrue_WhenSavingAReturnDate()
        {
            //arrange
            var book = await Svc<IBookServices>().Create(BookB());

            var reader = await Svc<IReaderServices>().Create(ReaderA());

            var loan = await Svc<ILoanServices>().Create(Loan(book, reader));

            //act
            var save_return_date = await Svc<ILoanServices>().MarkTheBookAsReturnedAndSaveTheReturnDate(loan.Id);

            var updated_book = await Svc<IBookServices>().GetBookById(book.Id);

            //assert
            Assert.True(updated_book.IsAvailable);
            Assert.NotNull(save_return_date.ReturnDate);
        }

        [Fact]
        public async Task Should_BeAbleToFindReader_WhenCreatingAndSaving()
        {
            //arrange
            var reader = await Svc<IReaderServices>().Create(ReaderA());

            //act
            var find_reader = await Svc<IReaderServices>().GetReaderById(reader.Id);

            //assert
            Assert.NotNull(find_reader);
        }

        [Fact]
        public async Task ShouldNot_DeleteBook_WhenItIsBorrowed()
        {
            //arrange
            var book = await Svc<IBookServices>().Create(BookB());

            var reader = await Svc<IReaderServices>().Create(ReaderA());

            var loan = await Svc<ILoanServices>().Create(Loan(book, reader));

            //act
            var delete_book = await Svc<IBookServices>().Delete(book.Id);

            var check_book = await Svc<IBookServices>().GetBookById(book.Id);

            //assert
            Assert.Null(delete_book);
            Assert.NotNull(check_book);
        }

        [Fact]
        public async Task Should_DeleteBook_WhenItIsntBorrowed()
        {

            //arrange
            var book = await Svc<IBookServices>().Create(BookA());

            

            //act
             await Svc<IBookServices>().Delete(book.Id);

            var check_book = await Svc<IBookServices>().GetBookById(book.Id);

            //assert
            Assert.Null(check_book);

        }

        [Fact]
        public async Task Should_FindAllLoansBySpecificReaderId_WhenThatSpecificReaderIdIsProvided()
        {
            //arrange
            var reader1 = await Svc<IReaderServices>().Create(ReaderA());

            var reader2 = await Svc<IReaderServices>().Create(new ReaderDto
            {
                Id = Guid.NewGuid(),
                FullName = "Darkwing Duck",
                Email = "darkwing.duck@forreal.test"
            });

            var bookA = await Svc<IBookServices>().Create(BookA());

            var bookB = await Svc<IBookServices>().Create(BookB());

            var bookC = await Svc<IBookServices>().Create(BookC());

            var reader1_loan1 = await Svc<ILoanServices>().Create(Loan(bookA, reader1));
            var reader1_loan2 = await Svc<ILoanServices>().Create(Loan(bookB, reader1));

            var reader2_loan =  await Svc<ILoanServices>().Create(Loan(bookC, reader2));

            await Svc<ILoanServices>().MarkTheBookAsReturnedAndSaveTheReturnDate(reader1_loan1.Id);

            //act
            var reader1_all_loans = await Svc<ILoanServices>().FindAllLoansByReaderId(reader1.Id);

            //assert
            Assert.Equal(2, reader1_all_loans.Count);
            Assert.Contains(reader1_all_loans, x => x.Id == reader1_loan1.Id && x.ReturnDate != null);
            Assert.Contains(reader1_all_loans, x => x.Id == reader1_loan2.Id && x.ReturnDate == null);
            Assert.DoesNotContain(reader1_all_loans, x => x.Id == reader2_loan.Id );



        }

        [Fact]
        public async Task Should_FindOnlyBooksWithPublishedYear2020_When2020IsTheProvidedPublishedYear()
        {
            //arrange
            var bookA = await Svc<IBookServices>().Create(BookA());

            var bookB = await Svc<IBookServices>().Create(BookB());

            var bookC = await Svc<IBookServices>().Create(BookC());

            //act
            var book_with_publishedyear_2020 = await Svc<IBookServices>().FindBooksByPublishedYear(2020);

            //assert
            Assert.Equal(2, book_with_publishedyear_2020.Count);
            Assert.Contains(book_with_publishedyear_2020, x => x.Id == bookA.Id);
            Assert.Contains(book_with_publishedyear_2020, x => x.Id == bookC.Id);
            Assert.DoesNotContain(book_with_publishedyear_2020, x => x.Id == bookB.Id);
        }


        // Ei ole olemas meetod, mis otsib raamatuid autori kaudu, seetõttu kasutasin abiks GetAllBooks() meetodi ning tegin muutujat, mis paneb paika filtreerimist, mis otsib raamatu,
        //mille autori väärtus on "Mari Tamm".
        [Fact]
        public async Task Should_FindBooksByAuthor_WhenAuthorNameMatches()
        {
            //arrange
            var book = await Svc<IBookServices>().Create(BookA());

            await Svc<IBookServices>().Create(BookB());

            var find_all_books = await Svc<IBookServices>().GetAllBooks();

            //act
            var find_book_by_author = find_all_books.Where(x => x.Author == "Mari Tamm").ToList();

            //assert
            Assert.Single(find_book_by_author);
            Assert.Equal(book.Id, find_book_by_author[0].Id);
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
