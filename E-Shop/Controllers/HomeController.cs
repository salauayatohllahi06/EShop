
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EShop.Models;
using EShop.Data;

namespace EShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // HOME PAGE



        public async Task<IActionResult> Index()
        {
            // Get latest products
            var products = await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .OrderByDescending(p => p.Id)
                .Take(8)
                .ToListAsync();

            // Get categories
            var categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            ViewBag.Categories = categories;

            // Get currently active flash sale
            var now = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

            var flashSale = await _context.FlashSales
                .AsNoTracking()
                .Include(f => f.Items)
                .ThenInclude(i => i.Product)
                .Where(f =>
                    f.IsActive &&
                    f.StartDate <= now &&
                    f.EndDate > now)
                .OrderByDescending(f => f.Id)
                .FirstOrDefaultAsync();

            ViewBag.FlashSale = flashSale;

            return View(products);
        }


        // PRIVACY PAGE
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
    }
}
