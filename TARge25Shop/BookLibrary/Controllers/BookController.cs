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

        {
            return View();
        }
    }
}
