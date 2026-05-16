using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.ConfigureWarnings(warnings => 
                warnings.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LignesCommande { get; set; }
        public DbSet<Livraison> Livraisons { get; set; }
        public DbSet<Transporteur> Transporteurs { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Client)
                .WithMany(cl => cl.Commandes)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Commande>()
                .HasOne(c => c.User)
                .WithMany(u => u.Commandes)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<LigneCommande>()
                .HasOne(lc => lc.Commande)
                .WithMany(c => c.LignesCommande)
                .HasForeignKey(lc => lc.CommandeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LigneCommande>()
                .HasOne(lc => lc.Product)
                .WithMany(p => p.LignesCommande)
                .HasForeignKey(lc => lc.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Livraison>()
                .HasOne(l => l.Commande)
                .WithMany(c => c.Livraisons)
                .HasForeignKey(l => l.CommandeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Livraison>()
                .HasOne(l => l.Transporteur)
                .WithMany(t => t.Livraisons)
                .HasForeignKey(l => l.TransporteurId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Paiement>()
                .HasOne(p => p.Commande)
                .WithMany(c => c.Paiements)
                .HasForeignKey(p => p.CommandeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Product relationships
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure CartItem relationships
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.User)
                .WithMany(u => u.CartItems)
                .HasForeignKey(ci => ci.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data
            modelBuilder.Entity<Client>().HasData(
                new Client { Id = 1, Nom = "Jean Dupont", Email = "jean.dupont@email.com", Adresse = "123 Rue de la Paix, Paris" },
                new Client { Id = 2, Nom = "Marie Martin", Email = "marie.martin@email.com", Adresse = "456 Avenue des Champs, Lyon" }
            );

            modelBuilder.Entity<Transporteur>().HasData(
                new Transporteur { Id = 1, Nom = "Express Livraison", Telephone = "01-23-45-67-89", Note = "Livraison rapide en 24h" },
                new Transporteur { Id = 2, Nom = "Transport Standard", Telephone = "01-98-76-54-32", Note = "Livraison économique en 3-5 jours" }
            );

            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Électronique", Description = "Appareils électroniques et gadgets", ImageUrl = "/images/categories/electronics.jpg", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Category { Id = 2, Name = "Vêtements", Description = "Mode et accessoires", ImageUrl = "/images/categories/clothing.jpg", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Category { Id = 3, Name = "Maison & Jardin", Description = "Articles pour la maison et le jardin", ImageUrl = "/images/categories/home.jpg", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Category { Id = 4, Name = "Sports & Loisirs", Description = "Équipements sportifs et loisirs", ImageUrl = "/images/categories/sports.jpg", IsActive = true, CreatedAt = DateTime.UtcNow }
            );

            // Seed Products
            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Smartphone Galaxy Pro", Description = "Smartphone haut de gamme avec écran OLED", Price = 899.99m, DiscountPrice = 799.99m, Stock = 50, SKU = "SGP001", ImageUrl = "/images/products/smartphone.jpg", IsActive = true, IsFeatured = true, CategoryId = 1, CreatedAt = DateTime.UtcNow },
                new Product { Id = 2, Name = "Laptop UltraBook", Description = "Ordinateur portable léger et performant", Price = 1299.99m, Stock = 30, SKU = "LUB002", ImageUrl = "/images/products/laptop.jpg", IsActive = true, IsFeatured = true, CategoryId = 1, CreatedAt = DateTime.UtcNow },
                new Product { Id = 3, Name = "T-Shirt Premium", Description = "T-shirt en coton bio de qualité supérieure", Price = 29.99m, DiscountPrice = 24.99m, Stock = 100, SKU = "TSP003", ImageUrl = "/images/products/tshirt.jpg", IsActive = true, CategoryId = 2, CreatedAt = DateTime.UtcNow },
                new Product { Id = 4, Name = "Chaise de Bureau", Description = "Chaise ergonomique pour bureau", Price = 199.99m, Stock = 25, SKU = "CDB004", ImageUrl = "/images/products/chair.jpg", IsActive = true, CategoryId = 3, CreatedAt = DateTime.UtcNow },
                new Product { Id = 5, Name = "Ballon de Football", Description = "Ballon officiel de football professionnel", Price = 39.99m, Stock = 75, SKU = "BDF005", ImageUrl = "/images/products/football.jpg", IsActive = true, CategoryId = 4, CreatedAt = DateTime.UtcNow },
                new Product { Id = 6, Name = "Casque Audio", Description = "Casque sans fil avec réduction de bruit", Price = 249.99m, DiscountPrice = 199.99m, Stock = 40, SKU = "CAU006", ImageUrl = "/images/products/headphones.jpg", IsActive = true, IsFeatured = true, CategoryId = 1, CreatedAt = DateTime.UtcNow }
            );
        }
    }
}