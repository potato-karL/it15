using System.ComponentModel.DataAnnotations;

namespace AssetManagementERP.Models
{
    public class Category
    {
        [Key]
        public int CategoryID { get; set; }

        [Required]
        [StringLength(50)]
        public string CategoryName { get; set; } 
        public string? Description { get; set; } 

        public bool IsActive { get; set; } = true;

        public bool IsArchived { get; set; } = false;
        public virtual ICollection<Asset> Assets { get; set; } = new List<Asset>();
    }
}