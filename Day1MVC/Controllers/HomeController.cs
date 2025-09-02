using System.Diagnostics;
using Day1MVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace Day1MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public string ViewResult { get; private set; }

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


      //public IActionResult showMix(int id)
      //  {
      //      if(id %2==0)
      //      {
      //          ViewResult result = new ViewResult();
      //          ViewResult = "View1";
      //          return result;
      //      }
      //      else
      //      {
      //          ContentResult result = new ContentResult();
      //          result.Content = "This is an odd number";
      //          return result;
      //      }
      //  }
    }
}
