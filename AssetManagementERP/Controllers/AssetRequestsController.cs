using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AssetManagementERP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementERP.Controllers
{
    [Authorize]
    public class AssetRequestsController : Controller
    {   
        private readonly AssetManagementErpContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AssetRequestsController(AssetManagementErpContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // 📄 VIEW REQUEST DETAILS
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var assetRequest = await _context.AssetRequests.FindAsync(id);
            if (assetRequest == null)
                return NotFound();

            return View(assetRequest);
        }

        // 📊 MANAGER/ADMIN VIEW: See all requests with approval/rejection options
        [Authorize(Roles = "Asset Manager,System Admin,Department Head")]
        public async Task<IActionResult> ManageRequests()
        {
            var pendingRequests = await _context.AssetRequests
                .Where(r => r.Status == "Pending")
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(pendingRequests);
        }

        // ✅ APPROVE REQUEST
        [HttpPost]
        [Authorize(Roles = "Asset Manager,System Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            var request = await _context.AssetRequests.FindAsync(id);
            if (request == null)
                return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);

            request.Status = "Approved";
            request.ReviewedByUserID = currentUser?.Email ?? User.Identity.Name;
            request.ReviewerComments = "Request approved. Proceeding to procurement.";

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"✅ Request '{request.ItemRequested}' has been APPROVED. Forwarding to Procurement.";
            return RedirectToAction(nameof(Index));
        }

        // ❌ REJECT REQUEST
        [HttpPost]
        [Authorize(Roles = "Asset Manager,System Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRequest(int id, string comments)
        {
            var request = await _context.AssetRequests.FindAsync(id);
            if (request == null)
                return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);

            request.Status = "Rejected";
            request.ReviewedByUserID = currentUser?.Email ?? User.Identity.Name;
            request.ReviewerComments = comments ?? "Request does not meet procurement criteria.";

            await _context.SaveChangesAsync();

            TempData["ErrorMessage"] = $"❌ Request '{request.ItemRequested}' has been REJECTED.";
            return RedirectToAction(nameof(Index));
        }

        // 📋 LIST ALL REQUESTS
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var userEmail = currentUser?.Email ?? User.Identity.Name;

            if (User.IsInRole("Asset Manager") || User.IsInRole("System Admin"))
            {
                var allRequests = await _context.AssetRequests
                    .OrderByDescending(r => r.RequestDate)
                    .ToListAsync();
                return View(allRequests);
            }
            else
            {
                var myRequests = await _context.AssetRequests
                    .Where(r => r.RequestedByUserID == userEmail)
                    .OrderByDescending(r => r.RequestDate)
                    .ToListAsync();
                return View(myRequests);
            }
        }

        // ➕ CREATE NEW REQUEST (GET)
        public IActionResult Create()
        {
            return View();
        }

        // ➕ CREATE NEW REQUEST (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ItemRequested,Justification")] AssetRequest assetRequest)
        {
            ModelState.Remove("RequestedByUserID");

            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);

                assetRequest.RequestedByUserID = currentUser?.Email ?? User.Identity.Name ?? "Unknown";
                assetRequest.RequestDate = DateTime.Now;
                assetRequest.Status = "Pending";

                _context.Add(assetRequest);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "✅ Your asset request has been submitted! Check back for approval status.";
                return RedirectToAction(nameof(Index));
            }

            return View(assetRequest);
        }
        [HttpPost]
        [Authorize(Roles = "Asset Manager,System Admin,Department Head")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewRequest(int id, string newStatus)
        {
            var request = await _context.AssetRequests.FindAsync(id);
            if (request == null)
                return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            var reviewerEmail = currentUser?.Email ?? User.Identity.Name;

            if (newStatus == "Approved")
            {
                request.Status = "Approved";
                request.ReviewedByUserID = reviewerEmail;
                request.ReviewerComments = "Request approved. Proceeding to procurement.";

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"✅ Request '{request.ItemRequested}' has been APPROVED.";
            }
            else if (newStatus == "Rejected")
            {
                request.Status = "Rejected";
                request.ReviewedByUserID = reviewerEmail;
                request.ReviewerComments = "Request rejected by reviewer.";

                await _context.SaveChangesAsync();

                TempData["ErrorMessage"] = $"❌ Request '{request.ItemRequested}' has been REJECTED.";
            }

            return RedirectToAction(nameof(Index));
        }
    }           
}