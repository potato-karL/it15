using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetManagementERP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin, Asset Manager,System Admin")]
    public class AssetsController : Controller
    {
        private readonly AssetManagementErpContext _context;

        public AssetsController(AssetManagementErpContext context)
        {
            _context = context;
        }

        // GET: Assets
        public async Task<IActionResult> Index()
        {
            var assets = await _context.Assets
                .Include(a => a.Po)
                .Include(a => a.Category)
                .Include(a => a.Department)
                .Include(a => a.Location)
                .Include(a => a.AssetAssignments)
                    .ThenInclude(aa => aa.Emp)
                .Where(a => a.IsArchived == false)
                .ToListAsync();

            return View(assets);
        }

        // GET: Assets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var asset = await _context.Assets
                .Include(a => a.Po)
                .Include(a => a.Category)
                .Include(a => a.Department)
                .Include(a => a.Location)
                .FirstOrDefaultAsync(m => m.AssetID == id);

            if (asset == null) return NotFound();

            return View(asset);
        }

        // GET: Assets/Create
        public IActionResult Create()
        {
            // Populate the Dropdowns
            PopulateDropDowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AssetID,PO_ID,AssetTag,AssetName,CategoryID,DeptID,LocationID,PurchaseCost,PurchaseDate,WarrantyExpiry,Status")] Asset asset)
        {
            if (ModelState.IsValid)
            {
                _context.Add(asset);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            PopulateDropDowns(asset);
            return View(asset);
        }

        // GET: Assets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var asset = await _context.Assets.FindAsync(id);
            if (asset == null) return NotFound();

            PopulateDropDowns(asset);
            return View(asset);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AssetID,PO_ID,AssetTag,AssetName,CategoryID,DeptID,LocationID,PurchaseCost,PurchaseDate,WarrantyExpiry,Status")] Asset asset)
        {
            if (id != asset.AssetID) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(asset);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AssetExists(asset.AssetID)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            PopulateDropDowns(asset);
            return View(asset);
        }

        // POST: Assets/Archive/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Archive(int id)
        {
            var asset = await _context.Assets.FindAsync(id);
            if (asset != null)
            {
                asset.IsArchived = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // Helper Method to keep the code clean
        private void PopulateDropDowns(Asset asset = null)
        {
            ViewData["PO_ID"] = new SelectList(_context.PurchaseOrders, "PO_ID", "PO_ID", asset?.PO_ID);
            ViewData["CategoryID"] = new SelectList(_context.Categories.Where(c => !c.IsArchived), "CategoryID", "CategoryName", asset?.CategoryID);
            ViewData["DeptID"] = new SelectList(_context.Departments.Where(d => !d.IsArchived), "DeptID", "DeptName", asset?.DeptID);
            ViewData["LocationID"] = new SelectList(_context.Locations.Where(l => !l.IsArchived), "LocationID", "LocationName", asset?.LocationID);
        }

        private bool AssetExists(int id)
        {
            return _context.Assets.Any(e => e.AssetID == id);
        }
    }
}