using BookLibrary.Data;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary
{
    public class Program
    {
        //See on siis koht, kus projekt üldse käivituma hakkab. 
        public static void Main(string[] args)
        {
            //See seadistab kõik vajalikud osad projekti jaoks enne käivitamist.
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            //See võimaldab vaadete ja kontrollerite kasutust, kuna kasutasin projekti templati ASP.NET Core Web App, siis see automaatselt saab juba kasutada.
            builder.Services.AddControllersWithViews();

            //See võimaldab siis teenustele kui ka kontrolleritele kasutusele võtta BookLibraryContexti, kui on vaja.
            builder.Services.AddDbContext<BookLibraryContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            //Siin võetakse kõik, mis on konfigureeritud builderis ja siis ehitakse rakendust.
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //Kuna seda rakendust käivitatakse ainult lokaalselt, siis see if lause väga kasutusele ei lähegi. Kui kasutajad oleksid seda saanud
            //kasutada kuskil internetis, siis seda if lauset kasutatakse, et siis kui midagi läheb valesti või tekib error, siis viiakse kasutajat
            //"/Home/Error" leheküljele. Samuti on ka Hsts, mis siis teeb kindlaks, et kasutaja ei saa saata mitte krüpteeritud päringuid.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            //See on siis selleks, et kasutaja veebiaaddress muutuks https-iks kuna see on turvalisem võrreldes http-iga.
            app.UseHttpsRedirection();

            //See on siis selleks, et URL-i kaudu otsustatakse, millist kontrollerit ja meetodit on vaja ning siis kuvatakse selle kaudu vaade.
            app.UseRouting();


            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}