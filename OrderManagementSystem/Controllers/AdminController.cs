using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var stats = new
            {
                TotalCommandes = await _context.Commandes.CountAsync(),
                TotalClients = await _context.Clients.CountAsync(),
                TotalUsers = await _userManager.Users.CountAsync(),
                TotalProducts = await _context.Products.CountAsync(),
                TotalCategories = await _context.Categories.CountAsync(),
                CommandesEnAttente = await _context.Commandes.CountAsync(c => c.Statut == StatutCommande.EnAttente),
                CommandesAujourdhui = await _context.Commandes.CountAsync(c => c.Date.Date == DateTime.Today),
                ChiffreAffaires = await _context.Commandes
                    .Where(c => c.Statut == StatutCommande.Livree)
                    .SumAsync(c => c.MontantTotal),
                ProduitsEnRupture = await _context.Products.CountAsync(p => p.Stock <= 5)
            };
            
            ViewBag.Stats = stats;
            return View();
        }

        public async Task<IActionResult> Customers()
        {
            // Get all users with their roles
            var users = await _userManager.Users.ToListAsync();
            var usersWithRoles = new List<(ApplicationUser User, IList<string> Roles, int OrderCount)>();
            
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var orderCount = await _context.Commandes.CountAsync(c => c.UserId == user.Id);
                usersWithRoles.Add((user, roles, orderCount));
            }
            
            return View(usersWithRoles);
        }

        public async Task<IActionResult> Orders()
        {
            var commandes = await _context.Commandes
                .Include(c => c.Client)
                .Include(c => c.LignesCommande)
                .Include(c => c.User)
                .OrderByDescending(c => c.Date)
                .ToListAsync();
            return View(commandes);
        }

        public async Task<IActionResult> Finance()
        {
            var paiements = await _context.Paiements
                .Include(p => p.Commande)
                    .ThenInclude(c => c.Client)
                .OrderByDescending(p => p.Date)
                .ToListAsync();
                
            var stats = new
            {
                TotalPaiements = await _context.Paiements.SumAsync(p => p.Montant),
                PaiementsEnAttente = await _context.Paiements
                    .Where(p => p.Statut == StatutPaiement.EnAttente)
                    .SumAsync(p => p.Montant),
                PaiementsReussis = await _context.Paiements
                    .Where(p => p.Statut == StatutPaiement.Paye)
                    .SumAsync(p => p.Montant),
                NombrePaiements = await _context.Paiements.CountAsync()
            };
            
            ViewBag.Stats = stats;
            return View(paiements);
        }

        // API endpoint for admin dashboard stats
        [HttpGet]
        public async Task<IActionResult> GetDashboardStats()
        {
            try
            {
                var stats = new
                {
                    totalProducts = await _context.Products.CountAsync(),
                    totalOrders = await _context.Commandes.CountAsync(),
                    totalClients = await _userManager.Users.CountAsync(u => u.Email != null),
                    totalRevenue = await _context.Commandes
                        .Where(c => c.Statut == StatutCommande.Livree)
                        .SumAsync(c => (decimal?)c.MontantTotal) ?? 0
                };
                
                return Json(stats);
            }
            catch (Exception)
            {
                return Json(new { totalProducts = 0, totalOrders = 0, totalClients = 0, totalRevenue = 0 });
            }
        }

        // API endpoint to get user details
        [HttpGet]
        public async Task<IActionResult> GetUserDetails(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return Json(new { success = false, message = "Utilisateur non trouvé" });
                }

                var roles = await _userManager.GetRolesAsync(user);
                var orderCount = await _context.Commandes.CountAsync(c => c.UserId == user.Id);

                var userDetails = new
                {
                    fullName = user.FullName,
                    firstName = user.FirstName,
                    lastName = user.LastName,
                    email = user.Email,
                    phoneNumber = user.PhoneNumber,
                    address = user.Address,
                    roles = roles,
                    orderCount = orderCount,
                    createdAt = user.CreatedAt,
                    emailConfirmed = user.EmailConfirmed
                };

                return Json(userDetails);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to update user
        [HttpPost]
        public async Task<IActionResult> UpdateUser([FromBody] UpdateUserRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.UserId))
                {
                    return Json(new { success = false, message = "ID utilisateur manquant" });
                }

                var user = await _userManager.FindByIdAsync(request.UserId);
                if (user == null)
                {
                    return Json(new { success = false, message = "Utilisateur non trouvé" });
                }

                // Update user properties
                user.FirstName = request.FirstName?.Trim() ?? user.FirstName;
                user.LastName = request.LastName?.Trim() ?? user.LastName;
                user.PhoneNumber = request.PhoneNumber?.Trim();
                user.Address = request.Address?.Trim();

                // Update email if changed
                if (!string.IsNullOrEmpty(request.Email) && request.Email != user.Email)
                {
                    var emailExists = await _userManager.FindByEmailAsync(request.Email);
                    if (emailExists != null && emailExists.Id != user.Id)
                    {
                        return Json(new { success = false, message = "Cet email est déjà utilisé par un autre utilisateur" });
                    }
                    
                    user.Email = request.Email.Trim();
                    user.UserName = request.Email.Trim(); // Update username to match email
                    user.NormalizedEmail = request.Email.Trim().ToUpper();
                    user.NormalizedUserName = request.Email.Trim().ToUpper();
                }

                var result = await _userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    return Json(new { success = false, message = string.Join(", ", result.Errors.Select(e => e.Description)) });
                }

                // Update roles if provided
                if (request.Roles != null && request.Roles.Any())
                {
                    // Validate at least one role
                    if (!request.Roles.Contains("Admin") && !request.Roles.Contains("Client"))
                    {
                        return Json(new { success = false, message = "L'utilisateur doit avoir au moins un rôle valide (Admin ou Client)" });
                    }

                    // Get current roles
                    var currentRoles = await _userManager.GetRolesAsync(user);

                    // Remove all current roles
                    if (currentRoles.Any())
                    {
                        var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                        if (!removeResult.Succeeded)
                        {
                            return Json(new { success = false, message = "Erreur lors de la suppression des anciens rôles" });
                        }
                    }

                    // Add new roles
                    var addResult = await _userManager.AddToRolesAsync(user, request.Roles);
                    if (!addResult.Succeeded)
                    {
                        return Json(new { success = false, message = "Erreur lors de l'ajout des nouveaux rôles: " + string.Join(", ", addResult.Errors.Select(e => e.Description)) });
                    }
                }

                return Json(new { success = true, message = "Utilisateur modifié avec succès" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // API endpoint to delete user
        [HttpPost]
        public async Task<IActionResult> DeleteUser(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return Json(new { success = false, message = "Utilisateur non trouvé" });
                }

                // Check if user is admin
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("Admin"))
                {
                    return Json(new { success = false, message = "Impossible de supprimer un administrateur" });
                }

                // Delete user's cart items
                var cartItems = await _context.CartItems.Where(c => c.UserId == userId).ToListAsync();
                _context.CartItems.RemoveRange(cartItems);

                // Note: Orders are kept for historical purposes, but we could optionally delete them
                // var orders = await _context.Commandes.Where(c => c.UserId == userId).ToListAsync();
                // _context.Commandes.RemoveRange(orders);

                await _context.SaveChangesAsync();

                // Delete the user
                var result = await _userManager.DeleteAsync(user);
                if (result.Succeeded)
                {
                    return Json(new { success = true, message = "Utilisateur supprimé avec succès" });
                }
                else
                {
                    return Json(new { success = false, message = string.Join(", ", result.Errors.Select(e => e.Description)) });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }

    // Request model for updating user
    public class UpdateUserRequest
    {
        public string UserId { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public List<string>? Roles { get; set; }
    }
}