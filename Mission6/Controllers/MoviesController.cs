using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Mission6.Data;
using Mission6.Models;

namespace Mission6.Controllers
{
    public class MoviesController : Controller
    {
        private readonly RenamedContext _context;

        public MoviesController(RenamedContext context)
        {
            _context = context;
        }

        // Static list for the required ratings dropdown
        private static readonly IEnumerable<SelectListItem> RatingOptions = new[]
        {
            new SelectListItem("G", "G"),
            new SelectListItem("PG", "PG"),
            new SelectListItem("PG-13", "PG-13"),
            new SelectListItem("R", "R"),
        };

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Ratings = RatingOptions;
            return View(new Movie());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Movie movie)
        {
            // Server-side validation: required fields, regex for Rating, max-length on Notes, etc.
            if (!ModelState.IsValid)
            {
                // Refill dropdown when returning the view with errors
                ViewBag.Ratings = RatingOptions;
                return View(movie);
            }

            _context.Movies.Add(movie);
            _context.SaveChanges();

            TempData["Success"] = "Movie added!";
            return RedirectToAction(nameof(Create));
        }
    }
}
