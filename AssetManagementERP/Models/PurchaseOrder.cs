using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementERP.Models;

public partial class PurchaseOrder
{
    [Key]
    public int PO_ID { get; set; }

    public int VendorID { get; set; }
    public DateOnly OrderDate { get; set; }
    public decimal? TotalCost { get; set; }
    
    // Status: "Pending", "Ordered", "Received", "Cancelled"
    public string? Status { get; set; } = "Pending";
    
    // 🔑 Track receipt information
    public DateTime? ReceivedDate { get; set; }
    public int? ReceivedQuantity { get; set; }

    public virtual Vendor Vendor { get; set; } = null!;
    public virtual ICollection<Asset> Assets { get; set; } = new List<Asset>();
}
