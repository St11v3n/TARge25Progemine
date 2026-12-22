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
        {
            return View();
        }
    }
}
