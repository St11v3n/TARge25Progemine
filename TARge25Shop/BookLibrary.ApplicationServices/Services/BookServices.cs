using BookLibrary.Core.Domain;
using BookLibrary.Core.Dto;
using BookLibrary.Core.ServiceInterface;
using BookLibrary.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.ApplicationServices.Services
{
    
    public class BookServices : IBookServices
    {
       //See siis loob tühja muutujat _context, mille andmetüüp on BookLibraryContext, see on nagu konteiner.
        private readonly BookLibraryContext _context;

        //Faili konstruktor, mis siis võtab muutuja context, mille sees on siis BookLibraryContext parameetrid võetud ning pantakse seda _context muutuja sisse.
        public BookServices (BookLibraryContext context)
        {
            _context = context;
        }

    }
}
