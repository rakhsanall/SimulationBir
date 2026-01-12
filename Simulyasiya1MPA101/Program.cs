using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Simulyasiya1MPA101.Contexts;
using Simulyasiya1MPA101.Controllers;

namespace Simulyasiya1MPA101
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(options => {
                options.UseSqlServer(builder.Configuration.GetConnectionString("default"));
            });
            var app = builder.Build();
            app.UseStaticFiles();
            app.UseRouting();
            app.MapControllerRoute(
                name: "areas",
                 pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
                      );




            app.MapDefaultControllerRoute();


            app.Run();
        }
    }
}
