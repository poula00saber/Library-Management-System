using Library_Management_System.Contexts;
using Library_Management_System.Intefaces;
using Library_Management_System.Models;
using Library_Management_System.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Library_Management_System
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<LibraryDbContext>(options=> options.UseSqlServer (builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<IBorrowedBooksRepository, BorrowedBooksRepository>();
            builder.Services.AddScoped<IBookRepository, BookRepository>();
            builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(conf => { 
            conf.Password.RequireDigit = true;
                conf.Password.RequiredLength = 8;
                    
                conf.Password.RequireLowercase = true;
                conf.Password.RequireUppercase = true;

            })
                .AddEntityFrameworkStores<LibraryDbContext>();

            builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            
            app.UseStaticFiles();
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
