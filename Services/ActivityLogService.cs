using MovieSphere.Data;
using MovieSphere.Models;

namespace MovieSphere.Services
{
    public class ActivityLogService
    {
        private readonly ApplicationDbContext _context;
        public ActivityLogService(ApplicationDbContext context) => _context = context;

        public async Task LogAsync(int userId, string action, string? description = null)
        {
            _context.ActivityLogs.Add(new ActivityLog
            {
                UserId = userId,
                Action = action,
                Description = description,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
        }
    }
}