using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieSphere.Data;
using MovieSphere.Models;
using MovieSphere.Services;
using System.Security.Claims;
using System.IO;

namespace MovieSphere.Controllers
{
    [Authorize]
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ActivityLogService _log;

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, ActivityLogService log)
        {
            _context = context;
            _env = env;
            _log = log;
        }

        // GET: Movies (with search, sort, pagination)
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search, string? sort, int page = 1,
            string? genre = null, int? yearFrom = null, int? yearTo = null, double? minRating = null)
        {
            const int pageSize = 6;
            var query = _context.Movies.AsQueryable();

            // Text search
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(m => m.Title.Contains(search) || m.Director.Contains(search) || m.Genre.Contains(search));

            // Genre filter
            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(m => m.Genre == genre);

            // Year range filter
            if (yearFrom.HasValue)
                query = query.Where(m => m.ReleaseDate.Year >= yearFrom.Value);
            if (yearTo.HasValue)
                query = query.Where(m => m.ReleaseDate.Year <= yearTo.Value);

            // Rating filter
            if (minRating.HasValue)
                query = query.Where(m => m.Rating >= minRating.Value);

            // Sorting
            sort = sort?.ToLower();
            query = sort switch
            {
                "title_desc" => query.OrderByDescending(m => m.Title),
                "rating" => query.OrderBy(m => m.Rating),
                "rating_desc" => query.OrderByDescending(m => m.Rating),
                "year" => query.OrderBy(m => m.ReleaseDate),
                "year_desc" => query.OrderByDescending(m => m.ReleaseDate),
                _ => query.OrderBy(m => m.Title)
            };

            var total = await query.CountAsync();
            var movies = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            // Get distinct genres for filter dropdown
            var genres = await _context.Movies.Select(m => m.Genre).Distinct().ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);
            ViewBag.Search = search;
            ViewBag.Sort = sort;
            ViewBag.Genre = genre;
            ViewBag.YearFrom = yearFrom;
            ViewBag.YearTo = yearTo;
            ViewBag.MinRating = minRating;
            ViewBag.Genres = genres;

            return View(movies);
        }

        // GET: Movies/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.Comments)
                    .ThenInclude(c => c.User)
                .Include(m => m.Favorites)   // <-- REQUIRED FOR FAVORITES BUTTON
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // GET: Movies/Create (Admin only)
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        // POST: Movies/Create
        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Movie model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(model);

            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var ext = Path.GetExtension(imageFile.FileName).ToLower();
                if (!allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("imageFile", "Only JPG, PNG, GIF, WEBP images are allowed.");
                    return View(model);
                }

                var uploads = Path.Combine(_env.WebRootPath, "uploads", "movies");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                model.ImagePath = $"/uploads/movies/{fileName}";
            }

            model.CreatedAt = DateTime.UtcNow;
            _context.Movies.Add(model);
            await _context.SaveChangesAsync();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _log.LogAsync(userId, "Create Movie", $"Added movie: {model.Title}");

            TempData["Success"] = "Movie created successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/Edit/5 (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // POST: Movies/Edit (with image upload + protected movies)
        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Movie model, IFormFile? imageFile)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            // ========== PROTECTED MOVIES: Block image changes ==========
            var protectedTitles = new[] { "Inception", "The Dark Knight" };
            if (protectedTitles.Contains(movie.Title) && imageFile != null)
            {
                TempData["Warning"] = "This movie's poster is protected and cannot be changed.";
                return RedirectToAction(nameof(Index));
            }
            // ========== END PROTECTED MOVIES ==========

            // Update text fields
            movie.Title = model.Title;
            movie.Director = model.Director;
            movie.ReleaseDate = model.ReleaseDate;
            movie.Country = model.Country;
            movie.DurationMinutes = model.DurationMinutes;
            movie.Genre = model.Genre;
            movie.Rating = model.Rating;
            movie.Description = model.Description;
            movie.IsPublished = model.IsPublished;
            movie.UpdatedAt = DateTime.UtcNow;

            // Handle image upload (only if not protected)
            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var ext = Path.GetExtension(imageFile.FileName).ToLower();
                if (!allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("imageFile", "Only JPG, PNG, GIF, WEBP images are allowed.");
                    return View(model);
                }

                var uploads = Path.Combine(_env.WebRootPath, "uploads", "movies");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // Delete old image if exists
                if (!string.IsNullOrEmpty(movie.ImagePath))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, movie.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                movie.ImagePath = $"/uploads/movies/{fileName}";
            }

            await _context.SaveChangesAsync();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _log.LogAsync(userId, "Edit Movie", $"Edited movie: {movie.Title}");

            TempData["Success"] = "Movie updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/Delete/5 (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // POST: Movies/Delete
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();

                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                await _log.LogAsync(userId, "Delete Movie", $"Deleted movie: {movie.Title}");
                TempData["Success"] = "Movie deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}