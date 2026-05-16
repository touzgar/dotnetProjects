using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementSystem.Models
{
    public enum StatutLivraison
    {
        Programmee,
        EnCours,
        Livree,
        Echec
    }

    public class Livraison
    {
        public int Id { get; set; }
        
        [Required]
        public int CommandeId { get; set; }
        
        [Required]
        public int TransporteurId { get; set; }
        
        [Required]
        public DateTime DateLivraison { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Cout { get; set; }
        
        [Required]
        public StatutLivraison Statut { get; set; }
        
        // Navigation properties
        public virtual Commande Commande { get; set; } = null!;
        public virtual Transporteur Transporteur { get; set; } = null!;
    }
}