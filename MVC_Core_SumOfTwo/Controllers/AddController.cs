using Microsoft.AspNetCore.Mvc;
using MVC_Core_SumOfTwo.Models;

namespace MVC_Core_SumOfTwo.Controllers
{
    public class AddController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(AddModel am)
        {
            am.result=am.firstNum+am.secondNum;
            return View(am);
        }
    }
}
