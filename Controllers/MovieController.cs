using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Movie_Project.Models;
using Movie_Project.Repositories;

namespace Movie_Project.Controllers
{
    public class MovieController : Controller
    {
        private  Repository<Movie> _movieRepo = new();
        private  Repository<Category> _categoryRepo = new();
        private  Repository<Cinema> _cinemaRepo = new();

        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var movies = await _movieRepo.GetAsync(tracked: false, cancellationToken: cancellationToken);
            var categories = await _categoryRepo.GetAsync(tracked: false, cancellationToken: cancellationToken);
            var cinemas = await _cinemaRepo.GetAsync(tracked: false, cancellationToken: cancellationToken);

            foreach (var movie in movies)
            {
                movie.Category = categories.FirstOrDefault(c => c.Id == movie.CategoryId);
                movie.Cinema = cinemas.FirstOrDefault(c => c.Id == movie.CinemaId);
            }

            return View(movies);
        }

        [HttpGet]
        public async Task<IActionResult> New(CancellationToken cancellationToken)
        {
            ViewBag.Categories = await _categoryRepo.GetAsync(tracked: false, cancellationToken: cancellationToken);
            ViewBag.Cinemas = await _cinemaRepo.GetAsync(tracked: false, cancellationToken: cancellationToken);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> New(Movie movie, IFormFile img, CancellationToken cancellationToken)
        {
            if (img != null && img.Length > 0)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "TaskImages");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var imgName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                var imgPath = Path.Combine(folderPath, imgName);

                using (var stream = new FileStream(imgPath, FileMode.Create))
                {
                    await img.CopyToAsync(stream);
                }

                movie.MainImage = imgName;
            }

            await _movieRepo.createAsync(movie, cancellationToken);
            _movieRepo.commit();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var movie = await _movieRepo.GetOne(m => m.Id == id, tracked: true, cancellationToken: cancellationToken);
            if (movie == null)
                return NotFound();

            ViewBag.Categories = await _categoryRepo.GetAsync(tracked: false, cancellationToken: cancellationToken);
            ViewBag.Cinemas = await _cinemaRepo.GetAsync(tracked: false, cancellationToken: cancellationToken);
            return View(movie);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Movie movie, IFormFile img, CancellationToken cancellationToken)
        {
            var existing = await _movieRepo.GetOne(m => m.Id == movie.Id, tracked: false, cancellationToken: cancellationToken);
            if (existing == null)
                return NotFound();

            if (img != null && img.Length > 0)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "TaskImages");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var imgName = Guid.NewGuid() + Path.GetExtension(img.FileName);
                var imgPath = Path.Combine(folderPath, imgName);

                using (var stream = new FileStream(imgPath, FileMode.Create))
                {
                    await img.CopyToAsync(stream);
                }

                movie.MainImage = imgName;
            }
            else
            {
                movie.MainImage = existing.MainImage;
            }

            _movieRepo.update(movie);
            _movieRepo.commit();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var movie = await _movieRepo.GetOne(m => m.Id == id, cancellationToken: cancellationToken);
            if (movie == null)
                return NotFound();

            _movieRepo.delete(movie);
            _movieRepo.commit();

            return RedirectToAction(nameof(Index));
        }
    }
}