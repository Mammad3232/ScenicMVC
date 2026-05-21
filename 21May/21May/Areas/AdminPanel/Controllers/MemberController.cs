using _21May.Areas.AdminPanel.ViewModel;
using _21May.DAL;
using _21May.Models;
using Microsoft.AspNetCore.Mvc;

namespace _21May.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        public MemberController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.products.Where(c => !c.IsDeleted));
        }
        public IActionResult Create()
        {

            return View();

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async  Task <IActionResult> Create(CreateVM createvm) { 
            if (!ModelState.IsValid)
            {
                return View(createvm);
            }
            Products newMember = new Products
            {
                 ImageURL=createvm.ImageURL,
                Name=createvm.Name,
                Description=createvm.Description
            };


            await _context.products.AddAsync(newMember);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }

        public IActionResult Update(int? id)
        {
            if (id == null) return BadRequest();
            Products product = _context.products.FirstOrDefault(x => x.Id == id);
            if (product == null)
            {
                return BadRequest();
            }
            UpdateVM updatevm = new UpdateVM
            {
                ImageURL = product.ImageURL,
                Name = product.Name,
                Description = product.Description
            };
            return View(updatevm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int? id, UpdateVM updateVM)
        {
            if (id == null) return BadRequest();
            Products product = _context.products.FirstOrDefault(y => y.Id == id);
            if (product == null)
            {
                return BadRequest();
            }
            product.ImageURL = updateVM.ImageURL;
            product.Name = updateVM.Name;
            product.Description = updateVM.Description;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return BadRequest();
            Products product = _context.products.Where(c => !c.IsDeleted).FirstOrDefault(y => y.Id == id);
            if (product == null)
            {
                return BadRequest();
            }
            product.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
    }
}
