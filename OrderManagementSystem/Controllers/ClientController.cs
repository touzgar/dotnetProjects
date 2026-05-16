using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Controllers
{
    [Authorize(Roles = "Client")]
    public class ClientController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ClientController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            
            // Ensure user name is set properly
            ViewBag.UserName = user.FullName ?? user.Email ?? "Utilisateur";
            
            return View();
        }

        public async Task<IActionResult> Orders()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }
            
            try
            {
                var commandes = await _context.Commandes
                    .Include(c => c.Client)
                    .Include(c => c.LignesCommande)
                        .ThenInclude(lc => lc.Product)
                    .Include(c => c.Livraisons)
                        .ThenInclude(l => l.Transporteur)
                    .Include(c => c.Paiements)
                    .Where(c => c.UserId == user.Id)
                    .OrderByDescending(c => c.Date)
                    .ToListAsync();
                    
                return View(commandes);
            }
            catch (Exception ex)
            {
                // Log the error and return empty list
                ViewBag.Error = "Erreur lors du chargement des commandes.";
                return View(new List<Commande>());
            }
        }

        // API endpoint for client dashboard stats
        [HttpGet]
        public async Task<IActionResult> GetClientStats()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { myOrders = 0, pendingOrders = 0, deliveredOrders = 0, totalSpent = 0 });
            }

            try
            {
                var stats = new
                {
                    myOrders = await _context.Commandes.CountAsync(c => c.UserId == user.Id),
                    pendingOrders = await _context.Commandes
                        .CountAsync(c => c.UserId == user.Id && 
                                   (c.Statut == StatutCommande.EnAttente || 
                                    c.Statut == StatutCommande.Confirmee || 
                                    c.Statut == StatutCommande.EnPreparation)),
                    deliveredOrders = await _context.Commandes
                        .CountAsync(c => c.UserId == user.Id && c.Statut == StatutCommande.Livree),
                    totalSpent = await _context.Commandes
                        .Where(c => c.UserId == user.Id)
                        .SumAsync(c => (decimal?)c.MontantTotal) ?? 0
                };
                
                return Json(stats);
            }
            catch (Exception)
            {
                return Json(new { myOrders = 0, pendingOrders = 0, deliveredOrders = 0, totalSpent = 0 });
            }
        }

        // Create sample order for testing
        [HttpPost]
        public async Task<IActionResult> CreateSampleOrder()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { success = false, message = "Utilisateur non trouvé" });
            }

            try
            {
                // Check if user already has orders
                var existingOrders = await _context.Commandes.CountAsync(c => c.UserId == user.Id);
                if (existingOrders > 0)
                {
                    return Json(new { success = false, message = "Vous avez déjà des commandes" });
                }

                // Create a client record if it doesn't exist
                var client = await _context.Clients.FirstOrDefaultAsync(c => c.Email == user.Email);
                if (client == null)
                {
                    client = new Client
                    {
                        Nom = user.FullName,
                        Email = user.Email!,
                        Adresse = user.Address ?? "Adresse non spécifiée"
                    };
                    _context.Clients.Add(client);
                    await _context.SaveChangesAsync();
                }

                // Get some products for the sample order
                var products = await _context.Products.Where(p => p.IsActive).Take(2).ToListAsync();
                if (!products.Any())
                {
                    return Json(new { success = false, message = "Aucun produit disponible pour créer une commande" });
                }

                // Create sample order
                var commande = new Commande
                {
                    ClientId = client.Id,
                    UserId = user.Id,
                    Date = DateTime.UtcNow,
                    Statut = StatutCommande.EnAttente,
                    MontantTotal = 0
                };

                _context.Commandes.Add(commande);
                await _context.SaveChangesAsync();

                // Add order lines
                decimal total = 0;
                foreach (var product in products)
                {
                    var ligne = new LigneCommande
                    {
                        CommandeId = commande.Id,
                        ProductId = product.Id,
                        Quantite = 1,
                        PrixUnitaire = product.FinalPrice
                    };
                    _context.LignesCommande.Add(ligne);
                    total += ligne.SousTotal;
                }

                // Update total
                commande.MontantTotal = total;
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Commande d'exemple créée avec succès!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Erreur lors de la création de la commande: " + ex.Message });
            }
        }

        // Get recent orders for dashboard
        [HttpGet]
        public async Task<IActionResult> GetRecentOrders()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Json(new { orders = new List<object>() });
            }

            try
            {
                var recentOrders = await _context.Commandes
                    .Include(c => c.LignesCommande)
                        .ThenInclude(lc => lc.Product)
                    .Where(c => c.UserId == user.Id)
                    .OrderByDescending(c => c.Date)
                    .Take(5)
                    .Select(c => new
                    {
                        id = c.Id,
                        date = c.Date.ToString("dd/MM/yyyy"),
                        statut = c.Statut.ToString(),
                        statutText = GetStatusText(c.Statut),
                        montantTotal = c.MontantTotal,
                        itemsCount = c.LignesCommande.Count
                    })
                    .ToListAsync();

                return Json(new { orders = recentOrders });
            }
            catch (Exception)
            {
                return Json(new { orders = new List<object>() });
            }
        }

        private string GetStatusText(StatutCommande statut)
        {
            return statut switch
            {
                StatutCommande.EnAttente => "En Attente",
                StatutCommande.Confirmee => "Confirmée",
                StatutCommande.EnPreparation => "En Préparation",
                StatutCommande.Expediee => "Expédiée",
                StatutCommande.Livree => "Livrée",
                StatutCommande.Annulee => "Annulée",
                _ => statut.ToString()
            };
        }

        // Debug method to check database connectivity
        [HttpGet]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var productsCount = await _context.Products.CountAsync();
                var categoriesCount = await _context.Categories.CountAsync();
                var userOrdersCount = user != null ? await _context.Commandes.CountAsync(c => c.UserId == user.Id) : 0;
                
                return Json(new { 
                    success = true, 
                    user = user?.Email ?? "No user",
                    products = productsCount,
                    categories = categoriesCount,
                    userOrders = userOrdersCount,
                    message = "Database connection successful" 
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = ex.Message 
                });
            }
        }
    }
}