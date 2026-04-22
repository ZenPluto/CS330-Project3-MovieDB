using System.ComponentModel.DataAnnotations;

namespace Spring2026_Project3_bkstallworth.Models
{
    public class Actor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [Range(0, 120)]
        public int Age { get; set; }

        [Required]
        [Url]
        [Display(Name = "IMDB URL")]
        public string ImdbUrl { get; set; } = string.Empty;

        [Display(Name = "Photo")]
        public byte[]? Photo { get; set; }

        public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
    }
}
