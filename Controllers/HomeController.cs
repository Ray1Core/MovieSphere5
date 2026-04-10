using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieSphere.Data;
using MovieSphere.Models;

namespace MovieSphere.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Get 6 featured movies (latest published, or highest rated)
            var featuredMovies = await _context.Movies
                .Where(m => m.IsPublished)
                .OrderByDescending(m => m.CreatedAt)
                .Take(6)
                .ToListAsync();

            // Get 3 latest articles
            var latestArticles = await _context.Articles
                .Where(a => a.IsPublished)
                .OrderByDescending(a => a.PublishedAt)
                .Take(3)
                .ToListAsync();

            ViewBag.FeaturedMovies = featuredMovies;
            ViewBag.LatestArticles = latestArticles;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}