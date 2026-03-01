using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AssetManagementERP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin, System Admin")]
    public class EmployeesController : Controller
    {
        private readonly AssetManagementErpContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EmployeesController(AssetManagementErpContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Employees
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
                .Include(e => e.Dept)
                .Where(e => e.IsArchived == false)
                .ToListAsync();

            return View(employees);
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            // 1. List of Departments for the Dropdown (Only active ones!)
            var departments = _context.Departments
                .Where(d => d.IsArchived == false)
                .Select(d => new SelectListItem
                {
                    Value = d.DeptID.ToString(),
                    Text = d.DeptName ?? "Unnamed Dept"
                })
                .ToList();

            ViewBag.DepartmentList = departments;

            // 2. Roles for the Dropdown (Based on current user's permissions)
            var allowedRoles = new List<string>();

            if (User.IsInRole("SuperAdmin"))
            {
                allowedRoles = new List<string> { "System Admin", "Admin", "Asset Manager", "Department Head", "Procurement Officer", "Employee", "Client" };
            }
            else if (User.IsInRole("Admin") || User.IsInRole("System Admin"))
            {
                allowedRoles = new List<string> { "Asset Manager", "Department Head", "Procurement Officer", "Employee", "Client" };
            }
            else
            {
                allowedRoles = new List<string> { "Employee" };
            }

            var roles = allowedRoles.Select(r => new SelectListItem { Value = r, Text = r }).ToList();
            ViewBag.RoleList = roles;

            return View(new EmployeeRegistrationViewModel());
        }

        // POST: Employees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeRegistrationViewModel model)
        {
            // 1. If the form is completely valid, try to save
            if (ModelState.IsValid)
            {
                var user = new IdentityUser { UserName = model.Email, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, model.SelectedRole);

                    var employee = new Employee
                    {
                        FirstName = model.FirstName,
                        MiddleName = model.MiddleName,
                        LastName = model.LastName,
                        EmpNumber = model.EmpNumber,
                        Position = model.Position,
                        DeptID = model.DeptID,
                        IsArchived = false,
                        UserID = user.Id, 
                    };

                    _context.Employees.Add(employee);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            var departments = _context.Departments.Where(d => d.IsArchived == false).ToList();
            ViewBag.DepartmentList = new SelectList(departments, "DeptID", "DeptName", model.DeptID);

            var allowedRoles = new List<string>();

            if (User.IsInRole("SuperAdmin"))
            {
                allowedRoles = new List<string>
                {
                    "System Admin", "Admin", "Asset Manager", "Department Head",
                    "Procurement Officer", "Employee", "Client"
                };
            }
            else if (User.IsInRole("Admin") || User.IsInRole("System Admin"))
            {
                allowedRoles = new List<string>
                {
                    "Asset Manager", "Department Head", "Procurement Officer", "Employee", "Client"
                };
            }
            else
            {
                allowedRoles = new List<string> { "Employee" };
            }

            ViewBag.RoleList = new SelectList(allowedRoles, model.SelectedRole);

            return View(model);
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return NotFound();

            // Load the dropdown, pre-selecting the employee's current department
            ViewData["DeptID"] = new SelectList(_context.Departments.Where(d => !d.IsArchived), "DeptID", "DeptName", employee.DeptID);
            return View(employee);
        }

        // POST: Employees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.EmpID) return NotFound();

            ModelState.Remove("Dept");
            ModelState.Remove("User");
            ModelState.Remove("AssetAssignments");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Employees.Any(e => e.EmpID == employee.EmpID)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            // If it fails, reload the dropdown
            ViewData["DeptID"] = new SelectList(_context.Departments.Where(d => !d.IsArchived), "DeptID", "DeptName", employee.DeptID);
            return View(employee);
        }

        // Archive: Hide from the main list but keep the data intact
        [HttpPost]
        public async Task<IActionResult> Archive(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                employee.IsArchived = true;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee moved to archive.";
            }
            return RedirectToAction(nameof(Index));
        }

        // Restore: Bring them back to the main list
        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                employee.IsArchived = false;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee restored successfully!";
            }
            return RedirectToAction("ArchivedList");
        }

        // Archived List: A separate view to manage archived employees
        public async Task<IActionResult> ArchivedList()
        {
            var archivedEmployees = await _context.Employees
                .Include(e => e.Dept)
                .Where(e => e.IsArchived == true)
                .ToListAsync();
            return View(archivedEmployees);
        }
    }
}