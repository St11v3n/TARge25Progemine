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

        [HttpGet]
        public  IActionResult Create()
        {
            ReaderCreateViewModel result = new();

            return View("Create", result);

            
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReaderCreateViewModel vm)
        {
            var dto = new ReaderDto
            {
                Id = vm.Id,
                FullName = vm.FullName,
                Email = vm.Email
            };

            var result = await _readerServices.Create(dto);

            if (result != null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var reader = await _readerServices.GetReaderById(id);

            if (reader == null)
            {
                return NotFound();
            }

            var vm = new ReaderDeleteViewModel
            {
                Id = reader.Id,
                FullName = reader.FullName,
                Email = reader.Email
            };

            return View("Delete", vm);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmation(Guid id)
        {
            var result = await _readerServices.Delete(id);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task <IActionResult> Details (Guid id)
        {
            var details = await _readerServices.GetReaderById(id);

            if (details == null)
            {
                return NotFound();
            }

            var vm = new ReaderDetailsViewModel
            {
                Id = details.Id,
                FullName = details.FullName,
                Email = details.Email
            };

            return View("Details", vm);
        


        }

    }
}
