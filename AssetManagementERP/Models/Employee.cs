using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagementERP.Models;

public partial class Employee
{
    public int EmpID { get; set; }

    public string UserID { get; set; }

    public int? DeptID { get; set; }

    public string EmpNumber { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string? Position { get; set; }

    public virtual ICollection<AssetAssignment> AssetAssignments { get; set; } = new List<AssetAssignment>();

  
    [ForeignKey("DeptID")]
    public virtual Department Dept { get; set; }

    //public virtual User? User { get; set; }
    public bool IsArchived { get; set; } = false;
    
}
