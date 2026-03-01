namespace AssetManagementERP.Models
{
    public class EmailRequest
    {
        public string ToEmail { get; set; } = null!;
        public string? ToName { get; set; }
        public string Subject { get; set; } = null!;
        public string Message { get; set; } = null!;
        public string FromEmail { get; set; } = "noreply@assetmgmt.com";
        public string FromName { get; set; } = "Asset Management System";
    }
}