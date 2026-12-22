using Microsoft.AspNetCore.Mvc;
namespace MvcMovie_Core.Controllers;
public class HomeController : Controller
{
    public IActionResult Index()=>RedirectToAction("Index","Movies");
    public IActionResult Error()=>View();
}
