using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AssetManagementERP.Models;
using Microsoft.AspNetCore.Authorization;

namespace AssetManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin, Procurement Officer, System Admin")]
    public class PurchaseOrdersController : Controller
    {
        private readonly AssetManagementErpContext _context;

        public PurchaseOrdersController(AssetManagementErpContext context)
        {
            _context = context;
        }

        // GET: PurchaseOrders
        public async Task<IActionResult> Index()
        {
            var assetManagementErpContext = _context.PurchaseOrders.Include(p => p.Vendor);
            return View(await assetManagementErpContext.ToListAsync());
        }

        // GET: PurchaseOrders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var purchaseOrder = await _context.PurchaseOrders
                .Include(p => p.Vendor)
                .FirstOrDefaultAsync(m => m.PO_ID == id);
            if (purchaseOrder == null)
            {
                return NotFound();
            }

            return View(purchaseOrder);
        }

        // GET: PurchaseOrders/Create
        public IActionResult Create()
        {
            // THIS is the missing line! It gets the Vendors and puts them in the ViewBag
            ViewData["VendorID"] = new SelectList(_context.Vendors, "VendorID", "VendorName");

            return View();
        }

        // POST: PurchaseOrders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PoID,VendorID,OrderDate,TotalCost,Status")] PurchaseOrder purchaseOrder)
        {
            if (ModelState.IsValid)
            {
                _context.Add(purchaseOrder);
                await _context.SaveChangesAsync();
                
                TempData["SuccessMessage"] = $"✅ Purchase Order #{purchaseOrder.PO_ID} has been created successfully.";
                    return RedirectToAction(nameof(Index));
            }
            ViewData["VendorID"] = new SelectList(_context.Vendors, "VendorID", "VendorName", purchaseOrder.VendorID); return View(purchaseOrder);
        }

        // GET: PurchaseOrders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var purchaseOrder = await _context.PurchaseOrders.FindAsync(id);
            if (purchaseOrder == null)
            {
                return NotFound();
            }
            ViewData["VendorID"] = new SelectList(_context.Vendors, "VendorID", "VendorID", purchaseOrder.VendorID);
            return View(purchaseOrder);
        }

        // POST: PurchaseOrders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PoID,VendorID,OrderDate,TotalCost,Status")] PurchaseOrder purchaseOrder)
        {
            if (id != purchaseOrder.PO_ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(purchaseOrder);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PurchaseOrderExists(purchaseOrder.PO_ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["VendorID"] = new SelectList(_context.Vendors, "VendorID", "VendorID", purchaseOrder.VendorID);
            return View(purchaseOrder);
        }

        // GET: PurchaseOrders/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var purchaseOrder = await _context.PurchaseOrders
                .Include(p => p.Vendor)
                .FirstOrDefaultAsync(m => m.PO_ID == id);
            if (purchaseOrder == null)
            {
                return NotFound();
            }

            return View(purchaseOrder);
        }

        // POST: PurchaseOrders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var purchaseOrder = await _context.PurchaseOrders.FindAsync(id);
            if (purchaseOrder != null)
            {
                _context.PurchaseOrders.Remove(purchaseOrder);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PurchaseOrderExists(int id)
        {
            return _context.PurchaseOrders.Any(e => e.PO_ID == id);
        }

        // POST: PurchaseOrders/ReceiveOrder/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReceiveOrder(int id, int receivedQuantity)
        {
            var purchaseOrder = await _context.PurchaseOrders
                .Include(p => p.Assets)
                .FirstOrDefaultAsync(p => p.PO_ID == id);

            if (purchaseOrder == null)
                return NotFound();

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    // 1️⃣ Update PO status
                    purchaseOrder.Status = "Received";
                    purchaseOrder.ReceivedDate = DateTime.Now;
                    purchaseOrder.ReceivedQuantity = receivedQuantity;

                    // 2️⃣ Create new Asset records for received items
                    for (int i = 0; i < receivedQuantity; i++)
                    {
                        var newAsset = new Asset
                        {
                            AssetName = purchaseOrder.Assets.First().AssetName, // Use first as template
                            AssetTag = $"TAG-{DateTime.Now.Ticks}-{i}",
                            PurchaseCost = (purchaseOrder.TotalCost ?? 0) / receivedQuantity,
                            PurchaseDate = DateOnly.FromDateTime(DateTime.Now),
                            Status = "In Stock",
                            CategoryID = purchaseOrder.Assets.First().CategoryID,
                            DeptID = purchaseOrder.Assets.First().DeptID,
                            LocationID = purchaseOrder.Assets.First().LocationID
                        };
                        _context.Assets.Add(newAsset);
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["SuccessMessage"] = $"Purchase order received with {receivedQuantity} items.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    TempData["ErrorMessage"] = "Error processing receipt: " + ex.Message;
                    return RedirectToAction(nameof(Index));
                }
            }
        }

        // 🔄 GET: Show form to create PO from an approved request
        [Authorize(Roles = "Procurement Officer,System Admin")]
        public async Task<IActionResult> CreateFromRequest(int requestId)
        {
            var request = await _context.AssetRequests.FindAsync(requestId);
            if (request == null || request.Status != "Approved")
                return BadRequest("Request must be approved first.");

            // Pre-populate the form with request details
            var po = new PurchaseOrder
            {
                OrderDate = DateOnly.FromDateTime(DateTime.Now),            
                Status = "Pending"
            };

            ViewBag.RequestId = requestId;
            ViewBag.RequestDetails = $"{request.ItemRequested} - {request.Justification}";
            ViewData["VendorID"] = new SelectList(_context.Vendors, "VendorID", "VendorName");

            return View("Create", po);
        }

        // 📝 POST: Create Purchase Order from approved request
        [HttpPost]
        [Authorize(Roles = "Procurement Officer,System Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFromRequest(int requestId, [Bind("VendorID,OrderDate,TotalCost,Status")] PurchaseOrder purchaseOrder)
        {
            var request = await _context.AssetRequests.FindAsync(requestId);
            if (request == null || request.Status != "Approved")
                return BadRequest("Invalid or unapproved request.");

            if (ModelState.IsValid)
            {
                purchaseOrder.Status = "Pending";
                purchaseOrder.OrderDate = DateOnly.FromDateTime(DateTime.Now);

                _context.Add(purchaseOrder);
                await _context.SaveChangesAsync();

                // Update request status to show PO was created
                request.Status = "PO Created";
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Purchase Order #{purchaseOrder.PO_ID} created for '{request.ItemRequested}'";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RequestId = requestId;
            ViewData["VendorID"] = new SelectList(_context.Vendors, "VendorID", "VendorName", purchaseOrder.VendorID);
            return View("Create", purchaseOrder);
        }
    }
}
