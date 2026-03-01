using System;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementERP.Models
{
    public class DamageReport
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int AssetID { get; set; }
        public Asset? Asset { get; set; } // Navigation property to your existing Asset model

        [Required]
        public string ReportedByUserID { get; set; }

        [Required]
        [Display(Name = "Describe the Damage")]
        public string Description { get; set; }

        // "Low", "Medium", "High"
        public string Severity { get; set; } = "Medium";

        public DateTime ReportDate { get; set; } = DateTime.Now;

        // "Open", "Under Repair", "Resolved"
        public string Status { get; set; } = "Open";

        public string? ManagerNotes { get; set; }
    }
}