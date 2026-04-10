using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieSphere.Models;

namespace MovieSphere.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());

            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

            await context.Database.MigrateAsync();

            // Create roles
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole<int>(role));
            }

            // Create admin user (with profile image)
            var adminEmail = "admin@moviesphere.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "MovieSphere Admin",
                    CreatedAt = DateTime.UtcNow,
                    ProfileImagePath = "/uploads/profiles/profilemalepic2.jpg"
                };
                var result = await userManager.CreateAsync(admin, "Admin123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Create demo user
            var userEmail = "user@moviesphere.com";
            if (await userManager.FindByEmailAsync(userEmail) == null)
            {
                var user = new ApplicationUser
                {
                    UserName = userEmail,
                    Email = userEmail,
                    FullName = "Demo User",
                    CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(user, "User123!");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(user, "User");
            }

            // Add sample genres if empty
            if (!context.Genres.Any())
            {
                context.Genres.AddRange(
                    new Genre { Name = "Action" },
                    new Genre { Name = "Drama" },
                    new Genre { Name = "Comedy" },
                    new Genre { Name = "Horror" },
                    new Genre { Name = "Sci-Fi" },
                    new Genre { Name = "Adventure" }
                );
                await context.SaveChangesAsync();
            }

            // ========================
            // 5 SAMPLE MOVIES (with image paths)
            // ========================
            if (!context.Movies.Any())
            {
                context.Movies.AddRange(
                    new Movie
                    {
                        Title = "Inception",
                        Director = "Christopher Nolan",
                        ReleaseDate = new DateTime(2010, 7, 16),
                        Country = "USA",
                        DurationMinutes = 148,
                        Genre = "Sci-Fi",
                        Rating = 8.8,
                        Description = "A thief who steals corporate secrets through dream-sharing technology.",
                        IsPublished = true,
                        ImagePath = "/uploads/movies/inception_intro.jpg"
                    },
                    new Movie
                    {
                        Title = "The Dark Knight",
                        Director = "Christopher Nolan",
                        ReleaseDate = new DateTime(2008, 7, 18),
                        Country = "USA",
                        DurationMinutes = 152,
                        Genre = "Action",
                        Rating = 9.0,
                        Description = "Batman faces the Joker, a criminal mastermind.",
                        IsPublished = true,
                        ImagePath = "/uploads/movies/dark_knight_intro.jpg"
                    },
                    new Movie
                    {
                        Title = "Interstellar",
                        Director = "Christopher Nolan",
                        ReleaseDate = new DateTime(2014, 11, 7),
                        Country = "USA",
                        DurationMinutes = 169,
                        Genre = "Sci-Fi",
                        Rating = 8.6,
                        Description = "A team of explorers travel through a wormhole in space.",
                        IsPublished = true,
                        ImagePath = "/uploads/movies/interstellar.jpg"
                    },
                    new Movie
                    {
                        Title = "The Matrix",
                        Director = "Lana Wachowski",
                        ReleaseDate = new DateTime(1999, 3, 31),
                        Country = "USA",
                        DurationMinutes = 136,
                        Genre = "Action",
                        Rating = 8.7,
                        Description = "A computer hacker learns the true nature of reality.",
                        IsPublished = true,
                        ImagePath = "/uploads/movies/the_matrix.jpg"
                    },
                    new Movie
                    {
                        Title = "Gladiator",
                        Director = "Ridley Scott",
                        ReleaseDate = new DateTime(2000, 5, 5),
                        Country = "USA",
                        DurationMinutes = 155,
                        Genre = "Action",
                        Rating = 8.5,
                        Description = "A betrayed Roman general seeks revenge.",
                        IsPublished = true,
                        ImagePath = "/uploads/movies/gladiator.jpg"
                    }
                );
                await context.SaveChangesAsync();
            }

            // ========================
            // 5 SAMPLE ARTICLES
            // ========================
            if (!context.Articles.Any())
            {
                context.Articles.AddRange(
                    new Article
                    {
                        Title = "Welcome to MovieSphere",
                        Content = "Your ultimate movie database with reviews, favorites, and community comments.",
                        ArticleType = "News",
                        Author = "MovieSphere Team",
                        IsPublished = true,
                        ImagePath = "/uploads/articles/welcome.jpg"
                    },
                    new Article
                    {
                        Title = "The Impact of Christopher Nolan",
                        Content = "From Memento to Oppenheimer, Nolan redefined modern cinema.",
                        ArticleType = "Review",
                        Author = "MovieSphere Team",
                        IsPublished = true,
                        ImagePath = "/uploads/articles/nolan_impact.jpg"
                    },
                    new Article
                    {
                        Title = "Top 5 Sci-Fi Classics",
                        Content = "Exploring the best science fiction movies of all time.",
                        ArticleType = "List",
                        Author = "MovieSphere Team",
                        IsPublished = true,
                        ImagePath = "/uploads/articles/scifi_classics.jpg"
                    },
                    new Article
                    {
                        Title = "Why Action Heroes Matter",
                        Content = "A look at the evolution of the action genre.",
                        ArticleType = "Analysis",
                        Author = "MovieSphere Team",
                        IsPublished = true,
                        ImagePath = "/uploads/articles/action_heroes.jpg"
                    },
                    new Article
                    {
                        Title = "Director Spotlight: Ridley Scott",
                        Content = "The visionary behind Alien, Blade Runner, and Gladiator.",
                        ArticleType = "Interview",
                        Author = "MovieSphere Team",
                        IsPublished = true,
                        ImagePath = "/uploads/articles/director_spotlight.jpg"
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}