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

        Task<Loan> MarkTheBookAsReturnedAndSaveTheReturnDate(LoanDto dto);


    }
}
