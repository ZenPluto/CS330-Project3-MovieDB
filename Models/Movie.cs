using System.ComponentModel.DataAnnotations;

namespace Spring2026_Project3_bkstallworth.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Url]
        [Display(Name = "IMDB URL")]
        public string ImdbUrl { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Genre { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Year of Release")]
        [Range(1888, 2100)]
        public int Year { get; set; }

        [Display(Name = "Poster")]
        public byte[]? Poster { get; set; }

        public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
    }
}