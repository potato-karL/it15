using System;
using System.Threading.Tasks;
using AssetManagementERP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin, System Admin")]
    public class EmailNotificationController : Controller
    {
        private readonly BulkEmailService _bulkEmailService;

        public EmailNotificationController(BulkEmailService bulkEmailService)
        {
            _bulkEmailService = bulkEmailService;
        }

        // GET: Send Welcome Emails to All Employees
        public IActionResult SendWelcomeEmails()
        {
            return View();
        }

        // POST: Send Welcome Emails
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendWelcomeEmails(string confirm)
        {
            if (confirm != "yes")
            {
                TempData["ErrorMessage"] = "Please confirm the action.";
                return RedirectToAction(nameof(SendWelcomeEmails));
            }

            try
            {
                var successCount = await _bulkEmailService.SendWelcomeEmailsToAllEmployeesAsync();
                TempData["SuccessMessage"] = $"Welcome emails sent successfully to {successCount} employees!";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error sending emails: {ex.Message}";
                return RedirectToAction(nameof(SendWelcomeEmails));
            }
        }

        // GET: Send Emails to Specific Role
        public IActionResult SendByRole()
        {
            return View();
        }

        // POST: Send Emails to Specific Role
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendByRole(string roleName, string subject, string message)
        {
            if (string.IsNullOrEmpty(roleName) || string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(message))
            {
                TempData["ErrorMessage"] = "All fields are required.";
                return RedirectToAction(nameof(SendByRole));
            }

            try
            {
                var successCount = await _bulkEmailService.SendEmailsByRoleAsync(roleName, subject, message);
                TempData["SuccessMessage"] = $"Emails sent successfully to {successCount} users in the {roleName} role!";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error sending emails: {ex.Message}";
                return RedirectToAction(nameof(SendByRole));
            }
        }
    }
}

