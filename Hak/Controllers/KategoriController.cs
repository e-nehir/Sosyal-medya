using hak_bill.Absract;
using hak_Model.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static hak_Model.Data.Enum;

namespace Sosyal.Controllers
{
    public class KategoriController : Controller
    {
        IUnitOfWork service;
        private readonly IHttpContextAccessor _accessor;
        public KategoriController(IUnitOfWork _service, IHttpContextAccessor accessor)
        {
            service = _service;
            _accessor = accessor;
        }
        public ActionResult Index()
        {
            var result = service.Kategoris.GetAll();
            ViewBag.KategoriList = result.Data;
            ViewBag.kategoriSayisi = result.Data.Count;
            return View(result.Data);
        }
        public IActionResult Listele()
        {
            // Oturumdan kullanıcıyı al  
            var user = _accessor.HttpContext.Session.GetObject<User>("lgnUser");
            if (user == null || user.yetkiler != yetki.admin) // Enum.yetki'ye doğru erişim sağlandı  
            {
                // Yetkisi yoksa ana sayfaya veya hata sayfasına yönlendir  
                return RedirectToAction("Login", "Home");
            }

            var result = service.Kategoris.GetAll();
            ViewBag.KategoriList = result.Data;
            ViewBag.kategoriSayisi = result.Data.Count;
            return View(result.Data);
        }
        // GET: KategoriController/Details/5
        public ActionResult Details(int id)
        {
            var sonuc = service.Kategoris.GetById(id).Data;
            return View(sonuc);
        }

        // GET: KategoriController/Create
        [HttpGet]
        public ActionResult Create()
        {
            var list = service.Kategoris.GetAll(x => !x.AktifMi).Data;
            ViewBag.THBransList = list;
            return View();
        }

        // POST: KategoriController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SMQuestionPlatform model)
        {
            try
            {
                model.KTarih = DateTime.Now;
                model.AktifMi = true;
                service.Kategoris.Add(model);
                var result = service.SaveChanges();
                TempData["Mesaj"] = result.BasariliMi ? "Kayıt Eklendi." : result.Mesaj;
                return RedirectToAction(nameof(Listele));
            }

            catch
            {

                return RedirectToAction(nameof(Index));
            }
        }

        // GET: KategoriController/Edit/5
        [HttpGet]
        public ActionResult Edit(int id)
        {
           
            var AgResult = service.Kategoris.GetById(id);
            if (!AgResult.BasariliMi || AgResult.Data == null)
            {
                return NotFound();
            }
            var kullanici = AgResult.Data;
            kullanici.DTarih = DateTime.Now; // Set DTarih to current date and time
            kullanici.AktifMi = true; // Ensure SilinsinMi is false for updates
          
            return View(AgResult);
        }

        // POST: KategoriController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SMQuestionPlatform model,int id)
        {
            try
            {
                var kullaniciResult = service.Kategoris.GetById(id);
                if (!kullaniciResult.BasariliMi || kullaniciResult.Data == null)
                {
                    return NotFound();
                }
                var kullanici = kullaniciResult.Data;
                kullanici.DTarih = DateTime.Now; // Set DTarih to current date and time
                kullanici.AktifMi = true; // Ensure SilinsinMi is false for updates
                kullanici.PlatformName = model.PlatformName;
               service.Kategoris.Update(model);
                var result = service.SaveChanges();
                TempData["Mesaj"] = result.BasariliMi ? "Kayıt Düzeldi." : result.Mesaj;
                return RedirectToAction(nameof(Listele));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: KategoriController/Delete/5
        public ActionResult Delete(int id)
        {
            var sonuc = service.Kategoris.Delete(id).Data;
            return View(sonuc);
        }

        // POST: KategoriController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, SMQuestionPlatform model)
        {
            try
            {
                var sonuc = service.Kategoris.GetById(id).Data;
                if (sonuc == null)
                {
                    TempData["Mesaj"] = "Kategori bulunamadı.";
                    return RedirectToAction(nameof(Listele));
                }
                var silmeSonucu = service.Kategoris.Delete(id);
                TempData["Mesaj"] = silmeSonucu.BasariliMi ? "Kayıt Silindi." : silmeSonucu.Mesaj;
                var result = service.SaveChanges();
                TempData["Mesaj"] = result.BasariliMi ? "Kayıt Silindi." : result.Mesaj;
                return RedirectToAction(nameof(Listele));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
