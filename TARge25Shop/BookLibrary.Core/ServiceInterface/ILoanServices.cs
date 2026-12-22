using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.Core.ServiceInterface
{
    public interface ILoanServices
    {
        Task<List<Loan>> FindAllLoansByReaderId(Guid ReaderId);

        Task<Loan> MarkTheBookAsReturnedAndSaveTheReturnDate(Guid id);

        Task<List<Loan>> GetAllLoans();

        Task<Loan> GetLoanById(Guid Id);

        Task<Loan> Create(LoanDto dto);

        Task<Loan> Delete(Guid id);


    }
}
