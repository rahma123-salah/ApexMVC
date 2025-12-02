using Microsoft.AspNetCore.Mvc;

namespace Apex.Web.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
