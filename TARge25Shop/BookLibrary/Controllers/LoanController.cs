using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using BookLibrary.Core.ServiceInterface;
using BookLibrary.Data;
using BookLibrary.Models.Book;
using BookLibrary.Models.Loan;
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
        }
    }
}
