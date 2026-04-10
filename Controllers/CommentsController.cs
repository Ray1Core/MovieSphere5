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
    public class CommentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ActivityLogService _log;

        public CommentsController(ApplicationDbContext context, ActivityLogService log)
        {
            _context = context;
            _log = log;
        }

        // POST: Comments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int movieId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                TempData["Error"] = "Comment cannot be empty.";
                return RedirectToAction("Details", "Movies", new { id = movieId });
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var comment = new Comment
            {
                MovieId = movieId,
                UserId = userId,
                Content = content.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            await _log.LogAsync(userId, "Add Comment", $"Added comment on movie ID {movieId}");
            TempData["Success"] = "Comment added successfully.";
            return RedirectToAction("Details", "Movies", new { id = movieId });
        }

        // POST: Comments/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var comment = await _context.Comments
                .Include(c => c.Movie)
                .FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null)
                return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && comment.UserId != userId)
                return Forbid();

            var movieId = comment.MovieId;
            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();

            await _log.LogAsync(userId, "Delete Comment", $"Deleted comment ID {id}");
            TempData["Success"] = "Comment removed.";
            return RedirectToAction("Details", "Movies", new { id = movieId });
        }
    }
}