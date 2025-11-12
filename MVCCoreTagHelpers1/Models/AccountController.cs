using Microsoft.AspNetCore.Mvc;

namespace MVCCoreTagHelpers1.Models
{
    [Route("[controller]")]
    public class AccountController : Controller
    {

        public IActionResult Login()
        {
            return View();
        }
        [Route("/Account/Index")]
        public ViewResult Index()
        {
            return View();
        }
        [Route("/Account/Register")]
        public ViewResult Register()
        {
            return View();
        }
    }

}
