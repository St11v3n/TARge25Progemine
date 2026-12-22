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
        {
            return View();
        }
    }
}
