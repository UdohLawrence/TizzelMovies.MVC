using Microsoft.EntityFrameworkCore;
using TizzelMovies.MVC.Data;

namespace TizzelMovies.MVC.Models
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new TizzelMoviesMVCContext(
                serviceProvider.GetRequiredService <DbContextOptions<TizzelMoviesMVCContext>>()))
            {
                if (context.Movie.Any())
                {
                    return;
                }
                context.Movie.AddRange(
                    new Movie
                    {
                        Title="Prince of Persia: Sands of Time",
                        ReleaseDate = DateTime.Parse("2011-3-25"),
                        Genre="Action",
                        Price=1.25m,
                        Rating = "PG"
                    },
                    new Movie
                    {
                        Title = "When Harry met Sally",
                        ReleaseDate = DateTime.Parse("1989-2-12"),
                        Genre = "Romantic Comedy",
                        Price = 7.99m,
                        Rating = "13"
                    },
                    new Movie
                    {
                        Title = "Ghostbusters",
                        ReleaseDate = DateTime.Parse("1984-3-13"),
                        Genre = "Comedy",
                        Price = 1.25m,
                        Rating = "G"
                    },
                    new Movie
                    {
                        Title = "Ghostbusters 2",
                        ReleaseDate = DateTime.Parse("1986-3-27"),
                        Genre = "Comedy",
                        Price = 1.25m,
                        Rating = "G"
                    },
                    new Movie
                    {
                        Title = "Rio Bravo",
                        ReleaseDate = DateTime.Parse("1959-4-15"),
                        Genre = "Western",
                        Price = 3.99m,
                        Rating = "M"
                    }
                );
                context.SaveChanges();
            }
        }
    }
}
