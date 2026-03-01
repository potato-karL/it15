using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AssetManagementERP.Controllers 
{
    [Authorize(Roles = "SuperAdmin, Asset Manager, System Admin")]
    public class MaintenanceController : Controller
    {
        
        public IActionResult Index()
        {
            
            return View();
        }
    }
}