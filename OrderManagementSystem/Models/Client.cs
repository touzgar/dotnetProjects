using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Client
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
        
        [StringLength(200)]
        public string Adresse { get; set; } = string.Empty;
        
        // Navigation property
        public virtual ICollection<Commande> Commandes { get; set; } = new List<Commande>();
    }
}