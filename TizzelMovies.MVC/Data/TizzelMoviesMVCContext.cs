using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TizzelMovies.MVC.Models;

namespace TizzelMovies.MVC.Data
{
    public class TizzelMoviesMVCContext : DbContext
    {
        public TizzelMoviesMVCContext (DbContextOptions<TizzelMoviesMVCContext> options)
            : base(options)
        {
        }

        public DbSet<TizzelMovies.MVC.Models.Movie> Movie { get; set; } = default!;
    }
}
