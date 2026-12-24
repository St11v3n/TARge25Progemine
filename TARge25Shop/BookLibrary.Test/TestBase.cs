using BookLibrary.ApplicationServices.Services;
using BookLibrary.Core.ServiceInterface;
using BookLibrary.Data;
using BookLibrary.Test.Macros;
using BookLibrary.Test.Mock;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace BookLibrary.Test
{
    public abstract class TestBase
    {
        protected IServiceProvider serviceProvider {  get; set; }

        protected TestBase()
        {
            var services = new ServiceCollection();
            SetupServices(services);
            serviceProvider = services.BuildServiceProvider();
        }


        public virtual void SetupServices(IServiceCollection services)
        {
            services.AddScoped<IBookServices, BookServices>();
            services.AddScoped<ILoanServices, LoanServices>();
            services.AddScoped<IReaderServices, ReaderServices>();
            services.AddScoped<IHostEnvironment, MockIHostEnvironment>();

            services.AddDbContext<BookLibraryContext>(x =>
            {
                x.UseInMemoryDatabase(Guid.NewGuid().ToString());
                x.ConfigureWarnings(b => b.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });

            RegisterMacros(services);
        }

        private void RegisterMacros(IServiceCollection services)
        {
            var macroBaseType = typeof(IMacros);

            var macros = macroBaseType.Assembly.GetTypes()
                .Where(t => macroBaseType.IsAssignableFrom(t)
                && !t.IsInterface && !t.IsAbstract);

            foreach (var macro in macros)
            {
                services.AddSingleton(macros);
            }
        }

        protected T Svc<T>()
        {
            return serviceProvider.GetService<T>();
        }

        public void Dispose()
        {

        }


    }
}
