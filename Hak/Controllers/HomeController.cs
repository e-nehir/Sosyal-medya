using Hak.Filter;
using Hak.Models;
using hak_bill.Absract;
using hak_dal.concoret;
using hak_Model.Data;
using Microsoft.AspNetCore.Mvc;
using Sosyal.Models;
using System.Diagnostics;
using System.Security.Cryptography;
using static hak_Model.Data.Enum;

namespace Sosyal.Controllers
{
    public class HomeController : Controller
    {     

        IUnitOfWork service;
        private readonly IHttpContextAccessor accessor;
        public HomeController(IUnitOfWork _service, IHttpContextAccessor _accessor)
        {
            service = _service;
            accessor = _accessor;
        }

        SosyalDb db = new SosyalDb();
        [LoginFilter]
        public IActionResult Index()
        {
            @ViewData["Title"]= "Sorular";
            var satis = db.kategoriler.Count();
            ViewBag.kategoriSayisi = satis;
            var urun = db.kullanicilar.Count();
            ViewBag.KullaniciSayisi = urun;
            var soru= db.sorular.Count();
            ViewBag.SoruList = soru;
            var tip = db.tipler.Count();
            ViewBag.TipSayisi = tip;
            return View();
        }

       
        public IActionResult Register()
        {
            User loginUser = accessor.HttpContext.Session.GetObject<User>("lgnUser");
            if (loginUser != null)
            {
                return RedirectToAction("Login", "Home");
            }
           return View();
        }



        [HttpPost]
        public IActionResult Register(KayitModel model)
        {
            User loginUser = accessor.HttpContext.Session.GetObject<User>("lgnUser");
            if (loginUser != null)
            {
                return RedirectToAction("Index", "Home");
            }
            if (!ModelState.IsValid)
                return View(model);
            var existingUser = service.kullanicis.GetAll(u => u.EMail == model.EMail).Data?.FirstOrDefault();
            if (existingUser != null)
            {
                ModelState.AddModelError("", "Bu e-posta zaten kayıtlı.");
                return View(model);
            }
            
           var addResult = service.kullanicis.Add(new User { Name = model.Name, EMail = model.EMail, Password = model.Password, KTarih = DateTime.Now, AktifMi = true, yetkiler = model.yetkiler });
           //if(model.yetkiler==null)
           // {
           //     model.yetkiler = yetki.kullanici; // Varsayılan yetkiyi belirleyin
           // }
          
            if (addResult.BasariliMi)
            {
                return RedirectToAction(nameof(Login));
            }
            else
            {
                // Handle error (e.g., show error message to user)    
                return View(model);
            }
        }

        public IActionResult Login()
        {
            User loginUser = accessor.HttpContext.Session.GetObject<User>("lgnUser");
            if (loginUser != null)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }


        [HttpPost]
        public IActionResult Login(GirisModel model)
        {
            //if (!ModelState.IsValid)
            //    return View(model);

            var user = service.kullanicis.GetAll(u => u.EMail == model.EMail && u.Password== model.Password).Data?.FirstOrDefault();
            if (user != null)
            {
                accessor.HttpContext.Session.SetObject<User>("lgnUser", user);
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ModelState.AddModelError("", "E-posta veya şifre hatalı.");
                return View(model);
            }
        }



        public IActionResult Logout()
        {
            if (accessor.HttpContext?.Session != null) // Null kontrolü eklendi  
            {
                accessor.HttpContext.Session.Remove("lgnUser");
                accessor.HttpContext.Session.Clear();
            }
            return RedirectToAction("Login", "Home");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }
}
