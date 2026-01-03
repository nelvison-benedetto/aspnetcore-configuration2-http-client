using Microsoft.AspNetCore.Mvc;

namespace _9_aspnetcore_configuration2_http_client.Controllers;

public class HomeController : Controller
{
    public HomeController()
    {
        
    }
    [Route("/")]
    public IActionResult Index()
    {
        return View();
    }
}
