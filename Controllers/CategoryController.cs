using Microsoft.AspNetCore.Mvc;
using Movie_Project.DataAccess;
using Movie_Project.Models;
using Movie_Project.Repositories;
using System.Threading.Tasks;

namespace Movie_Project.Controllers
{
    public class CategoryController : Controller
    {
        private  Repository<Category> _categoryRepository = new();


        public async Task<IActionResult> Index(CancellationToken cancellationToken)
        {
            var categories = await _categoryRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);
            return View(categories);
        }

      
        [HttpGet]
        public IActionResult New()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> New(Category category, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return View(category);

            await _categoryRepository.createAsync(category, cancellationToken);
            _categoryRepository.commit();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetOne(c => c.Id == id, cancellationToken: cancellationToken);
            if (category == null)
                return NotFound();

            return View(category);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (!ModelState.IsValid)
                return View(category);

            _categoryRepository.update(category);
            _categoryRepository.commit();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var category = await _categoryRepository.GetOne(c => c.Id == id, cancellationToken: cancellationToken);
            if (category == null)
                return NotFound();

            _categoryRepository.delete(category);
            _categoryRepository.commit();

            return RedirectToAction(nameof(Index));
        }
    }
}
