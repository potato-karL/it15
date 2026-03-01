using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagementERP.Models
{
    [Table("AssetRequest")]
    public class AssetRequest
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(450)]
        public string RequestedByUserID { get; set; } // Ties to the logged-in Employee

        [Required]
        [Display(Name = "Item Needed")]
        public string ItemRequested { get; set; }

        [Required]
        public string Justification { get; set; } // Why do they need it?

        public DateTime RequestDate { get; set; } = DateTime.Now;

        // "Pending", "Approved", "Rejected"
        public string Status { get; set; } = "Pending";

        [StringLength(450)]
        public string? ReviewedByUserID { get; set; } // Manager who approved/rejected it
        public string? ReviewerComments { get; set; }
    }
}