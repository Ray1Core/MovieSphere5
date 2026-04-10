using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieSphere.Data;
using MovieSphere.Models;
using MovieSphere.Services;
using System.Security.Claims;

namespace MovieSphere.Controllers
{
    [Authorize]
    public class FavoritesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ActivityLogService _log;

        public FavoritesController(ApplicationDbContext context, ActivityLogService log)
        {
            _context = context;
            _log = log;
        }

        // GET: Favorites (list user's favorite movies)
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var favorites = await _context.Favorites
                .Include(f => f.Movie)
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();
            return View(favorites);
        }

        // POST: Favorites/Toggle
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int movieId)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var existing = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.MovieId == movieId);

            if (existing == null)
            {
                _context.Favorites.Add(new Favorite
                {
                    UserId = userId,
                    MovieId = movieId,
                    CreatedAt = DateTime.UtcNow
                });
                await _log.LogAsync(userId, "Add Favorite", $"Added movie ID {movieId} to favorites");
                TempData["Success"] = "Movie added to favorites.";
            }
            else
            {
                _context.Favorites.Remove(existing);
                await _log.LogAsync(userId, "Remove Favorite", $"Removed movie ID {movieId} from favorites");
                TempData["Success"] = "Movie removed from favorites.";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "Movies", new { id = movieId });
        }
    }
}