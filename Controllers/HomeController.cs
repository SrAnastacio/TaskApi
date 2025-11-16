using Microsoft.AspNetCore.Mvc;

namespace TaskApi.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
