using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spring2026_Project3_bkstallworth.Data;
using Spring2026_Project3_bkstallworth.Models;
using Spring2026_Project3_bkstallworth.Services;
using Spring2026_Project3_bkstallworth.ViewModels;

namespace Spring2026_Project3_bkstallworth.Controllers
{
    public class ActorsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly AiReviewService _ai;

        public ActorsController(ApplicationDbContext db, AiReviewService ai)
        {
            _db = db;
            _ai = ai;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _db.Actors.OrderBy(a => a.Name).ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var actor = await _db.Actors
                .Include(a => a.ActorMovies).ThenInclude(am => am.Movie)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (actor == null) return NotFound();

            var tweets = await _ai.GetActorTweetsAsync(actor.Name);
            var (label, cls, score) = _ai.Average(tweets);

            return View(new ActorDetailsViewModel
            {
                Actor = actor,
                Movies = actor.ActorMovies.Select(am => am.Movie).ToList(),
                Tweets = tweets,
                AvgLabel = label,
                AvgClass = cls,
                AvgScore = score
            });
        }

        public IActionResult Create() => View();

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name,Gender,Age,ImdbUrl")] Actor actor,
            IFormFile? photoFile)
        {
            if (photoFile is { Length: > 0 })
            {
                using var ms = new MemoryStream();
                await photoFile.CopyToAsync(ms);
                actor.Photo = ms.ToArray();
            }
            ModelState.Remove(nameof(actor.Photo));

            if (!ModelState.IsValid) return View(actor);

            _db.Actors.Add(actor);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var actor = await _db.Actors.FindAsync(id);
            return actor == null ? NotFound() : View(actor);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,Gender,Age,ImdbUrl")] Actor actor,
            IFormFile? photoFile)
        {
            if (id != actor.Id) return NotFound();

            var existing = await _db.Actors.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
            if (existing == null) return NotFound();

            if (photoFile is { Length: > 0 })
            {
                using var ms = new MemoryStream();
                await photoFile.CopyToAsync(ms);
                actor.Photo = ms.ToArray();
            }
            else
            {
                actor.Photo = existing.Photo;
            }

            ModelState.Remove(nameof(actor.Photo));
            if (!ModelState.IsValid) return View(actor);

            _db.Actors.Update(actor);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var actor = await _db.Actors.FirstOrDefaultAsync(a => a.Id == id);
            return actor == null ? NotFound() : View(actor);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var actor = await _db.Actors.FindAsync(id);
            if (actor != null) _db.Actors.Remove(actor);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Photo(int id)
        {
            var actor = await _db.Actors.FindAsync(id);
            if (actor?.Photo == null) return NotFound();
            return File(actor.Photo, "image/jpeg");
        }
    }
}