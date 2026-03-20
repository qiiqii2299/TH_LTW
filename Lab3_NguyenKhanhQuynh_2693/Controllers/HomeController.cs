using Lab3_NguyenKhanhQuynh_2693.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using System.Diagnostics;

namespace Lab3_NguyenKhanhQuynh_2693.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index(string searchString)
        {
            var categoriesQuery = _context.Categories.Include(c => c.Products).AsQueryable();


            if (!string.IsNullOrEmpty(searchString))
            {
                searchString = searchString.ToLower();

                categoriesQuery = categoriesQuery.Where(c =>
                    c.Name.ToLower().Contains(searchString) ||
                    c.Products.Any(p => p.Name.ToLower().Contains(searchString)));

                ViewData["CurrentFilter"] = searchString;
            }

            var categories = await categoriesQuery.ToListAsync();
            return View(categories);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}