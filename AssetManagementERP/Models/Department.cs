using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementERP.Models;

public partial class Department
{
    public int DeptID { get; set; }

    [Required]
    [StringLength(100)]
    public string DeptName { get; set; } = null!;

    public string? BudgetCode { get; set; }

    public bool IsArchived { get; set; } = false;
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public virtual ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
