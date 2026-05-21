using _21May.DAL;
using _21May.Models;
using Microsoft.AspNetCore.Mvc;

namespace _21May.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Products> Memmed = _context.products.ToList();
            return View(Memmed);
           
        }
    }
}
