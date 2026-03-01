using Microsoft.EntityFrameworkCore;
using AssetManagementERP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "SuperAdmin, System Admin")]
public class ArchiveController : Controller
{
    private readonly AssetManagementErpContext _context;

    public ArchiveController(AssetManagementErpContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var viewModel = new MasterArchiveViewModel
        {
            ArchivedEmployees = await _context.Employees.Include(e => e.Dept).Where(e => e.IsArchived).ToListAsync(),
            ArchivedAssets = await _context.Assets.Include(a => a.Category).Where(a => a.IsArchived).ToListAsync(),
            ArchivedDepartments = await _context.Departments.Where(d => d.IsArchived).ToListAsync()
        };
        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> RestoreEmployee(int id)
    {
        var item = await _context.Employees.FindAsync(id);
        if (item != null) { item.IsArchived = false; await _context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> RestoreAsset(int id)
    {
        var item = await _context.Assets.FindAsync(id);
        if (item != null) { item.IsArchived = false; await _context.SaveChangesAsync(); }
        return RedirectToAction(nameof(Index));
    }
}