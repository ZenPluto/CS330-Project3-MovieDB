using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spring2026_Project3_bkstallworth.Data;
using Spring2026_Project3_bkstallworth.Models;
using Spring2026_Project3_bkstallworth.ViewModels;

namespace Spring2026_Project3_bkstallworth.Controllers
{
    public class ActorMoviesController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ActorMoviesController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.ActorMovies
                .Include(am => am.Actor)
                .Include(am => am.Movie)
                .OrderBy(am => am.Actor.Name)
                .ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            return View(new ActorMovieCreateViewModel
            {
                Actors = await _db.Actors.OrderBy(a => a.Name).ToListAsync(),
                Movies = await _db.Movies.OrderBy(m => m.Title).ToListAsync()
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ActorMovieCreateViewModel vm)
        {
            bool exists = await _db.ActorMovies.AnyAsync(am =>
                am.ActorId == vm.SelectedActorId &&
                am.MovieId == vm.SelectedMovieId);

            if (exists)
            {
                vm.ErrorMessage = "That actor-movie relationship already exists.";
                vm.Actors = await _db.Actors.OrderBy(a => a.Name).ToListAsync();
                vm.Movies = await _db.Movies.OrderBy(m => m.Title).ToListAsync();
                return View(vm);
            }

            _db.ActorMovies.Add(new ActorMovie
            {
                ActorId = vm.SelectedActorId,
                MovieId = vm.SelectedMovieId
            });
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var am = await _db.ActorMovies
                .Include(x => x.Actor)
                .Include(x => x.Movie)
                .FirstOrDefaultAsync(x => x.Id == id);
            return am == null ? NotFound() : View(am);
        }

        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var am = await _db.ActorMovies.FindAsync(id);
            if (am != null) _db.ActorMovies.Remove(am);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}