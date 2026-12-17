using BookLibrary.Core.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic; //Siin on juba eksisteerivad  namespace-id, mis on siia faili toodud kaustades using lauset. Need using laused võimaldavad kasutada
                                  //nende namespacite vahendid ilma uue
                                  //namespace-i ise koostmist ning nende vahendite ise nupputamiseta.
                                  //Enne, et see using lause saaks üldse töötada, on vaja nende namespace-ide jaoks
                                  //NuGet pakette laadida sisse projekti jaoks, kus see fail eksisteerib. See on juba tehtud. Lisaks, mõned namespace-id olid juba genereeritud
                                  //selle klassi faili koostmisel, nagu System näiteks.
using System.Text;

namespace BookLibrary.Data
{
    //BookLibraryContext konstruktor, mis kasutab kõike vahendeid, mida DbContextil on olemas.
    public class BookLibraryContext : DbContext
    {
        //DbContextOptions siin on siis kontainer, kuhu options läheb ning <BookLibraryContext> siis määrab, millele DbContextOptions kontainer kuulub.

        //Iga kord, kui rakendust alustatakse, Program.cs koostab andmebaasi seaded ning need seaded pantakse DbContextOptions kontainerile, mis on määratud ainult
        //BookLibraryContexti jaoks tänu nurksuludes lisatud klassile.
        public BookLibraryContext(DbContextOptions<BookLibraryContext> options)
            : base(options) { }

        public DbSet<Book> Books { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Reader> Readers { get; set; }
    }
}
