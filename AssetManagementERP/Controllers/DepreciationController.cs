using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AssetManagementERP.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AssetManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin,System Admin,Asset Manager")]
    public class DepreciationController : Controller
    {
        private readonly AssetManagementErpContext _context;

        public DepreciationController(AssetManagementErpContext context)
        {
            _context = context;
        }

        // 📊 View all depreciations
        public async Task<IActionResult> Index()
        {
            var depreciations = await _context.Depreciations
                .Include(d => d.Asset)
                .OrderByDescending(d => d.Asset.PurchaseDate)
                .ToListAsync();

            return View(depreciations);
        }

        // 📉 Calculate and update depreciation for an asset
        [HttpPost]
        public async Task<IActionResult> CalculateDepreciation(int assetId)
        {
            var asset = await _context.Assets.FindAsync(assetId);
            if (asset == null)
                return NotFound();

            var depreciation = await _context.Depreciations
                .FirstOrDefaultAsync(d => d.AssetID == assetId);

            if (depreciation == null)
            {
                // Create new depreciation record
                depreciation = new Depreciation
                {
                    AssetID = assetId,
                    UsefulLifeYears = 5, // Default
                    SalvageValue = asset.PurchaseCost * 0.1m, // 10% salvage
                    CurrentValue = asset.PurchaseCost
                };
                _context.Depreciations.Add(depreciation);
            }

            // 🔢 Calculate straight-line depreciation
            var purchaseDate = asset.PurchaseDate.ToDateTime(TimeOnly.MinValue);
            var monthsInUse = (DateTime.Now - purchaseDate).Days / 30;
            var totalMonths = depreciation.UsefulLifeYears * 12;
            var depreciableAmount = depreciation.CurrentValue.Value - (depreciation.SalvageValue ?? 0);
            var monthlyDepreciation = depreciableAmount / totalMonths;

            depreciation.CurrentValue = depreciation.CurrentValue.Value - (monthlyDepreciation * monthsInUse);

            // Don't let it go below salvage value
            if (depreciation.CurrentValue < depreciation.SalvageValue)
                depreciation.CurrentValue = depreciation.SalvageValue;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Asset depreciation calculated. Current value: ₱{depreciation.CurrentValue:N2}";
            return RedirectToAction(nameof(Index));
        }

        // ❌ Mark asset as "Cannot Be Repaired" → Write-off
        [HttpPost]
        public async Task<IActionResult> WriteOffAsset(int assetId, string reason)
        {
            var depreciation = await _context.Depreciations
                .Include(d => d.Asset)
                .FirstOrDefaultAsync(d => d.AssetID == assetId);

            if (depreciation == null)
                return NotFound();

            // 🔴 Write-off the asset
            depreciation.CannotBeRepaired = true;
            depreciation.WriteOffDate = DateTime.Now;
            depreciation.WriteOffReason = reason;
            depreciation.CurrentValue = 0m; // Full write-off
            depreciation.IsDisposed = true;
            depreciation.DisposalDate = DateOnly.FromDateTime(DateTime.Now);

            // Update asset status
            depreciation.Asset.Status = "Disposed";

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Asset '{depreciation.Asset.AssetName}' written off. Loss: ₱{depreciation.Asset.PurchaseCost:N2}";
            return RedirectToAction(nameof(Index));
        }

        // 📈 Depreciation Report
        public async Task<IActionResult> DepreciationReport()
        {
            var report = await _context.Depreciations
                .Include(d => d.Asset)
                .ToListAsync();

            // Calculate totals
            var totalOriginalValue = report.Sum(d => d.Asset?.PurchaseCost ?? 0);
            var totalCurrentValue = report.Sum(d => d.CurrentValue ?? 0);
            var totalDepreciation = totalOriginalValue - totalCurrentValue;

            ViewBag.TotalOriginalValue = totalOriginalValue;
            ViewBag.TotalCurrentValue = totalCurrentValue;
            ViewBag.TotalDepreciation = totalDepreciation;
            ViewBag.WriteOffsCount = report.Count(d => d.CannotBeRepaired);

            return View(report);
        }
    }
}