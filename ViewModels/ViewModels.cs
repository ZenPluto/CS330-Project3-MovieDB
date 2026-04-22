using Spring2026_Project3_bkstallworth.Models;

namespace Spring2026_Project3_bkstallworth.ViewModels
{
    public class SentimentItem
    {
        public string Text { get; set; } = string.Empty;
        public string Sentiment { get; set; } = string.Empty;
        public double Score { get; set; }
    }

    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = null!;
        public List<Actor> Actors { get; set; } = new();
        public List<SentimentItem> Reviews { get; set; } = new();
        public string AvgLabel { get; set; } = "Neutral";
        public string AvgClass { get; set; } = "neutral";
        public double AvgScore { get; set; }
    }

    public class ActorDetailsViewModel
    {
        public Actor Actor { get; set; } = null!;
        public List<Movie> Movies { get; set; } = new();
        public List<SentimentItem> Tweets { get; set; } = new();
        public string AvgLabel { get; set; } = "Neutral";
        public string AvgClass { get; set; } = "neutral";
        public double AvgScore { get; set; }
    }

    public class ActorMovieCreateViewModel
    {
        public int SelectedActorId { get; set; }
        public int SelectedMovieId { get; set; }
        public List<Actor> Actors { get; set; } = new();
        public List<Movie> Movies { get; set; } = new();
        public string? ErrorMessage { get; set; }
    }
}