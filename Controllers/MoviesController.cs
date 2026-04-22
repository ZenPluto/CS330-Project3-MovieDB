using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spring2026_Project3_bkstallworth.Data;
using Spring2026_Project3_bkstallworth.Models;
using Spring2026_Project3_bkstallworth.Services;
using Spring2026_Project3_bkstallworth.ViewModels;

namespace Spring2026_Project3_bkstallworth.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly AiReviewService _ai;

        public MoviesController(ApplicationDbContext db, AiReviewService ai)
        {
            _db = db;
            _ai = ai;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _db.Movies.OrderBy(m => m.Title).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies
                .Include(m => m.ActorMovies).ThenInclude(am => am.Actor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();

            var reviews = await _ai.GetMovieReviewsAsync(movie.Title, movie.Genre, movie.Year);
            var (label, cls, score) = _ai.Average(reviews);

            return View(new MovieDetailsViewModel
            {
                Movie = movie,
                Actors = movie.ActorMovies.Select(am => am.Actor).ToList(),
                Reviews = reviews,
                AvgLabel = label,
                AvgClass = cls,
                AvgScore = score
            });
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,ImdbUrl,Genre,Year")] Movie movie,
            IFormFile? posterFile)
        {
            if (posterFile is { Length: > 0 })
            {
                using var ms = new MemoryStream();
                await posterFile.CopyToAsync(ms);
                movie.Poster = ms.ToArray();
            }
            ModelState.Remove(nameof(movie.Poster));

            if (!ModelState.IsValid) return View(movie);

            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _db.Movies.FindAsync(id);
            return movie == null ? NotFound() : View(movie);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Title,ImdbUrl,Genre,Year")] Movie movie,
            IFormFile? posterFile)
        {
            if (id != movie.Id) return NotFound();

            var existing = await _db.Movies.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (existing == null) return NotFound();

            if (posterFile is { Length: > 0 })
            {
                using var ms = new MemoryStream();
                await posterFile.CopyToAsync(ms);
                movie.Poster = ms.ToArray();
            }
            else
            {
                movie.Poster = existing.Poster;
            }

            ModelState.Remove(nameof(movie.Poster));
            if (!ModelState.IsValid) return View(movie);

            _db.Movies.Update(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var movie = await _db.Movies.FirstOrDefaultAsync(m => m.Id == id);
            return movie == null ? NotFound() : View(movie);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie != null) _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Poster(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie?.Poster == null) return NotFound();
            return File(movie.Poster, "image/jpeg");
        }
    }
}
