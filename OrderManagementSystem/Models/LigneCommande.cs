using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementSystem.Models
{
    public class LigneCommande
    {
        public int Id { get; set; }
        
        [Required]
        public int CommandeId { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public int Quantite { get; set; }
        
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal PrixUnitaire { get; set; }
        
        [NotMapped]
        public decimal SousTotal => Quantite * PrixUnitaire;
        
        // Navigation properties
        public virtual Commande Commande { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
}