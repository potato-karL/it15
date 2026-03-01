using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementERP.Controllers // Ensure this matches your project name
{
    [Authorize(Roles = "SuperAdmin, System Admin, Asset Manager, Department Head")]
    public class ReportsController : Controller
    {
        public IActionResult Index()
        {
            // This tells the app to load Views/Categories/Index.cshtml
            return View();
        }
    }
}