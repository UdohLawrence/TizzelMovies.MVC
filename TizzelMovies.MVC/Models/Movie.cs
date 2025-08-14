using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TizzelMovies.MVC.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [StringLength(60, MinimumLength = 3, ErrorMessage = "Title must be within 3 and 60 characters.")]
        [Required]
        public string? Title { get; set; }

        [Display(Name = "Release Date")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        [RegularExpression(@"^[A-Z]+[a-zA-z\s]*$", ErrorMessage ="The first letter must be Uppercase, and only letters are allowed.")]
        [StringLength(30)]
        [Required]
        public string? Genre { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        [Range(1,100, ErrorMessage = "Price of the movie can not be less than 1, or more than 100.")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [RegularExpression(@"^[A-Z]+[a-zA-z0-9""'\s-]*$", ErrorMessage = "The first letter must be Uppercase. Subsequent letters can be alphabets, numbers, or special characters.")]
        [StringLength(5)]
        [Required]
        public string? Rating { get; set; }
    }
}
