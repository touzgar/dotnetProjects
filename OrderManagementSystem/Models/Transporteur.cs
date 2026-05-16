using System.ComponentModel.DataAnnotations;

namespace OrderManagementSystem.Models
{
    public class Transporteur
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;
        
        [StringLength(20)]
        public string Telephone { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string Note { get; set; } = string.Empty;
        
        // Navigation property
        public virtual ICollection<Livraison> Livraisons { get; set; } = new List<Livraison>();
    }
}