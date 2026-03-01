using System.ComponentModel.DataAnnotations;

namespace AssetManagementERP.Models
{
    public class EmployeeRegistrationViewModel
    {
        // --- Employee Details ---
        [Required]
        public string FirstName { get; set; } = string.Empty;
        public string MiddleName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;
        [Required]
        public string EmpNumber { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public int? DeptID { get; set; }

        // --- System Account Details ---
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string SelectedRole { get; set; } = string.Empty;
    }
}