// Controllers/ProductsController.cs
using Microsoft.AspNetCore.Mvc;
using EFCoreDemo.Models;
using EFCoreDemo.Data;
using EFCoreDemo.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EFCoreDemo.Controllers
{
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index(int? categoryId)
        {
            var categories = await _context.Categories.Select(c => new CategoryListVM()
            {
                Id = c.Id,
                Name = c.Name,
                ProductCount = c.Products.Count()
            })
                .AsNoTracking()
                .ToListAsync();

            var productsQuery = _context.Products.AsQueryable();

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(c => c.CategoryId == categoryId.Value);
            }

            var products = await productsQuery.Select(p => new ProductListVM()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Quantity = p.Quantity,
                CategoryName = p.Category.Name
            })
                .AsNoTracking()
                .ToListAsync();

            ViewData["Categories"] = categories;

            ViewData["SelectedCategoryId"] = categoryId;

            return View(products);
        }
        
        // GET: Products/Create
        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories.Select(c => new CategoryListVM()
            {
                Id = c.Id,
                Name = c.Name,
                ProductCount = c.Products.Count()
            })
               .AsNoTracking()
               .ToListAsync();

            ViewData["Categories"] = categories;

            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _context.Categories.Select(c => new CategoryListVM()
                {
                    Id = c.Id,
                    Name = c.Name,
                    ProductCount = c.Products.Count()
                })
               .AsNoTracking()
               .ToListAsync();

                ViewData["Categories"] = categories;
                return View(model);
            }

            var product = new Product()
            {
                Name = model.Name,
                Price = model.Price,
                Quantity = model.Quantity,
                CategoryId = model.CategoryId
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { categoryId = model.CategoryId });
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var categories = await _context.Categories.Select(c => new CategoryListVM()
            {
                Id = c.Id,
                Name = c.Name,
                ProductCount = c.Products.Count()
            })
               .AsNoTracking()
               .ToListAsync();

            ViewData["Categories"] = categories;

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            var vm = new ProductEditVM()
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Quantity = product.Quantity,
                CategoryId = product.CategoryId
            };

            return View(vm);

        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit( ProductEditVM model)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _context.Categories.Select(c => new CategoryListVM()
                {
                    Id = c.Id,
                    Name = c.Name,
                    ProductCount = c.Products.Count()
                })
               .AsNoTracking()
               .ToListAsync();

                ViewData["Categories"] = categories;

                return View(model);
            }

            var product = await _context.Products.FindAsync(model.Id);
            if (product == null) return NotFound();

            product.Name = model.Name;
            product.Price = model.Price;
            product.Quantity = model.Quantity;
            product.CategoryId = model.CategoryId;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { categoryId = model.CategoryId });

        }

        // GET: Products/Details
        public async Task<IActionResult> Details(int id)
        {
            var products = await _context.Products.Include(c => c.Category).FirstOrDefaultAsync(p => p.Id == id);
            if (products == null) return NotFound();

            var vm = new ProductDetailsVM()
            {
                Id = products.Id,
                Name = products.Name,
                Price = products.Price,
                Quantity = products.Quantity,
                CategoryName = products.Category.Name
            };
            return View(vm);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var products = await _context.Products.Include(c => c.Category).FirstOrDefaultAsync(p => p.Id == id);
            if (products == null) return NotFound();

            var vm = new ProductDetailsVM()
            {
                Id = products.Id,
                Name = products.Name,
                Price = products.Price,
                Quantity = products.Quantity,
                CategoryName = products.Category.Name
            };
            return View(vm);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var products = await _context.Products.Include(c => c.Category).FirstOrDefaultAsync(p => p.Id == id);
            if (products == null) return NotFound();

            _context.Products.Remove(products);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}