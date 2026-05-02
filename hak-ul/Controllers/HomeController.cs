using hak_bill.Absract;
using hak_ul.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace hak_ul.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUnicOfWork service;

        public HomeController(IUnicOfWork _service)
        {
            service = _service;
        }

        public IActionResult Index()
        {
            return View();
            //var sonuc = service.videolar.GetAll();
            //return View(sonuc);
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
    }
}
