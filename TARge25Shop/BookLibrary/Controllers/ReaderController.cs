using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using BookLibrary.Core.ServiceInterface;
using BookLibrary.Data;
using BookLibrary.Models.Loan;
using BookLibrary.Models.Reader;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.Controllers
{
    public class ReaderController : Controller
    {
        private readonly IReaderServices _readerServices;

        public ReaderController(IReaderServices readerServices)
        {
            _readerServices = readerServices;
        }
        {
            return View();
        }
    }
}
