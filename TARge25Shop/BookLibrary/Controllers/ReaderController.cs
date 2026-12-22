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

        public async Task<IActionResult> Index()
        {
            var readers = await _readerServices.GetAllReaders();

            var result = readers.Select(x => new ReaderIndexViewModel
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email
            });

            return View(result);
        }
    }
}
