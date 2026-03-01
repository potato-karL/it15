using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagementERP.Models;

public partial class AssetAssignment
{
    public int AssignmentID { get; set; }

    public int AssetID { get; set; }

    public int EmpID { get; set; }

    public DateOnly? AssignedDate { get; set; }

    public DateOnly? ReturnDate { get; set; }

    public string? ReturnCondition { get; set; }

    public virtual Asset Asset { get; set; } = null!;

    [ForeignKey("EmpID")]
    public virtual Employee Emp { get; set; } = null!;

    public bool IsArchived { get; set; } = false;
}
