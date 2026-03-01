using System;
using System.Collections.Generic;

namespace AssetManagementERP.Models;

public partial class User
{
    public int UserID { get; set; }

    public string Fullname { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool? IsActive { get; set; }

    public virtual Employee? Employee { get; set; }
}
