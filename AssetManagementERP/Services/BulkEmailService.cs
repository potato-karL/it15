using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetManagementERP.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementERP.Services
{
    public class BulkEmailService
    {
        private readonly ExternalApiService _apiService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AssetManagementErpContext _context;

        public BulkEmailService(ExternalApiService apiService, UserManager<IdentityUser> userManager, AssetManagementErpContext context)
        {
            _apiService = apiService;
            _userManager = userManager;
            _context = context;
        }

        /// <summary>
        /// Send welcome emails to all employees
        /// </summary>
        public async Task<int> SendWelcomeEmailsToAllEmployeesAsync()
        {
            try
            {
                var employees = await _context.Employees
                    .Where(e => e.IsArchived == false)
                    .ToListAsync();

                int successCount = 0;

                foreach (var employee in employees)
                {
                    if (string.IsNullOrEmpty(employee.UserID))
                        continue;

                    var user = await _userManager.FindByIdAsync(employee.UserID);
                    if (user?.Email == null)
                        continue;

                    var emailRequest = new EmailRequest
                    {
                        ToEmail = user.Email,
                        ToName = $"{employee.FirstName} {employee.LastName}",
                        Subject = "Welcome to Asset Management System",
                        Message = $@"
                            <h3>Welcome to the Asset Management System!</h3>
                            <p>We're excited to have you on board.</p>
                            <p><strong>Your Employee Information:</strong></p>
                            <ul>
                                <li><strong>Name:</strong> {employee.FirstName} {employee.LastName}</li>
                                <li><strong>Employee Number:</strong> {employee.EmpNumber}</li>
                                <li><strong>Position:</strong> {employee.Position}</li>
                                <li><strong>Department:</strong> {employee.Dept?.DeptName ?? "N/A"}</li>
                            </ul>
                            <p>You can now access the system with your credentials.</p>
                            <p>If you have any questions, please contact your administrator.</p>
                        "
                    };

                    await _apiService.SendEmailAsync(emailRequest);
                    successCount++;
                }

                return successCount;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error sending bulk welcome emails: {ex.Message}");
            }
        }

        /// <summary>
        /// Send emails to users by role
        /// </summary>
        public async Task<int> SendEmailsByRoleAsync(string roleName, string subject, string message)
        {
            try
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(roleName);
                int successCount = 0;

                foreach (var user in usersInRole)
                {
                    try
                    {
                        var employee = await _context.Employees
                            .FirstOrDefaultAsync(e => e.UserID == user.Id);

                        var emailRequest = new EmailRequest
                        {
                            ToEmail = user.Email,
                            ToName = employee != null ? $"{employee.FirstName} {employee.LastName}" : user.UserName,
                            Subject = subject,
                            Message = message
                        };

                        await _apiService.SendEmailAsync(emailRequest);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to send email to {user.Email}: {ex.Message}");
                    }
                }

                return successCount;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error sending emails by role: {ex.Message}");
            }
        }

        /// <summary>
        /// Send asset assignment notification
        /// </summary>
        public async Task SendAssetAssignmentNotificationAsync(AssetAssignment assignment)
        {
            try
            {
                var employee = await _context.Employees
                    .FirstOrDefaultAsync(e => e.EmpID == assignment.EmpID);

                var asset = await _context.Assets
                    .FirstOrDefaultAsync(a => a.AssetID == assignment.AssetID);

                if (employee == null || string.IsNullOrEmpty(employee.UserID) || asset == null)
                    return;

                var user = await _userManager.FindByIdAsync(employee.UserID);
                if (user?.Email == null)
                    return;

                var emailRequest = new EmailRequest
                {
                    ToEmail = user.Email,
                    ToName = $"{employee.FirstName} {employee.LastName}",
                    Subject = "Asset Assignment Notification",
                    Message = $@"
                        <h3>New Asset Assigned</h3>
                        <p>Hello {employee.FirstName},</p>
                        <p>An asset has been assigned to you:</p>
                        <ul>
                            <li><strong>Asset Name:</strong> {asset.AssetName}</li>
                            <li><strong>Asset Tag:</strong> {asset.AssetTag}</li>
                            <li><strong>Assignment Date:</strong> {assignment.AssignedDate:yyyy-MM-dd}</li>
                        </ul>
                        <p>Please acknowledge receipt of this asset.</p>
                    "
                };

                await _apiService.SendEmailAsync(emailRequest);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error sending asset assignment notification: {ex.Message}");
            }
        }

        /// <summary>
        /// Send purchase order notification to procurement officers
        /// </summary>
        public async Task SendPurchaseOrderNotificationAsync(PurchaseOrder purchaseOrder)
        {
            try
            {
                var procurementOfficers = await _userManager.GetUsersInRoleAsync("Procurement Officer");

                var message = $@"
                    <h3>New Purchase Order Created</h3>
                    <ul>
                        <li><strong>PO ID:</strong> {purchaseOrder.PO_ID}</li>
                        <li><strong>Vendor:</strong> {purchaseOrder.Vendor?.VendorName ?? "N/A"}</li>
                        <li><strong>Total Cost:</strong> ${purchaseOrder.TotalCost:F2}</li>
                        <li><strong>Status:</strong> {purchaseOrder.Status}</li>
                    </ul>
                    <p>Please review and process this purchase order.</p>
                ";

                foreach (var officer in procurementOfficers)
                {
                    try
                    {
                        var employee = await _context.Employees
                            .FirstOrDefaultAsync(e => e.UserID == officer.Id);

                        var emailRequest = new EmailRequest
                        {
                            ToEmail = officer.Email,
                            ToName = employee != null ? $"{employee.FirstName} {employee.LastName}" : officer.UserName,
                            Subject = $"Purchase Order {purchaseOrder.PO_ID} - Action Required",
                            Message = message
                        };

                        await _apiService.SendEmailAsync(emailRequest);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Failed to notify {officer.Email}: {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error sending PO notification: {ex.Message}");
            }
        }
    }
}