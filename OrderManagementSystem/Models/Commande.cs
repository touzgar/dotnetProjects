using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementSystem.Models
{
    public enum StatutCommande
    {
        EnAttente,
        Confirmee,
        EnPreparation,
        Expediee,
        Livree,
        Annulee
    }

    public class Commande
    {
        public int Id { get; set; }
        
        [Required]
        public int ClientId { get; set; }
        
        // Optional: Link to ApplicationUser for authenticated users
        public string? UserId { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        public StatutCommande Statut { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontantTotal { get; set; }
        
        // Navigation properties
        public virtual Client Client { get; set; } = null!;
        public virtual ApplicationUser? User { get; set; }
        public virtual ICollection<LigneCommande> LignesCommande { get; set; } = new List<LigneCommande>();
        public virtual ICollection<Livraison> Livraisons { get; set; } = new List<Livraison>();
        public virtual ICollection<Paiement> Paiements { get; set; } = new List<Paiement>();
    }
}