using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderManagementSystem.Models
{
    public enum StatutPaiement
    {
        EnAttente,
        Paye,
        Echec,
        Rembourse
    }

    public enum ModePaiement
    {
        CarteBancaire,
        Virement,
        Cheque,
        Especes,
        PayPal
    }

    public class Paiement
    {
        public int Id { get; set; }
        
        [Required]
        public int CommandeId { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        public StatutPaiement Statut { get; set; }
        
        [Required]
        public ModePaiement Mode { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Montant { get; set; }
        
        // Navigation property
        public virtual Commande Commande { get; set; } = null!;
    }
}