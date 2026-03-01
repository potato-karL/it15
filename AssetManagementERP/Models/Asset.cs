using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagementERP.Models
{
    public partial class Asset
    {
        [Key]
        public int AssetID { get; set; }

        // --- EXISTING FIELDS (We keep these!) ---
        public int? PO_ID { get; set; }

        [Required]
        [Display(Name = "Asset Tag")]
        public string AssetTag { get; set; } = null!;

        [Required]
        [Display(Name = "Asset Name")]
        public string AssetName { get; set; } = null!;

        [Column(TypeName = "decimal(18, 2)")]
        public decimal PurchaseCost { get; set; }

        public DateOnly PurchaseDate { get; set; }
        public DateOnly? WarrantyExpiry { get; set; }
        public string? Status { get; set; } = "In Stock";

        // --- NEW CONNECTIONS (The Phase 1 Upgrade) ---

        // 1. Link to your CATEGORY Table (Replaces "string Category")
        [Display(Name = "Category")]
        public int CategoryID { get; set; }
        [ForeignKey("CategoryID")]
        public virtual Category? Category { get; set; }

        // 2. Link to DEPARTMENT
        [Display(Name = "Department")]
        public int DeptID { get; set; }
        [ForeignKey("DeptID")]
        public virtual Department? Department { get; set; }

        // 3. Link to LOCATION
        [Display(Name = "Location")]
        public int LocationID { get; set; }
        [ForeignKey("LocationID")]
        public virtual Location? Location { get; set; }

        // 4. Archive Flag
        public bool IsArchived { get; set; } = false;

        // --- EXISTING RELATIONS (Don't touch these!) ---
        public virtual PurchaseOrder? Po { get; set; }
        public virtual ICollection<AssetAssignment> AssetAssignments { get; set; } = new List<AssetAssignment>();
        public virtual ICollection<Depreciation> Depreciations { get; set; } = new List<Depreciation>();
        public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
    }
}