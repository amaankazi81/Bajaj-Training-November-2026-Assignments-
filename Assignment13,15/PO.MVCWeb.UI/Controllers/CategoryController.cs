using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Entities;

namespace PO.MVCWeb.UI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly CategoryService _categoryService;

        public CategoryController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(int? id)
        {
            List<Category> categories;

            if (!ModelState.IsValid)
            {
                ViewData["ErrorMessage"] = "Please enter a valid category ID.";
                categories = new List<Category>();
            }
            else if (id.HasValue)
            {
                var category = await _categoryService.GetCategoryDetailsAsync(id.Value);
                categories = category is null
                    ? new List<Category>()
                    : new List<Category> { category };

                if (category is null)
                {
                    ViewData["ErrorMessage"] = $"No category found with ID {id.Value}.";
                }
            }
            else
            {
                categories = await _categoryService.GetAllCategoryAsync();
                if (categories.Count == 0)
                {
                    ViewData["ErrorMessage"] = "No Category found.";
                }
            }

            return View(categories);
        }
    }
}
