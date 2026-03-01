using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AssetManagementERP.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementERP.Controllers
{
    [Authorize]
    public class DamageReportsController : Controller
    {
        private readonly AssetManagementErpContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DamageReportsController(AssetManagementErpContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: View reports
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var userEmail = currentUser?.Email ?? User.Identity.Name;

            // Managers and Admins see ALL reports
            if (User.IsInRole("Asset Manager") || User.IsInRole("System Admin") || User.IsInRole("SuperAdmin"))
            {
                var allReports = await _context.DamageReports
                    .Include(d => d.Asset) // Pulls in the related Asset data
                    .OrderByDescending(r => r.ReportDate)
                    .ToListAsync();
                return View(allReports);
            }
            else
            {
                // Employees ONLY see the items they reported
                var myReports = await _context.DamageReports
                    .Include(d => d.Asset)
                    .Where(r => r.ReportedByUserID == userEmail)
                    .OrderByDescending(r => r.ReportDate)
                    .ToListAsync();
                return View(myReports);
            }
        }

        // GET: Form to report damage
        public async Task<IActionResult> Create()
        {
            // 1. Get the currently logged-in Identity User's ID (the long string)
            var currentUser = await _userManager.GetUserAsync(User);
            var currentUserId = currentUser?.Id;

            // 2. Query the AssetAssignments table to find ONLY their assets
            var myAssignedAssets = await _context.AssetAssignments
                .Include(aa => aa.Asset)
                .Include(aa => aa.Emp) // Include Employee data
                                       // We removed the old .ThenInclude(e => e.User) here because we don't need it anymore!
                .Where(aa => aa.ReturnDate == null)
                // 👇 MATCH using the newly updated string UserID!
                .Where(aa => aa.Emp.UserID == currentUserId)
                .Select(aa => aa.Asset)
                .Distinct()
                .ToListAsync();

            // 3. Send ONLY their assigned assets to the dropdown
            ViewBag.AssetID = new SelectList(myAssignedAssets, "AssetID", "AssetName");

            return View();
        }

        // POST: Save the damage report
        [HttpPost]
        [ValidateAntiForgeryToken]
        // FIX 2: Ensured Bind matches exactly what is in your HTML form
        public async Task<IActionResult> Create([Bind("AssetID,Description,Severity")] DamageReport damageReport)
        {
            // FIX 3: Ignore these fields during validation because we fill them in manually below!
            ModelState.Remove("ReportedByUserID");
            ModelState.Remove("Status");
            ModelState.Remove("Asset"); // Tells EF Core not to worry about validating the linked Asset object

            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);

                // Auto-fill background data
                damageReport.ReportedByUserID = currentUser?.Email ?? User.Identity.Name ?? "Unknown";
                damageReport.ReportDate = DateTime.Now;
                damageReport.Status = "Pending Review";

                _context.Add(damageReport);
                await _context.SaveChangesAsync();

                // Bonus: Added the Success Message logic we used earlier!
                TempData["SuccessMessage"] = "Damage report successfully submitted. The IT team has been notified.";
                return RedirectToAction(nameof(Index));
            }

            // If the form fails, reload the dropdown menu (Also fixed "Name" to "AssetName" here)
            ViewBag.AssetID = new SelectList(_context.Assets, "AssetID", "AssetName", damageReport.AssetID);
            return View(damageReport);
        }

        // GET: DamageReports/Review/5
        [Authorize(Roles = "Asset Manager,System Admin, SuperAdmin")]
        public async Task<IActionResult> Review(int? id)
        {
            if (id == null) return NotFound();

            var report = await _context.DamageReports
                .Include(r => r.Asset)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (report == null) return NotFound();

            // If it's already reviewed, maybe we don't want them reviewing it again
            if (report.Status != "Open")
            {
                TempData["Message"] = "This report has already been processed.";
                return RedirectToAction(nameof(Index));
            }

            return View(report);
        }

        [HttpPost]
        [Authorize(Roles = "Asset Manager,System Admin,SuperAdmin")]
        public async Task<IActionResult> ReviewReport(int id, string decision, string managerNotes)
        {
            // 1. Find the specific report AND pull in the associated physical Asset
            var report = await _context.DamageReports
                .Include(r => r.Asset)
                .FirstOrDefaultAsync(r => r.ID == id);

            if (report == null)
            {
                return NotFound();
            }

            // 2. THE BUSINESS LOGIC: Did the manager Approve or Reject?
            if (decision == "Approve")
            {
                // Change the report status
                report.Status = "Under Repair";
                report.ManagerNotes = managerNotes;

                // CRUCIAL: Change the physical asset's status so everyone knows it's broken!
                if (report.Asset != null)
                {
                    report.Asset.Status = "Under Maintenance"; // (Change this to match your actual Asset status wording)
                }
            }
            else if (decision == "Reject")
            {
                // The report is closed, but the asset is fine.
                report.Status = "Resolved"; // Or you can create a "Rejected" status!
                report.ManagerNotes = managerNotes;

                // We DO NOT change the Asset's status here, because the manager determined it is fine to keep using.
            }

            // 3. Save all changes to the database at the same time
            await _context.SaveChangesAsync();

            // 4. Send the manager back to the list of reports
            return RedirectToAction(nameof(Index));
        }

        // POST: Mark a report as Resolved or Under Repair
        // 🔒 ONLY Asset Managers and Admins can do this!
        [HttpPost]
        [Authorize(Roles = "Asset Manager,System Admin,SuperAdmin")]
        public async Task<IActionResult> ResolveReport(int id, string newStatus)
        {
            var report = await _context.DamageReports.FindAsync(id);
            if (report != null)
            {
                report.Status = newStatus;
                _context.Update(report);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = "Asset Manager,System Admin")]
        public async Task<IActionResult> ApproveMaintenance(int id)
        {
            var damageReport = await _context.DamageReports
                .Include(d => d.Asset)
                .FirstOrDefaultAsync(d => d.ID == id);

            if (damageReport == null)
                return NotFound();

            // 🔑 Update damage report status
            damageReport.Status = "Approved for Repair";

            // 🔑 Update asset status to "Under Maintenance"
            if (damageReport.Asset != null)
            {
                damageReport.Asset.Status = "Under Maintenance";
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Asset marked for maintenance repair.";
            return RedirectToAction(nameof(Index));
        }
    }
}