using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DMGOTRAVEL.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class AdminPanelController : Controller
{
    public IActionResult Index()
    {
        ViewBag.UserName = User.Identity?.Name;
        return View();
    }
}
