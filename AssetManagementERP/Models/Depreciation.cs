using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagementERP.Models;

public partial class Depreciation
{
    [Key]
    public int DepreciationID { get; set; }

    [Required]
    public int AssetID { get; set; }

    public int UsefulLifeYears { get; set; } = 5; // Default 5 years

    public decimal? SalvageValue { get; set; } = 0m; // Remaining value after life

    public decimal? CurrentValue { get; set; } // Current book value

    public bool? IsDisposed { get; set; } = false;

    public DateOnly? DisposalDate { get; set; }

    public decimal? SaleAmount { get; set; } // What you sold it for

    // 🔑 NEW FIELDS
    [Display(Name = "Cannot Be Repaired")]
    public bool CannotBeRepaired { get; set; } = false;

    [Display(Name = "Write-off Date")]
    public DateTime? WriteOffDate { get; set; }

    [Display(Name = "Write-off Reason")]
    public string? WriteOffReason { get; set; } // "Beyond Repair", "Too Old", "Obsolete"

    [ForeignKey("AssetID")]
    public virtual Asset Asset { get; set; } = null!;
}
