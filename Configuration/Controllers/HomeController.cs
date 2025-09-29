using Configuration.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Configuration.Controllers
{
    public class HomeController : Controller
    {
        private readonly SocialMediaLinksOptions _socialMediaLinksOptions;
        public HomeController(IOptions<SocialMediaLinksOptions> socialMediaLinksOptions)
        {
            _socialMediaLinksOptions = socialMediaLinksOptions.Value;
        }

        [HttpGet("/")]
        public IActionResult Index()
        {
            ViewBag.Facebook = _socialMediaLinksOptions.Facebook;
            ViewBag.Instagram = _socialMediaLinksOptions.Instagram;
            ViewBag.Twitter = _socialMediaLinksOptions.Twitter;
            ViewBag.Youtube = _socialMediaLinksOptions.Youtube;

            return View();
        }
    }
}
