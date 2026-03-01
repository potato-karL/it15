using System.Linq;
using System.Threading.Tasks;
using AssetManagementERP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin, System Admin, Asset Manager")]
    public class AssetAssignmentsController : Controller
    {
        private readonly AssetManagementErpContext _context;

        public AssetAssignmentsController(AssetManagementErpContext context)
        {
            _context = context;
        }

        // GET: AssetAssignments
        public async Task<IActionResult> Index()
        {
            // Fetch assignments that are NOT archived
            // Include Asset and Emp so your view can display their names
            var activeAssignments = await _context.AssetAssignments
                .Include(a => a.Asset)
                .Include(a => a.Emp)
                .Where(a => a.IsArchived == false)
                .OrderByDescending(a => a.AssignedDate) // Newest assignments first
                .ToListAsync();

            return View(activeAssignments);
        }

        // POST: AssetAssignments/Archive/5
        // This acts as a "Return Asset" button
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Archive(int id)
        {
            var assignment = await _context.AssetAssignments
                .Include(a => a.Asset)
                .FirstOrDefaultAsync(a => a.AssignmentID == id);

            if (assignment == null)
                return NotFound();

            assignment.IsArchived = true;
            assignment.ReturnDate = DateOnly.FromDateTime(DateTime.Now);

            // 🔑 Return asset to "Available" status
            if (assignment.Asset != null)
            {
                assignment.Asset.Status = "Available";
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Asset successfully returned.";
            return RedirectToAction(nameof(Index));
        }

        // GET: AssetAssignments/Create
        public IActionResult Create()
        {
            // 1. Get a list of active Employees for the dropdown
            // (Assuming your Employee model is called 'Employee' or 'Emp' and has 'EmpID' and 'LastName')
            ViewData["EmpID"] = new SelectList(_context.Employees.Where(e => e.IsArchived == false), "EmpID", "LastName");

            // 2. Get a list of active Assets for the dropdown
            // Include Department info for filtering purposes
            ViewData["AssetID"] = new SelectList(
                _context.Assets
                    .Include(a => a.Department)
                    .Where(a => a.IsArchived == false && a.Status == "Available")
                    .OrderBy(a => a.AssetName),
                "AssetID",
                "AssetName"
            );

            return View();
        }

        // POST: AssetAssignments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AssetAssignment assetAssignment)
        {
            ModelState.Remove("Asset");
            ModelState.Remove("Emp");

            // 🔑 VALIDATION: Ensure employee belongs to asset's department
            var asset = await _context.Assets.Include(a => a.Department).FirstOrDefaultAsync(a => a.AssetID == assetAssignment.AssetID);
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.EmpID == assetAssignment.EmpID);

            if (asset == null)
            {
                ModelState.AddModelError("AssetID", "Selected asset not found.");
                ViewData["EmpID"] = new SelectList(_context.Employees.Where(e => e.IsArchived == false), "EmpID", "LastName", assetAssignment.EmpID);
                ViewData["AssetID"] = new SelectList(_context.Assets.Where(a => a.IsArchived == false), "AssetID", "AssetName", assetAssignment.AssetID);
                return View(assetAssignment);
            }

            if (employee == null)
            {
                ModelState.AddModelError("EmpID", "Selected employee not found.");
                ViewData["EmpID"] = new SelectList(_context.Employees.Where(e => e.IsArchived == false), "EmpID", "LastName", assetAssignment.EmpID);
                ViewData["AssetID"] = new SelectList(_context.Assets.Where(a => a.IsArchived == false), "AssetID", "AssetName", assetAssignment.AssetID);
                return View(assetAssignment);
            }

            // 🔑 Check if employee's department matches asset's department
            if (asset.DeptID != employee.DeptID)
            {
                ModelState.AddModelError("EmpID", $"Employee must belong to the {asset.Department?.DeptName ?? "asset's"} department to be assigned this asset.");
                ViewData["EmpID"] = new SelectList(_context.Employees.Where(e => e.IsArchived == false), "EmpID", "LastName", assetAssignment.EmpID);
                ViewData["AssetID"] = new SelectList(_context.Assets.Where(a => a.IsArchived == false), "AssetID", "AssetName", assetAssignment.AssetID);
                return View(assetAssignment);
            }

            if (ModelState.IsValid)
            {
                assetAssignment.IsArchived = false;

                if (assetAssignment.AssignedDate == null || assetAssignment.AssignedDate == default(DateOnly))
                {
                    assetAssignment.AssignedDate = DateOnly.FromDateTime(DateTime.Now);
                }

                _context.Add(assetAssignment);
                
                // 🔑 Use the already-declared 'asset' variable (no duplicate declaration)
                if (asset != null)
                {
                    asset.Status = "Assigned";
                }

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Asset assigned successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["EmpID"] = new SelectList(_context.Employees.Where(e => e.IsArchived == false), "EmpID", "LastName", assetAssignment.EmpID);
            ViewData["AssetID"] = new SelectList(_context.Assets.Where(a => a.IsArchived == false), "AssetID", "AssetName", assetAssignment.AssetID);
            return View(assetAssignment);
        }

        // GET: AssetAssignments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var assignment = await _context.AssetAssignments
                .Include(a => a.Asset)
                .Include(a => a.Emp)
                .FirstOrDefaultAsync(a => a.AssignmentID == id);

            if (assignment == null)
                return NotFound();

            return View(assignment);
        }

        // GET: AssetAssignments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var assignment = await _context.AssetAssignments.FindAsync(id);
            if (assignment == null)
                return NotFound();

            // Populate dropdowns
            ViewData["EmpID"] = new SelectList(_context.Employees.Where(e => e.IsArchived == false), "EmpID", "LastName", assignment.EmpID);
            ViewData["AssetID"] = new SelectList(_context.Assets.Where(a => a.IsArchived == false), "AssetID", "AssetName", assignment.AssetID);

            return View(assignment);
        }

        // POST: AssetAssignments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AssetAssignment assetAssignment)
        {
            if (id != assetAssignment.AssignmentID)
                return NotFound();

            // Remove validation for navigation properties
            ModelState.Remove("Asset");
            ModelState.Remove("Emp");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(assetAssignment);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    return NotFound();
                }
            }

            // If validation fails, reload dropdowns
            ViewData["EmpID"] = new SelectList(_context.Employees.Where(e => e.IsArchived == false), "EmpID", "LastName", assetAssignment.EmpID);
            ViewData["AssetID"] = new SelectList(_context.Assets.Where(a => a.IsArchived == false), "AssetID", "AssetName", assetAssignment.AssetID);

            return View(assetAssignment);
        }

        // GET: AssetAssignments/GetEmployeesByAsset/5
        // This API endpoint filters employees by the asset's department
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetEmployeesByAsset(int assetId)
        {
            try
            {
                var asset = await _context.Assets
                    .Include(a => a.Department)
                    .FirstOrDefaultAsync(a => a.AssetID == assetId);

                if (asset == null)
                {
                    return Json(new { success = false, message = "Asset not found" });
                }

                // Get employees from the SAME department as the asset
                var employees = await _context.Employees
                    .Where(e => e.DeptID == asset.DeptID && e.IsArchived == false)
                    .OrderBy(e => e.LastName)
                    .ThenBy(e => e.FirstName)
                    .Select(e => new
                    {
                        id = e.EmpID,
                        firstName = e.FirstName,
                        lastName = e.LastName,
                        empNumber = e.EmpNumber,
                        position = e.Position
                    })
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    departmentName = asset.Department?.DeptName ?? "Unknown",
                    employees = employees
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetEmployeesByAsset: {ex.Message}");
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
    }
}