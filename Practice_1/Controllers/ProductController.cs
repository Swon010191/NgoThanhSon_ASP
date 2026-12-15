using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Practice_1.Data;
using Practice_1.Models;

namespace Practice_1.Controllers
{
    public class ProductController : Controller
    {
        // GET: ProductController
        public ActionResult Index(int? categoryId, string? searchString)
        {
            var product = from p in Seeddata.Products
                          join c in Seeddata.Categories on p.CategoryID equals c.ID
                          where (!categoryId.HasValue || p.CategoryID == categoryId.Value)
                              && (string.IsNullOrWhiteSpace(searchString)
                                  || (p.Name != null && p.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                                  || (p.Description != null && p.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase)))
                          select new ProductViewModel
                          {
                              ID = p.ID,
                              Name = p.Name,
                              Price = p.Price,
                              Description = p.Description,
                              CategoryID = p.CategoryID,
                              CategoryName = c.Name
                          };

            ViewData["CategoryId"] = categoryId;
            ViewData["SearchString"] = searchString;
            return View();
        }

        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var product = Seeddata.Products.FirstOrDefault(p => p.ID == id);
            var category = Seeddata.Categories.FirstOrDefault(c => c.ID == product?.CategoryID);

            var productViewModel = new ProductViewModel
            {
                ID = product?.ID ?? 0,
                Name = product?.Name,
                Price = product?.Price ?? 0,
                Description = product?.Description,
                CategoryID = product?.CategoryID ?? 0,
                CategoryName = category?.Name
            };
            return View(productViewModel);
        }
        private void SetCategoryOptions(int? selectedCategoryId = null)
        {
            ViewBag.CategoryID = new SelectList(
                SeedData.Categories,
                nameof(Category.ID),
                nameof(Category.Name),
                selectedCategoryId);
        }
        // GET: ProductController/Create
        public ActionResult Create()
        {
            SetCategoryOptions();
            return View(new ProductViewModel());
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([FromForm] ProductViewModel productViewModel)
        {
            int maxId = SeedData.Products.Max(c => c.ID);

            if (ModelState.IsValid)
            {
                SeedData.Products.Add(new Product
                {
                    ID = maxId + 1,
                    Name = productViewModel.Name,
                    Price = productViewModel.Price,
                    Description = productViewModel.Description,
                    CategoryID = productViewModel.CategoryID
                });
                return RedirectToAction(nameof(Index));
            }

            SetCategoryOptions(productViewModel.CategoryID);
            return View(productViewModel);
        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var product = SeedData.Products.FirstOrDefault(p => p.ID == id);
            if (product == null)
            {
                return NotFound();
            }
            SetCategoryOptions(product.CategoryID);
            return View(new ProductViewModel
            {
                ID = product.ID,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description,
                CategoryID = product.CategoryID,
                CategoryName = SeedData.Categories
                    .FirstOrDefault(c => c.ID == product.CategoryID)?.Name
            });
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ProductController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
