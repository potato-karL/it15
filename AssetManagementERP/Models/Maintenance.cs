using System;
using System.Collections.Generic;

namespace AssetManagementERP.Models;

public partial class Maintenance
{
    public int MaintenanceID { get; set; }

    public int AssetID { get; set; }

    public string? IssueDescription { get; set; }

    public decimal? RepairCost { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? CompletionDate { get; set; }

    public string? Status { get; set; }

    public virtual Asset Asset { get; set; } = null!;
}
