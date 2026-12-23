using BookLibrary.ApplicationServices.Services;
using BookLibrary.Core.Dto;
using BookLibrary.Core.ServiceInterface;
using BookLibrary.Data;
using BookLibrary.Models.Book;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Controllers
{
    public class BookController : Controller
    {
        private readonly IBookServices _bookServices;


        public BookController(IBookServices bookServices)
        {
            _bookServices = bookServices;
        }


        public async Task <IActionResult> Index()
        {
            var books = await _bookServices.GetAllBooks();

            var result =  books.Select(x => new BookIndexViewModel
                {
                    Id = x.Id,
                    Title = x.Title,
                    Author = x.Author,
                    PublishedYear = x.PublishedYear,
                    IsAvailable = x.IsAvailable
                });

            return View(result);
            
        }

        [HttpGet]
        public IActionResult Create()
        {
            BookCreateViewModel result = new();
            return View("Create", result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(BookCreateViewModel vm)
        {
            var dto = new BookDto
            {
                Id = vm.Id,
                Title = vm.Title,
                Author = vm.Author,
                PublishedYear = vm.PublishedYear,
                IsAvailable = vm.IsAvailable
            };

            var result = await _bookServices.Create(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task <IActionResult> FindBooksByPublishedYear(int PublishedYear)
        {
            var search_by_published_year = await _bookServices.FindBooksByPublishedYear(PublishedYear);

            var result = search_by_published_year.Select(x => new BookDetailsViewModel
            { Id = x.Id, Title = x.Title, Author = x.Author, PublishedYear = x.PublishedYear, IsAvailable = x.IsAvailable }).ToList();

            return View("BooksByPublishedYear", result);
        }

        [HttpGet]
        public async Task <IActionResult> FindABookByTitle (string Title)
        {
            var find_book_by_title = await _bookServices.FindABookByTitle(Title);

            if (find_book_by_title == null)
            {
                return RedirectToAction(nameof(Index));
            }

            var vm = new BookDetailsViewModel();

            vm.Id = find_book_by_title.Id;

            vm.Title = find_book_by_title.Title;

            vm.Author = find_book_by_title.Author;

            vm.PublishedYear = find_book_by_title.PublishedYear;

            vm.IsAvailable = find_book_by_title.IsAvailable;

            return View("BookByTitle", vm);

        }

        [HttpGet]
        public async Task <IActionResult> ChangeTitle(Guid id)
        {
            var book = await _bookServices.GetBookById(id);


            if (book == null)
            {
                return NotFound();
            }

            var vm = new BookUpdateViewModel()
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable
            };

            return View("BookChangeTitle", vm);


        }

        [HttpPost]
        public async Task<IActionResult> ChangeTitle(BookUpdateViewModel vm)
        {
            var dto = new BookDto
            {
                Id = vm.Id,
                Title = vm.Title,
                Author = vm.Author,
                PublishedYear = vm.PublishedYear,
                IsAvailable = vm.IsAvailable
            };

            var result = await _bookServices.ChangeTitle(dto);

            

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> FindBooksByIsNotAvailable(bool IsNotAvailable)
        {
            var find_book_by_is_not_available = await _bookServices.FindBooksByIsNotAvailable(IsNotAvailable);

            var result = find_book_by_is_not_available.Select(x => new BookDetailsViewModel
            { Id = x.Id, Title = x.Title, Author = x.Author, PublishedYear = x.PublishedYear, IsAvailable = x.IsAvailable }).ToList();

            return View("BooksByIsNotAvailable", result);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var book = await _bookServices.GetBookById(id);

            if (book == null)
            {
                return NotFound();
            }

            var vm = new BookDeleteViewModel
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable
            };

            return View("Delete", vm);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmation(Guid id)
        {
            

            var result = await _bookServices.Delete(id);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var details = await _bookServices.GetBookById(id);

            if (details == null)
            {
                return NotFound();
            }

            var vm = new BookDetailsViewModel
            {
                Id = details.Id,
                Title = details.Title,
                Author = details.Author,
                PublishedYear = details.PublishedYear,
                IsAvailable = details.IsAvailable
            };

            return View("Details", vm);



        }








    }
}
