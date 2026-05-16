using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementSystem.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Le nom du produit est requis")]
        [StringLength(200, ErrorMessage = "Le nom ne peut pas dépasser 200 caractères")]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(1000, ErrorMessage = "La description ne peut pas dépasser 1000 caractères")]
        public string Description { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Le prix est requis")]
        [Range(0.01, 999999.99, ErrorMessage = "Le prix doit être entre 0.01 et 999999.99")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        
        [Range(0.01, 999999.99, ErrorMessage = "Le prix remisé doit être entre 0.01 et 999999.99")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountPrice { get; set; }
        
        [Required(ErrorMessage = "Le stock est requis")]
        [Range(0, int.MaxValue, ErrorMessage = "Le stock doit être supérieur ou égal à 0")]
        public int Stock { get; set; }
        
        [Required(ErrorMessage = "Le SKU est requis")]
        [StringLength(50, ErrorMessage = "Le SKU ne peut pas dépasser 50 caractères")]
        public string SKU { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;
        
        public bool IsActive { get; set; } = true;
        
        public bool IsFeatured { get; set; } = false;
        
        [Required(ErrorMessage = "La catégorie est requise")]
        public int CategoryId { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual Category? Category { get; set; }
        public virtual ICollection<LigneCommande> LignesCommande { get; set; } = new List<LigneCommande>();
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        
        // Computed properties
        [NotMapped]
        public decimal FinalPrice => DiscountPrice ?? Price;
        
        [NotMapped]
        public bool HasDiscount => DiscountPrice.HasValue && DiscountPrice < Price;
        
        [NotMapped]
        public decimal DiscountPercentage => HasDiscount ? Math.Round(((Price - DiscountPrice!.Value) / Price) * 100, 0) : 0;
    }
}