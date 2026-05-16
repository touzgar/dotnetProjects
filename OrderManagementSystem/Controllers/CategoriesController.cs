using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUploadThingService _uploadThingService;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(ApplicationDbContext context, IUploadThingService uploadThingService, ILogger<CategoriesController> logger)
        {
            _context = context;
            _uploadThingService = uploadThingService;
            _logger = logger;
        }

        // GET: Categories
        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Include(c => c.Products)
                .OrderBy(c => c.Name)
                .ToListAsync();
            return View(categories);
        }

        // GET: Categories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // GET: Categories/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category, IFormFile? imageFile)
        {
            // Remove Products navigation property from validation
            ModelState.Remove("Products");
            
            if (ModelState.IsValid)
            {
                // Handle image upload (optional)
                if (imageFile != null && imageFile.Length > 0)
                {
                    try
                    {
                        category.ImageUrl = await _uploadThingService.UploadImageAsync(imageFile, "categories");
                    }
                    catch (Exception ex)
                    {
                        // Log the error but don't fail the category creation
                        _logger.LogError(ex, "Error uploading image to UploadThing");
                        
                        // Add a warning message instead of an error
                        TempData["Warning"] = $"Catégorie créée mais l'image n'a pas pu être téléchargée: {ex.Message}";
                        
                        // Continue without the image
                        category.ImageUrl = string.Empty;
                    }
                }

                category.CreatedAt = DateTime.UtcNow;
                _context.Add(category);
                await _context.SaveChangesAsync();
                
                if (TempData["Warning"] == null)
                {
                    TempData["Success"] = "Catégorie créée avec succès!";
                }
                
                return RedirectToAction(nameof(Index));
            }
            return View(category);
        }

        // GET: Categories/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category, IFormFile? imageFile)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            // Remove Products navigation property from validation
            ModelState.Remove("Products");

            if (ModelState.IsValid)
            {
                try
                {
                    // Handle image upload
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        try
                        {
                            // Delete old image if exists
                            if (!string.IsNullOrEmpty(category.ImageUrl))
                            {
                                await _uploadThingService.DeleteImageAsync(category.ImageUrl);
                            }
                            
                            category.ImageUrl = await _uploadThingService.UploadImageAsync(imageFile, "categories");
                        }
                        catch (Exception ex)
                        {
                            ModelState.AddModelError("", $"Erreur lors du téléchargement de l'image: {ex.Message}");
                            return View(category);
                        }
                    }

                    _context.Update(category);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Catégorie modifiée avec succès!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoryExists(category.Id))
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
            return View(category);
        }

        // GET: Categories/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (category == null)
            {
                return NotFound();
            }

            return View(category);
        }

        // POST: Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);
            
            if (category != null)
            {
                if (category.Products.Any())
                {
                    TempData["Error"] = "Impossible de supprimer cette catégorie car elle contient des produits.";
                    return RedirectToAction(nameof(Index));
                }
                
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Catégorie supprimée avec succès!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.Id == id);
        }
    }
}