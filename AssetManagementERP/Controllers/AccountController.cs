using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagementERP.Controllers
{
    [Authorize(Roles = "SuperAdmin,System Admin")] 
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            // For Demo/Screenshot purposes, just redirect to Dashboard
            return RedirectToAction("Index", "Home");
        }
    }
}