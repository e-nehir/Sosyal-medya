using hak_bill.Absract;
using hak_Model.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static hak_Model.Data.Enum;

namespace Sosyal.Controllers
{
    public class TypesController : Controller
    {
        IUnitOfWork service;
        private readonly IHttpContextAccessor _accessor;
        public TypesController(IUnitOfWork _service, IHttpContextAccessor accessor)
        {
            service = _service;
            _accessor = accessor;
        }
        // GET: TypesController
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Listele()
        {
            var user = _accessor.HttpContext.Session.GetObject<User>("lgnUser");
            if (user == null || user.yetkiler != yetki.admin) // Enum.yetki'ye doğru erişim sağlandı  
            {
                // Yetkisi yoksa ana sayfaya veya hata sayfasına yönlendir  
                return RedirectToAction("Login", "Home");
            }
            var result = service.sorutips.GetAll();
            ViewBag.TipList = result.Data;
            ViewBag.TipSayisi = result.Data.Count;
            return View(result.Data);
        }
        // GET: TypesController/Details/5
        public ActionResult Details(int id)
        {
            var sonuc = service.sorutips.GetById(id).Data;
            return View(sonuc);
        }

        // GET: TypesController/Create
        public ActionResult Create()
        {
            var list = service.sorutips.GetAll().Data;
            ViewBag.TipList = list;
            return View();
        }
   

        // POST: SoruTipiController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SMQuestionTypes model)
        {

            try
            {
                model.KTarih = DateTime.Now;
                model.AktifMi = true;
                service.sorutips.Add(model);
                var result = service.SaveChanges();
                TempData["Mesaj"] = result.BasariliMi ? "Kayıt Eklendi." : result.Mesaj;
                return RedirectToAction(nameof(Listele));
            }

            catch
            {

                return RedirectToAction(nameof(Index));
            }
        }

        // GET: SoruTipiController/Edit/5
        public ActionResult Edit(int id)
        {
           
            var typeResult = service.sorutips.GetById(id);
            if (!typeResult.BasariliMi || typeResult.Data == null)
            {
                return NotFound();
            }
            var tip = typeResult.Data;
            tip.DTarih = DateTime.Now; // Set DTarih to current date and time
            tip.AktifMi = true; // Ensure SilinsinMi is false for updates
           
            return View(typeResult);
        }

        // POST: SoruTipiController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SMQuestionTypes model, int id)
        {
            try
            {
                var typeResult = service.sorutips.GetById(id);
                if (!typeResult.BasariliMi || typeResult.Data == null)
                {
                    return NotFound();
                }
                var tip = typeResult.Data;
                tip.DTarih = DateTime.Now; // Set DTarih to current date and time
                tip.AktifMi = true; // Ensure SilinsinMi is false for updates
                tip.Type= model.Type;
              

               
                service.sorutips.Update(model);
                var result = service.SaveChanges();
                TempData["Mesaj"] = result.BasariliMi ? "Kayıt Düzeldi." : result.Mesaj;
                return RedirectToAction(nameof(Listele));
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: SoruTipiController/Delete/5
        public ActionResult Delete(int id)
        {
           
            return View();
        }

        // POST: SoruTipiController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, SMQuestionTypes model)
        {
            try
            {
                var sonuc = service.sorutips.GetById(id).Data;
                if (sonuc == null)
                {
                    TempData["Mesaj"] = "Soru Tipi bulunamadı.";
                    return RedirectToAction(nameof(Listele));
                }
                var silmeSonucu = service.sorutips.Delete(id);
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

