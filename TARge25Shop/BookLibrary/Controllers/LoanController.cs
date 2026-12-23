using BookLibrary.ApplicationServices.Services;
using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using BookLibrary.Core.ServiceInterface;
using BookLibrary.Data;
using BookLibrary.Models.Book;
using BookLibrary.Models.Loan;
using BookLibrary.Models.Reader;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.Controllers
{
    public class LoanController : Controller
    {
        private readonly ILoanServices _loanServices;


        public LoanController(ILoanServices loanServices)
        {
            _loanServices = loanServices;


        }
        public async Task<IActionResult> Index()
        {
            var get_all_loans = await _loanServices.GetAllLoans();

            var result = get_all_loans.Select(x => new LoanIndexViewModel
            {
                Id = x.Id,
                BookId = x.BookId,
                ReaderId = x.ReaderId,
                LoanDate = x.LoanDate,
                ReturnDate = x.ReturnDate,



            });

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> FindAllLoansByReaderId(Guid ReaderId)
        {
            var get_loans_by_reader_id = await _loanServices.FindAllLoansByReaderId(ReaderId);

            var result = get_loans_by_reader_id.Select(x => new LoanDetailsViewModel
            { Id = x.Id, BookId = x.BookId, ReaderId = x.ReaderId, LoanDate = x.LoanDate, ReturnDate = x.ReturnDate }).ToList();

            return View("LoansByReaderId", result);

        }

        [HttpGet]
        public async Task<IActionResult> MarkTheBookAsReturnedAndSaveTheReturnDate(Guid id)
        {
            var loan = await _loanServices.GetLoanById(id);

            if (loan == null)
            {
                return NotFound();
            }

            var vm = new LoanUpdateViewModel
            {
                Id = id,
                BookId = loan.BookId,
                ReaderId = loan.ReaderId,
                LoanDate = loan.LoanDate,
                ReturnDate = loan.ReturnDate
            };

            return View("SaveReturnDate",vm);


        }

        [HttpPost]
        public async Task<IActionResult> MarkTheBookAsReturnedAndSaveTheReturnDateConfrimation(Guid id)
        {
            var result = await _loanServices.MarkTheBookAsReturnedAndSaveTheReturnDate(id);

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult Create()
        {
            LoanCreateViewModel result = new();

            return View("Create", result);
        }

        [HttpPost]
        public async Task <IActionResult> Create(LoanCreateViewModel vm)
        {
            var dto = new LoanDto
            {
                Id = vm.Id,
                BookId = vm.BookId,
                ReaderId = vm.ReaderId,
                LoanDate = DateTime.Now,
                ReturnDate = vm.ReturnDate

            };

            var result = await _loanServices.Create(dto);

            if (result == null)
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var loan = await _loanServices.GetLoanById(id);

            if (loan == null)
            {
                return NotFound();
            }

            var vm = new LoanDeleteViewModel
            {
                Id = id,
                BookId = loan.BookId,
                ReaderId = loan.ReaderId,
                LoanDate = loan.LoanDate,
                ReturnDate = loan.ReturnDate
            };

            return View("Delete", vm);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmation(Guid id)
        {
            var result = await _loanServices.Delete(id);

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var details = await _loanServices.GetLoanById(id);

            if (details == null)
            {
                return NotFound();
            }

            var vm = new LoanDetailsViewModel
            {
                Id = details.Id,
                BookId = details.BookId,
                ReaderId = details.ReaderId,
                LoanDate = details.LoanDate,
                ReturnDate = details.ReturnDate
            };

            return View("Details", vm);



        }
    }
}
