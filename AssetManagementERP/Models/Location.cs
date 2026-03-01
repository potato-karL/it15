using System.ComponentModel.DataAnnotations;

namespace AssetManagementERP.Models
{
    public class Location
    {
        [Key]
        public int LocationID { get; set; }

        [Required]
        [StringLength(50)]
        public string LocationName { get; set; }

        public string? AddressOrRoom { get; set; } 

        public bool IsActive { get; set; } = true;

        public bool IsArchived { get; set; } = false;
        public virtual ICollection<Asset> Assets { get; set; } = new List<Asset>();

    }
}