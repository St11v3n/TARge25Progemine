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
        {
            return View();
        }
    }
}
