using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Data;
using OrderManagementSystem.Models;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly GuestCartService _guestCartService;

        public CartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, GuestCartService guestCartService)
        {
            _context = context;
            _userManager = userManager;
            _guestCartService = guestCartService;
        }

        // GET: Cart
        public async Task<IActionResult> Index()
        {
            if (User.Identity!.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                var cartItems = await _context.CartItems
                    .Include(ci => ci.Product)
                        .ThenInclude(p => p.Category)
                    .Where(ci => ci.UserId == user!.Id)
                    .ToListAsync();

                return View(cartItems);
            }
            else
            {
                // Guest cart
                var guestCart = _guestCartService.GetCart();
                return View("GuestCart", guestCart);
            }
        }

        // POST: Cart/AddToCart
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            try
            {
                // Find product
                var product = await _context.Products.FindAsync(productId);

                if (product == null)
                {
                    return Json(new { success = false, message = $"Produit non trouvé (ID: {productId})." });
                }

                if (!product.IsActive)
                {
                    return Json(new { success = false, message = "Ce produit n'est plus disponible." });
                }

                if (product.Stock < quantity)
                {
                    return Json(new { success = false, message = $"Stock insuffisant. Disponible: {product.Stock}" });
                }

                if (User.Identity!.IsAuthenticated)
                {
                    var user = await _userManager.GetUserAsync(User);
                    if (user == null)
                    {
                        return Json(new { success = false, message = "Utilisateur non trouvé." });
                    }

                    var existingCartItem = await _context.CartItems
                        .FirstOrDefaultAsync(ci => ci.UserId == user.Id && ci.ProductId == productId);

                    if (existingCartItem != null)
                    {
                        existingCartItem.Quantity += quantity;
                        if (existingCartItem.Quantity > product.Stock)
                        {
                            existingCartItem.Quantity = product.Stock;
                        }
                        _context.Update(existingCartItem);
                    }
                    else
                    {
                        var cartItem = new CartItem
                        {
                            UserId = user.Id,
                            ProductId = productId,
                            Quantity = quantity,
                            CreatedAt = DateTime.UtcNow
                        };
                        _context.CartItems.Add(cartItem);
                    }

                    await _context.SaveChangesAsync();

                    var cartCount = await _context.CartItems
                        .Where(ci => ci.UserId == user.Id)
                        .SumAsync(ci => ci.Quantity);

                    return Json(new { success = true, message = "Produit ajouté au panier!", cartCount });
                }
                else
                {
                    // Guest cart
                    _guestCartService.AddToCart(productId, product.Name, product.FinalPrice, product.ImageUrl, quantity);
                    var cartCount = _guestCartService.GetCartCount();
                    return Json(new { success = true, message = "Produit ajouté au panier!", cartCount });
                }
            }
            catch (Exception ex)
            {
                // Log the error
                return Json(new { success = false, message = $"Erreur: {ex.Message}" });
            }
        }

        // POST: Cart/UpdateQuantity
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdateQuantity([FromBody] UpdateQuantityRequest request)
        {
            if (request == null || request.ProductId <= 0)
            {
                return Json(new { success = false, message = "Invalid request" });
            }

            int productId = request.ProductId;
            int quantity = request.Quantity;

            if (User.Identity!.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                var cartItem = await _context.CartItems
                    .Include(ci => ci.Product)
                    .FirstOrDefaultAsync(ci => ci.ProductId == productId && ci.UserId == user!.Id);

                if (cartItem == null)
                {
                    return Json(new { success = false, message = "Article non trouvé dans le panier." });
                }

                if (quantity <= 0)
                {
                    _context.CartItems.Remove(cartItem);
                }
                else if (quantity > cartItem.Product.Stock)
                {
                    return Json(new { success = false, message = "Quantité supérieure au stock disponible." });
                }
                else
                {
                    cartItem.Quantity = quantity;
                    _context.Update(cartItem);
                }

                await _context.SaveChangesAsync();

                var cartCount = await _context.CartItems
                    .Where(ci => ci.UserId == user!.Id)
                    .SumAsync(ci => ci.Quantity);

                var cartTotal = await _context.CartItems
                    .Include(ci => ci.Product)
                    .Where(ci => ci.UserId == user!.Id)
                    .SumAsync(ci => ci.Product.FinalPrice * ci.Quantity);

                return Json(new { success = true, cartCount, cartTotal = cartTotal.ToString("C") });
            }
            else
            {
                _guestCartService.UpdateQuantity(productId, quantity);
                var cartCount = _guestCartService.GetCartCount();
                var cartTotal = _guestCartService.GetCartTotal();
                return Json(new { success = true, cartCount, cartTotal = cartTotal.ToString("C") });
            }
        }

        // POST: Cart/RemoveFromCart
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> RemoveFromCart([FromBody] RemoveFromCartRequest request)
        {
            if (request == null || request.ProductId <= 0)
            {
                return Json(new { success = false, message = "Invalid product ID" });
            }

            int productId = request.ProductId;

            if (User.Identity!.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                var cartItem = await _context.CartItems
                    .FirstOrDefaultAsync(ci => ci.ProductId == productId && ci.UserId == user!.Id);

                if (cartItem != null)
                {
                    _context.CartItems.Remove(cartItem);
                    await _context.SaveChangesAsync();
                }

                var cartCount = await _context.CartItems
                    .Where(ci => ci.UserId == user!.Id)
                    .SumAsync(ci => ci.Quantity);

                return Json(new { success = true, cartCount });
            }
            else
            {
                _guestCartService.RemoveFromCart(productId);
                var cartCount = _guestCartService.GetCartCount();
                return Json(new { success = true, cartCount });
            }
        }

        // GET: Cart/GetCartCount
        public async Task<IActionResult> GetCartCount()
        {
            if (User.Identity!.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                var cartCount = await _context.CartItems
                    .Where(ci => ci.UserId == user!.Id)
                    .SumAsync(ci => ci.Quantity);

                return Json(new { cartCount });
            }
            else
            {
                var cartCount = _guestCartService.GetCartCount();
                return Json(new { cartCount });
            }
        }

        // POST: Cart/CreateGuestOrder
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> CreateGuestOrder([FromBody] GuestOrderRequest request)
        {
            try
            {
                // Validate request
                if (string.IsNullOrWhiteSpace(request.Nom) || 
                    string.IsNullOrWhiteSpace(request.Email) || 
                    string.IsNullOrWhiteSpace(request.Adresse) ||
                    string.IsNullOrWhiteSpace(request.Telephone))
                {
                    return Json(new { success = false, message = "Veuillez remplir tous les champs obligatoires." });
                }

                // Get cart items
                var cartItems = _guestCartService.GetCart();
                if (cartItems == null || !cartItems.Any())
                {
                    return Json(new { success = false, message = "Votre panier est vide." });
                }

                // Verify products exist and have sufficient stock
                foreach (var item in cartItems)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null || !product.IsActive)
                    {
                        return Json(new { success = false, message = $"Le produit '{item.ProductName}' n'est plus disponible." });
                    }
                    if (product.Stock < item.Quantity)
                    {
                        return Json(new { success = false, message = $"Stock insuffisant pour '{item.ProductName}'. Stock disponible: {product.Stock}" });
                    }
                }

                // Check if client exists by email, otherwise create new client
                var client = await _context.Clients.FirstOrDefaultAsync(c => c.Email == request.Email);
                if (client == null)
                {
                    client = new Client
                    {
                        Nom = request.Nom,
                        Email = request.Email,
                        Adresse = request.Adresse
                    };
                    _context.Clients.Add(client);
                    await _context.SaveChangesAsync();
                }
                else
                {
                    // Update client info if changed
                    client.Nom = request.Nom;
                    client.Adresse = request.Adresse;
                    _context.Clients.Update(client);
                    await _context.SaveChangesAsync();
                }

                // Calculate total
                decimal montantTotal = 0;
                foreach (var item in cartItems)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    montantTotal += product!.FinalPrice * item.Quantity;
                }

                // Create order
                var commande = new Commande
                {
                    ClientId = client.Id,
                    UserId = null, // Guest order
                    Date = DateTime.Now,
                    Statut = StatutCommande.EnAttente,
                    MontantTotal = montantTotal
                };
                _context.Commandes.Add(commande);
                await _context.SaveChangesAsync();

                // Create order lines and update stock
                foreach (var item in cartItems)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    
                    var ligneCommande = new LigneCommande
                    {
                        CommandeId = commande.Id,
                        ProductId = item.ProductId,
                        Quantite = item.Quantity,
                        PrixUnitaire = product!.FinalPrice
                    };
                    _context.LignesCommande.Add(ligneCommande);

                    // Update product stock
                    product.Stock -= item.Quantity;
                    _context.Products.Update(product);
                }
                await _context.SaveChangesAsync();

                // Create payment record
                ModePaiement modePaiement;
                if (request.PaymentMethod.ToLower() == "virement")
                {
                    modePaiement = ModePaiement.Virement;
                }
                else if (request.PaymentMethod.ToLower() == "cash" || request.PaymentMethod.ToLower() == "especes")
                {
                    modePaiement = ModePaiement.Especes;
                }
                else
                {
                    modePaiement = ModePaiement.Especes; // Default
                }

                var paiement = new Paiement
                {
                    CommandeId = commande.Id,
                    Date = DateTime.Now,
                    Statut = StatutPaiement.EnAttente,
                    Mode = modePaiement,
                    Montant = montantTotal
                };
                _context.Paiements.Add(paiement);
                await _context.SaveChangesAsync();

                // Clear guest cart
                _guestCartService.ClearCart();

                return Json(new 
                { 
                    success = true, 
                    message = "Commande créée avec succès!", 
                    orderNumber = commande.Id,
                    orderTotal = montantTotal.ToString("C")
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Erreur lors de la création de la commande: {ex.Message}" });
            }
        }
    }

    // DTO for guest order request
    public class GuestOrderRequest
    {
        public string Nom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
    }

    // DTO for remove from cart request
    public class RemoveFromCartRequest
    {
        public int ProductId { get; set; }
    }

    // DTO for update quantity request
    public class UpdateQuantityRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
