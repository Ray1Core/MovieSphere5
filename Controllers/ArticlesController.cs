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
    public class ArticlesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ActivityLogService _log;

        public ArticlesController(ApplicationDbContext context, IWebHostEnvironment env, ActivityLogService log)
        {
            _context = context;
            _env = env;
            _log = log;
        }

        // GET: Articles (public)
        [AllowAnonymous]
        public async Task<IActionResult> Index(string? search)
        {
            var query = _context.Articles.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(a => a.Title.Contains(search) || a.Content.Contains(search) || a.ArticleType.Contains(search));

            var articles = await query.OrderByDescending(a => a.PublishedAt).ToListAsync();
            return View(articles);
        }

        // GET: Articles/Details/5 (public)
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null) return NotFound();
            return View(article);
        }

        // GET: Articles/Create (Admin only)
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        // POST: Articles/Create (FIXED - with file saving)
        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Article model, IFormFile? imageFile)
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

                var uploads = Path.Combine(_env.WebRootPath, "uploads", "articles");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                model.ImagePath = $"/uploads/articles/{fileName}";
            }

            model.PublishedAt = DateTime.UtcNow;
            _context.Articles.Add(model);
            await _context.SaveChangesAsync();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _log.LogAsync(userId, "Create Article", $"Created article: {model.Title}");

            TempData["Success"] = "Article published successfully.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Articles/Edit/5 (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null) return NotFound();
            return View(article);
        }

        // POST: Articles/Edit (FIXED - with file saving)
        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Article model, IFormFile? imageFile)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View(model);

            var article = await _context.Articles.FindAsync(id);
            if (article == null) return NotFound();

            article.Title = model.Title;
            article.Content = model.Content;
            article.ArticleType = model.ArticleType;
            article.Author = model.Author;
            article.IsPublished = model.IsPublished;

            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var ext = Path.GetExtension(imageFile.FileName).ToLower();
                if (!allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("imageFile", "Only JPG, PNG, GIF, WEBP images are allowed.");
                    return View(model);
                }

                var uploads = Path.Combine(_env.WebRootPath, "uploads", "articles");
                Directory.CreateDirectory(uploads);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploads, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // Delete old image if exists
                if (!string.IsNullOrEmpty(article.ImagePath))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, article.ImagePath.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                article.ImagePath = $"/uploads/articles/{fileName}";
            }

            await _context.SaveChangesAsync();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _log.LogAsync(userId, "Edit Article", $"Edited article: {article.Title}");

            TempData["Success"] = "Article updated.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Articles/Delete/5 (Admin only)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null) return NotFound();
            return View(article);
        }

        // POST: Articles/Delete
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article != null)
            {
                _context.Articles.Remove(article);
                await _context.SaveChangesAsync();

                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                await _log.LogAsync(userId, "Delete Article", $"Deleted article: {article.Title}");
                TempData["Success"] = "Article deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}