using _21May.DAL;
using Microsoft.EntityFrameworkCore;

namespace _21May
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer("Data Source=.\\SQLEXPRESS; Database=Scenic; Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=0");
            });
            var app = builder.Build();

           app.MapControllerRoute(
            name: "areas",
            pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
          );
            app.MapControllerRoute(
            name: "areas",
            pattern: "{controller=Home}/{action=Index}/{id?}"
          );
            app.UseStaticFiles();
            app.Run();
        }
    }
}
