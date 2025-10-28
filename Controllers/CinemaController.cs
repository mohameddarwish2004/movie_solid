using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie_Project.DataAccess;
using Movie_Project.Models;
using Movie_Project.Repositories;

namespace Movie_Project.Controllers
{
    public class CinemaController : Controller
    {
        private Repository<Cinema> _cinemaRepository = new();

       public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var cinemas = await _cinemaRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
            return View(cinemas);
        }
        [HttpGet]
        public IActionResult New()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> New(Cinema cinema, IFormFile? img, CancellationToken cancellationToken)
        {
           

            if (img is not null && img.Length > 0)
            {
                var imgName = $"{Guid.NewGuid()}{Path.GetExtension(img.FileName)}";
                var imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "TaskImages", imgName);

                using var stream = System.IO.File.Create(imgPath);
                await img.CopyToAsync(stream, cancellationToken);

                cinema.MainImage = imgName;
            }

            await _cinemaRepository.createAsync(cinema, cancellationToken);
            _cinemaRepository.commit();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var cinema = await _cinemaRepository.GetOne(c => c.Id == id, cancellationToken: cancellationToken);
            if (cinema == null)
                return NotFound();

            return View(cinema);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Cinema cinema, IFormFile? img, CancellationToken cancellationToken)
        {
           

            var cinemaInDb = await _cinemaRepository.GetOne(c => c.Id == cinema.Id, tracked: false, cancellationToken: cancellationToken);
            if (cinemaInDb == null)
                return NotFound();

            if (img is not null && img.Length > 0)
            {
                var imgName = $"{Guid.NewGuid()}{Path.GetExtension(img.FileName)}";
                var imgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "assets", "TaskImages", imgName);

                using var stream = System.IO.File.Create(imgPath);
                await img.CopyToAsync(stream, cancellationToken);

                cinema.MainImage = imgName;
            }
            else
            {
                cinema.MainImage = cinemaInDb.MainImage;
            }

            _cinemaRepository.update(cinema);
            _cinemaRepository.commit();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var cinema = await _cinemaRepository.GetOne(c => c.Id == id, cancellationToken: cancellationToken);
            if (cinema == null)
                return NotFound();

            _cinemaRepository.delete(cinema);
            _cinemaRepository.commit();

            return RedirectToAction(nameof(Index));
        }
    }
}
