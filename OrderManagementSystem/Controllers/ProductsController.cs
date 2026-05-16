using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUploadThingService _uploadThingService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(ApplicationDbContext context, IUploadThingService uploadThingService, ILogger<ProductsController> logger)
        {
            _context = context;
            _uploadThingService = uploadThingService;
            _logger = logger;
        }

        // GET: Products
        public async Task<IActionResult> Index(int? categoryId, string searchString, bool? isActive)
        {
            var products = _context.Products.Include(p => p.Category).AsQueryable();

            // Filter by category
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value);
            }

            // Filter by search string
            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.Name.Contains(searchString) || 
                                             p.Description.Contains(searchString) ||
                                             p.SKU.Contains(searchString));
            }

            // Filter by active status
            if (isActive.HasValue)
            {
                products = products.Where(p => p.IsActive == isActive.Value);
            }

            ViewBag.Categories = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
            ViewBag.CurrentCategory = categoryId;
            ViewBag.CurrentSearch = searchString;
            ViewBag.CurrentActive = isActive;

            return View(await products.OrderBy(p => p.Name).ToListAsync());
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Products/Create
        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories.Where(c => c.IsActive).ToListAsync();
            
            // Check if there are any categories
            if (!categories.Any())
            {
                TempData["Error"] = "Vous devez d'abord créer au moins une catégorie avant de pouvoir ajouter des produits.";
                return RedirectToAction("Index", "Categories");
            }
            
            ViewData["CategoryId"] = new SelectList(categories, "Id", "Name");
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            // Remove Category navigation property from validation
            ModelState.Remove("Category");
            
            if (ModelState.IsValid)
            {
                // Check if SKU already exists
                if (await _context.Products.AnyAsync(p => p.SKU == product.SKU))
                {
                    ModelState.AddModelError("SKU", "Ce SKU existe déjà.");
                    ViewData["CategoryId"] = new SelectList(await _context.Categories.Where(c => c.IsActive).ToListAsync(), "Id", "Name", product.CategoryId);
                    return View(product);
                }

                // Handle image upload (optional)
                if (imageFile != null && imageFile.Length > 0)
                {
                    try
                    {
                        product.ImageUrl = await _uploadThingService.UploadImageAsync(imageFile, "products");
                    }
                    catch (Exception ex)
                    {
                        // Log the error but don't fail the product creation
                        _logger.LogError(ex, "Error uploading image to UploadThing");
                        
                        // Add a warning message
                        TempData["Warning"] = $"Produit créé mais l'image n'a pas pu être téléchargée: {ex.Message}";
                        
                        // Continue without the image
                        product.ImageUrl = string.Empty;
                    }
                }

                product.CreatedAt = DateTime.UtcNow;
                _context.Add(product);
                await _context.SaveChangesAsync();
                
                if (TempData["Warning"] == null)
                {
                    TempData["Success"] = "Produit créé avec succès!";
                }
                
                return RedirectToAction(nameof(Index));
            }
            
            // Log validation errors for debugging
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
            foreach (var error in errors)
            {
                Console.WriteLine($"Validation Error: {error}");
            }
            
            ViewData["CategoryId"] = new SelectList(await _context.Categories.Where(c => c.IsActive).ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(await _context.Categories.Where(c => c.IsActive).ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.Id)
            {
                return NotFound();
            }

            // Remove Category navigation property from validation
            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                try
                {
                    // Check if SKU already exists for other products
                    if (await _context.Products.AnyAsync(p => p.SKU == product.SKU && p.Id != product.Id))
                    {
                        ModelState.AddModelError("SKU", "Ce SKU existe déjà.");
                        ViewData["CategoryId"] = new SelectList(await _context.Categories.Where(c => c.IsActive).ToListAsync(), "Id", "Name", product.CategoryId);
                        return View(product);
                    }

                    // Handle image upload
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        try
                        {
                            // Delete old image if exists
                            if (!string.IsNullOrEmpty(product.ImageUrl))
                            {
                                await _uploadThingService.DeleteImageAsync(product.ImageUrl);
                            }
                            
                            product.ImageUrl = await _uploadThingService.UploadImageAsync(imageFile, "products");
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", $"Erreur lors du téléchargement de l'image: {ex.Message}");
                            ViewData["CategoryId"] = new SelectList(await _context.Categories.Where(c => c.IsActive).ToListAsync(), "Id", "Name", product.CategoryId);
                            return View(product);
                        }
                    }

                    product.UpdatedAt = DateTime.UtcNow;
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Produit modifié avec succès!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(await _context.Categories.Where(c => c.IsActive).ToListAsync(), "Id", "Name", product.CategoryId);
            return View(product);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Produit supprimé avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.Id == id);
        }
    }
}