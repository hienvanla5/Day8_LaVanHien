using Microsoft.AspNetCore.Mvc;
using ProductCategoryMVC.Data;
using ProductCategoryMVC.Models;

namespace ProductCategoryMVC.Controllers
{
    public class CategoryController : Controller
    {
        // GET: CategoryController
        public IActionResult Index()
        {
            return View(SeedData.Categories);
        }

        // GET: CategoryController/Details/5
        public IActionResult Details(int id)
        {
            var category = SeedData.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: CategoryController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CategoryController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("CategoryName")] Category category)
        {
            if (!ModelState.IsValid)
            {
                return View(category);
            }

            category.CategoryId = SeedData.Categories.Count == 0
                ? 1
                : SeedData.Categories.Max(c => c.CategoryId) + 1;

            SeedData.Categories.Add(category);
            return RedirectToAction(nameof(Index));
        }

        // GET: CategoryController/Edit/5
        public IActionResult Edit(int id)
        {
            var category = SeedData.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: CategoryController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("CategoryId,CategoryName")] Category category)
        {
            if (id != category.CategoryId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(category);
            }

            var existing = SeedData.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (existing is null)
            {
                return NotFound();
            }

            existing.CategoryName = category.CategoryName;
            return RedirectToAction(nameof(Index));
        }

        // GET: CategoryController/Delete/5
        public IActionResult Delete(int id)
        {
            var category = SeedData.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: CategoryController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var category = SeedData.Categories.FirstOrDefault(c => c.CategoryId == id);
            if (category is not null)
            {
                SeedData.Products.RemoveAll(p => p.CategoryId == id);
                SeedData.Categories.Remove(category);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
