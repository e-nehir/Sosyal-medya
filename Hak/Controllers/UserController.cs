using hak_bill.Absract;
using hak_Model.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using static hak_Model.Data.Enum;
using Enum = hak_Model.Data.Enum;
namespace Sosyal.Controllers
{
    public class UserController : Controller
    {
        IUnitOfWork service;
        private readonly IHttpContextAccessor _accessor;
        public UserController(IUnitOfWork _service, IHttpContextAccessor accessor)
        {
            service = _service;
            _accessor = accessor;
        }
        // GET: UserController
        public ActionResult Index()
        {
            return View();
        }
        public IActionResult Listele()
        {
            var user = _accessor.HttpContext.Session.GetObject<User>("lgnUser");
            if (user == null || user.yetkiler != yetki.admin) // Enum.yetki'ye doğru erişim sağlandı  
            {
                // Yetkisi yoksa ana sayfaya veya hata sayfasına yönlendir  
                return RedirectToAction("Login", "Home");
            }
            ViewBag.yetkiList = System.Enum.GetValues(typeof(Enum.yetki))
               .Cast<Enum.yetki>()
               .Select(y => new SelectListItem
               {
                   Value = ((int)y).ToString(),
                   Text = y.ToString()
               }).ToList();



            var result = service.kullanicis.GetAll();
            ViewBag.KullaniciList = result.Data;
            ViewBag.kullaniciSayisi = result.Data.Count;
            return View(result.Data);
          
        }
        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            var kullaniciResult = service.kullanicis.GetById(id);
            if (!kullaniciResult.BasariliMi || kullaniciResult.Data == null)
            {
                return NotFound();
            }
            var kullanici = kullaniciResult.Data;
            ViewBag.Kullanici = kullanici;

            return View();
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            var kullaniciList = service.kullanicis.GetAll(x => !x.AktifMi).Data;
            ViewBag.KullaniciList = kullaniciList;

            // Fix: Removed the problematic line since 'yetkiler' is not defined in IUnitOfWork.  
            // If 'yetkiler' is required, ensure it is added to the IUnitOfWork interface and implemented.  

            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User model)
        {
            try
            {
                model.KTarih = DateTime.Now; // Set KTarih to current date and time  
                model.AktifMi = true; // Set SilinsinMi to false for new users@using hak_Model.Data


                {
                    // Fix for CS0117: 'Enum' does not contain a definition for 'GetValues'  
                    // Replace the problematic line with the correct usage of System.Enum.GetValues  

                    {
                        // Replace the problematic line with the correct usage of System.Enum.GetValues  
                        ViewBag.yetkiList = System.Enum.GetValues(typeof(Enum.yetki))
                .Cast<Enum.yetki>()
                .Select(y => new SelectListItem
                {
                    Value = ((int)y).ToString(),
                    Text = y.ToString()
                }).ToList();
                    }
                }

                //  model.yetkiler = Enum.yetki.kullanici; // Assign a default user role (e.g., 'kullanici')  
                var result = service.kullanicis.Add(model);
                TempData["Mesaj"] = result.BasariliMi ? "Kullanıcı Eklendi." : result.Mesaj;
                var saveResult = service.SaveChanges();
                TempData["Mesaj"] = saveResult.BasariliMi ? "Kullanıcı kaydı başarılı." : saveResult.Mesaj;
                if (!saveResult.BasariliMi)
                {
                    ModelState.AddModelError("", saveResult.Mesaj);
                    return View(model);
                }
                return RedirectToAction(nameof(Listele));
            }
            catch
            {
                return RedirectToAction(nameof(Create));
            }
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            var kullaniciResult = service.kullanicis.GetById(id);
            if (!kullaniciResult.BasariliMi || kullaniciResult.Data == null)
            {
                return NotFound();
            }
            {
                ViewBag.yetkiList = System.Enum.GetValues(typeof(Enum.yetki))
               .Cast<Enum.yetki>()
               .Select(y => new SelectListItem
               {
                   Value = ((int)y).ToString(),
                   Text = y.ToString()
               }).ToList();

            }
            var kullanici = kullaniciResult.Data;
            kullanici.DTarih = DateTime.Now; // Set DTarih to current date and time
          // Ensure SilinsinMi is false for updates
           
            return View(kullanici);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, User model)
        {
            try
            {
                var kullaniciResult = service.kullanicis.GetById(id);
                if (!kullaniciResult.BasariliMi || kullaniciResult.Data == null)
                {
                    return NotFound();
                }
                var kullanici = kullaniciResult.Data;
                kullanici.DTarih = DateTime.Now; // Set DTarih to current date and time
                kullanici.AktifMi = true; // Ensure SilinsinMi is false for updates

                kullanici.Name = model.Name;
                kullanici.Password = model.Password;
                kullanici.EMail = model.EMail;
                kullanici.yetkiler = model.yetkiler; // Update yetkiler with the selected value



                {
                    ViewBag.yetkiList = System.Enum.GetValues(typeof(Enum.yetki))
                   .Cast<Enum.yetki>()
                   .Select(y => new SelectListItem
                   {
                       Value = ((int)y).ToString(),
                       Text = y.ToString()
                   }).ToList();

                }
               
               //ViewBag.yetkiList = new SelectList("Value", "Text");

                service.kullanicis.Update(model);
                var result = service.SaveChanges();
                TempData["Mesaj"] = result.BasariliMi ? "Kayıt Düzeldi." : result.Mesaj;
                return RedirectToAction(nameof(Listele));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
          
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            var kullaniciResult = service.kullanicis.GetById(id);
            return View();
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, User model)
        {
            try
            {
                var kullaniciResult = service.kullanicis.GetById(id);
                if (!kullaniciResult.BasariliMi || kullaniciResult.Data == null)
                {
                    return NotFound();
                }
                var kullanici = kullaniciResult.Data;
                kullanici.AktifMi = false; // Set SilinsinMi to true for soft delete
                var result = service.kullanicis.Delete(id);
                TempData["Mesaj"] = result.BasariliMi ? "Kullanıcı silindi." : result.Mesaj;
                var saveResult = service.SaveChanges();
                TempData["Mesaj"] = saveResult.BasariliMi ? "Kullanıcı silme işlemi başarılı." : saveResult.Mesaj;
                if (!saveResult.BasariliMi)
                {
                    ModelState.AddModelError("", saveResult.Mesaj);
                    return View(model);
                }

                return RedirectToAction(nameof(Listele));
            }
            catch
            {
                return RedirectToAction(nameof(Delete));
            }
        }
    }
}
