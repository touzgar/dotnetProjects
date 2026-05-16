using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index(int page = 1, bool fromDashboard = false)
    {
        var stats = new
        {
            TotalCommandes = _context.Commandes.Count(),
            TotalClients = _context.Clients.Count(),
            TotalTransporteurs = _context.Transporteurs.Count(),
            CommandesEnAttente = _context.Commandes.Count(c => c.Statut == StatutCommande.EnAttente)
        };
        
        ViewBag.Stats = stats;
        
        // Pagination settings
        int pageSize = 4; // Max 4 products per page
        int totalProducts = await _context.Products
            .Where(p => p.IsActive)
            .CountAsync();
        
        int totalPages = (int)Math.Ceiling(totalProducts / (double)pageSize);
        
        // Ensure page is within valid range
        if (page < 1) page = 1;
        if (page > totalPages && totalPages > 0) page = totalPages;
        
        // Get products for current page - FULLY DYNAMIC from database
        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.IsFeatured)
            .ThenByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        ViewBag.FeaturedProducts = products;
        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.HasPreviousPage = page > 1;
        ViewBag.HasNextPage = page < totalPages;
        
        // If user is authenticated and NOT coming from dashboard, redirect to dashboard
        // If coming from dashboard (fromDashboard=true), show landing page
        if (User.Identity!.IsAuthenticated && !fromDashboard)
        {
            // First time visiting - redirect to appropriate dashboard
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction("Dashboard", "Admin");
            }
            else if (User.IsInRole("Client"))
            {
                return RedirectToAction("Dashboard", "Client");
            }
        }
        
        // Show landing page for guests or authenticated users coming from dashboard
        ViewData["Title"] = "ShopFlow - Votre Solution E-commerce";
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // Test endpoint to check products
    public async Task<IActionResult> TestProducts()
    {
        var allProducts = await _context.Products.ToListAsync();
        var activeProducts = await _context.Products.Where(p => p.IsActive).ToListAsync();
        
        var result = new
        {
            TotalProducts = allProducts.Count,
            ActiveProducts = activeProducts.Count,
            Products = allProducts.Select(p => new
            {
                p.Id,
                p.Name,
                p.SKU,
                p.Price,
                p.Stock,
                p.IsActive,
                p.CategoryId
            }).ToList()
        };
        
        return Json(result);
    }
}
