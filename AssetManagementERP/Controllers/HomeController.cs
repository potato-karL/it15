using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssetManagementERP.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementERP.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly AssetManagementErpContext _context;

        public HomeController(AssetManagementErpContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (User.IsInRole("SuperAdmin") || User.IsInRole("System Admin") || User.IsInRole("Asset Manager"))
            {
                return RedirectToAction("AdminDashboard");
            }
            else if (User.IsInRole("Procurement Officer"))
            {
                return RedirectToAction("ProcurementDashboard");
            }
            else
            {
                return RedirectToAction("EmployeeDashboard");
            }
        }

        // 🎯 EXECUTIVE ADMIN DASHBOARD WITH BUSINESS INTELLIGENCE
        [Authorize(Roles = "SuperAdmin,System Admin,Asset Manager")]
        public async Task<IActionResult> AdminDashboard()
        {
            // 💰 FINANCIAL METRICS
            var totalAssets = await _context.Assets.CountAsync();
            var totalAssetValue = await _context.Assets.SumAsync(a => a.PurchaseCost);
            var depreciationData = await _context.Depreciations.ToListAsync();
            var totalCurrentValue = depreciationData.Sum(d => d.CurrentValue ?? 0);
            var totalDepreciation = totalAssetValue - totalCurrentValue;

            ViewBag.TotalAssets = totalAssets;
            ViewBag.TotalAssetValue = totalAssetValue;
            ViewBag.TotalCurrentValue = totalCurrentValue;
            ViewBag.TotalDepreciation = totalDepreciation;

            // 📊 ASSET AVAILABILITY & ASSIGNMENT METRICS
            var availableCount = await _context.Assets
                .Where(a => a.Status == "Available" || a.Status == "In Stock")
                .CountAsync();
            
            var assignedCount = await _context.AssetAssignments
                .Where(aa => aa.ReturnDate == null && !aa.IsArchived)
                .Select(aa => aa.AssetID)
                .Distinct()
                .CountAsync();

            ViewBag.AvailableCount = availableCount;
            ViewBag.AssignedCount = assignedCount;

            // 📊 ASSET STATUS BREAKDOWN
            var assetsByStatus = await _context.Assets
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.AssetsByStatus = assetsByStatus;

            // 🚨 CRITICAL METRICS
            var underMaintenance = await _context.Assets
                .Where(a => a.Status == "Under Maintenance")
                .CountAsync();
            var damaged = await _context.DamageReports
                .Where(d => d.Status == "Pending Review")
                .CountAsync();
            var pendingRequests = await _context.AssetRequests
                .Where(r => r.Status == "Pending")
                .CountAsync();

            ViewBag.UnderMaintenance = underMaintenance;
            ViewBag.DamagedReports = damaged;
            ViewBag.PendingRequests = pendingRequests;

            // 📈 ASSET CATEGORY DISTRIBUTION (For Pie Chart)
            var assetsByCategory = await _context.Assets
                .Include(a => a.Category)
                .Where(a => a.Category != null)
                .GroupBy(a => a.Category!.CategoryName)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.AssetsByCategory = assetsByCategory;

            // 📉 MAINTENANCE COSTS TREND (Last 6 months)
            // FIX: Fetch data first, then filter in memory
            var sixMonthsAgo = DateTime.Now.AddMonths(-6);
            var allMaintenances = await _context.Maintenances
                .Where(m => m.StartDate.HasValue)
                .ToListAsync(); // Fetch to memory FIRST

            var maintenanceByMonth = allMaintenances
                .Where(m => m.StartDate.Value.ToDateTime(TimeOnly.MinValue) >= sixMonthsAgo)
                .GroupBy(m => m.StartDate!.Value.ToString("MMMM"))
                .Select(g => new { Month = g.Key, Cost = g.Sum(m => m.RepairCost ?? 0) })
                .ToList();

            ViewBag.MaintenanceByMonth = maintenanceByMonth;

            // ⚠️ DEPRECIATION RISK (Assets over 5 years)
            var allAssets = await _context.Assets.ToListAsync();
            var oldAssets = allAssets
                .Where(a => (DateTime.Now - a.PurchaseDate.ToDateTime(TimeOnly.MinValue)).Days / 365 > 5)
                .Count();       

            ViewBag.OldAssetsCount = oldAssets;
            ViewBag.DepreciationRisk = totalAssets > 0 
                ? ((decimal)oldAssets / totalAssets * 100).ToString("F1") + "%" 
                : "0%";

            // 💸 FINANCIAL HEALTH INDICATORS
            ViewBag.AverageAssetAge = totalAssets > 0 && depreciationData.Count > 0
                ? Math.Round(depreciationData.Average(d => 
                    (DateTime.Now - d.Asset.PurchaseDate.ToDateTime(TimeOnly.MinValue)).Days / 365.0), 1)
                : 0;

            ViewBag.RetentionValue = totalAssetValue > 0 
                ? ((totalCurrentValue / totalAssetValue) * 100).ToString("F1") + "%"
                : "N/A";

            // 🔴 WRITE-OFF LOSSES (This Year)
            var thisYear = DateTime.Now.Year;
            var writeOffs = await _context.Depreciations
                .Where(d => d.WriteOffDate.HasValue && d.WriteOffDate.Value.Year == thisYear)
                .Include(d => d.Asset)
                .ToListAsync();

            var writeOffLoss = writeOffs.Sum(w => w.Asset.PurchaseCost);
            ViewBag.WriteOffs = writeOffs.Count;
            ViewBag.WriteOffLoss = writeOffLoss;

            return View();
        }

        // 🎯 PROCUREMENT DASHBOARD
        [Authorize(Roles = "Procurement Officer,System Admin")]
        public async Task<IActionResult> ProcurementDashboard()
        {
            // 📋 Pending Asset Requests
            var pendingRequests = await _context.AssetRequests
                .Where(r => r.Status == "Pending")
                .CountAsync();

            // ✅ Approved Requests (waiting for PO creation)
            var approvedRequests = await _context.AssetRequests
                .Where(r => r.Status == "Approved")
                .OrderByDescending(r => r.RequestDate)
                .Take(10)
                .ToListAsync();

            ViewBag.PendingRequests = pendingRequests;
            ViewBag.ApprovedRequests = approvedRequests;

            // 📊 Purchase Orders - By Status
            var poByStatus = await _context.PurchaseOrders
                .GroupBy(po => po.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.POByStatus = poByStatus;

            return View();
        }

        // 👤 EMPLOYEE DASHBOARD
        [Authorize]
        public async Task<IActionResult> EmployeeDashboard()
        {
            var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            // 📊 My Assets
            var myAssets = await _context.AssetAssignments
                .Where(aa => aa.Emp.UserID == currentUserId && aa.ReturnDate == null && !aa.IsArchived)
                .Include(aa => aa.Asset)
                .ToListAsync();

            ViewBag.MyAssignedAssets = myAssets.Count;

            // 📋 Pending Asset Requests
            var myRequests = await _context.AssetRequests
                .Where(r => r.RequestedByUserID == currentUserId)
                .ToListAsync();

            ViewBag.MyPendingRequests = myRequests.Count(r => r.Status == "Pending");
            ViewBag.MyApprovedRequests = myRequests.Count(r => r.Status == "Approved");

            return View();
        }
    }
}