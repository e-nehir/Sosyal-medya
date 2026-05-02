using Hak.Filter;
using hak_bill.Absract;
using hak_dal.concoret;
using hak_Model.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NuGet.ProjectModel;
using System.Security.Cryptography;
using Enum = hak_Model.Data.Enum;

namespace Sosyal.Controllers
{
    public class QuestionController : Controller
    {
        IUnitOfWork service;
        private readonly IHttpContextAccessor _accessor;
        public QuestionController(IUnitOfWork _service, IHttpContextAccessor accessor)
        {
            service = _service;
            _accessor = accessor;
        }
        // GET: QuestionController
        public ActionResult Index()
        {

            var result = service.sorulars.GetAll().Data;
            result = result.OrderByDescending(x => x.KTarih).ToList(); // Videoları KTarih'e göre azalan sırada sıralama
            // Videoları listelemeden önce, kategoriler ve kullanıcılar gibi ilişkili verileri de almanız gerekebilir.
            // Bu örnekte, videoların kategorisi ve kullanan bilgilerini de alıyoruz.
            //durum.beklemede.ToString().Replace("beklemede", "Beklemede");  
            // Eğer kategoriler ve kullanıcılar gibi ilişkili veriler gerekiyorsa, bu verileri ayrı sorgularla alıp birleştirmek gerekir.
            // ... mevcut kodlar ...
            ViewBag.Kategoriler = service.Kategoris.GetAll().Data
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.PlatformName }).ToList();

            ViewBag.Kullanicilar = service.kullanicis.GetAll().Data
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList();
            ViewBag.TipList = service.sorutips.GetAll().Data
               .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Type }).ToList();

            ViewBag.durumList = System.Enum.GetValues(typeof(Enum.durum))
                .Cast<Enum.durum>()
                .Select(y => new SelectListItem
                {
                    Value = ((int)y).ToString(),
                    Text = y.ToString()
                }).ToList();

            foreach (var video in result)
            {
                video.plat = service.Kategoris.GetById(video.PlatformId).Data;
                video.kullanan = service.kullanicis.GetById(video.UserId).Data;
                video.tip = service.sorutips.GetById(video.TypeId).Data;
            }

            ViewBag.VideoList = result;
            ViewBag.videoSayisi = result.Count;
            return View(result);


        }
       
        public ActionResult Listele()
        {

            var result = service.sorulars.GetAll().Data;
            result = result.OrderByDescending(x => x.KTarih).ToList(); // Videoları KTarih'e göre azalan sırada sıralama
          
            ViewBag.Kategoriler = service.Kategoris.GetAll().Data
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.PlatformName }).ToList();

            ViewBag.Kullanicilar = service.kullanicis.GetAll().Data
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList();
            ViewBag.TipList = service.sorutips.GetAll().Data
               .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Type }).ToList();

            ViewBag.durumList = System.Enum.GetValues(typeof(Enum.durum))
                .Cast<Enum.durum>()
                .Select(y => new SelectListItem
                {
                    Value = ((int)y).ToString(),
                    Text = y.ToString()
                }).ToList();

            foreach (var video in result)
            {
                video.plat = service.Kategoris.GetById(video.PlatformId).Data;
                video.kullanan = service.kullanicis.GetById(video.UserId).Data;
                video.tip = service.sorutips.GetById(video.TypeId).Data;
            }

            ViewBag.VideoList = result;
            ViewBag.videoSayisi = result.Count;
            return View(result);


        }
        // GET: QuestionController/Details/5
        public ActionResult Details(int id)
        {
            var sonuc = service.sorulars.GetById(id).Data;
            return View(sonuc);
        }

        // GET: QuestionController/Create
        public ActionResult Create()
        {
            var list = service.sorulars.GetAll().Data;
            ViewBag.SoruList = list;
            return View();
        }

        // POST: QuestionController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SMQuestion model, IFormFile VideoFile)
        {


            try
            {

                // ViewBag'leri doldur
                var kategorilerResult = service.Kategoris.GetAll();
                ViewBag.Kategoriler = kategorilerResult.BasariliMi && kategorilerResult.Data != null
                    ? kategorilerResult.Data.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.PlatformName }).ToList()
                    : new List<SelectListItem>();
               
                var kullanicilarResult = service.kullanicis.GetAll();
                ViewBag.Kullanicilar = kullanicilarResult.BasariliMi && kullanicilarResult.Data != null
                    ? kullanicilarResult.Data.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name }).ToList()
                    : new List<SelectListItem>();
                if (!ModelState.IsValid)
                {
                    var TypeResult = service.sorutips.GetAll();
                    ViewBag.TipList = TypeResult.BasariliMi && TypeResult.Data != null
                        ? TypeResult.Data.Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Type }).ToList()
                        : new List<SelectListItem>();
                    // Diğer ViewBag'ler de aynı şekilde doldurulmalı
                    return View(model);
                }

                if (VideoFile != null && VideoFile.Length > 0)
                {
                    var videoDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/foto/video");
                    if (!Directory.Exists(videoDir))
                        Directory.CreateDirectory(videoDir);

                    var videoFileName = Guid.NewGuid() + Path.GetExtension(VideoFile.FileName);
                    var videoPath = Path.Combine(videoDir, videoFileName);
                    using (var stream = new FileStream(videoPath, FileMode.Create))
                    {
                        VideoFile.CopyTo(stream);
                    }
                    model.AnsweredVideoLink = videoFileName;
                }



                ViewBag.durumList = System.Enum.GetValues(typeof(Enum.durum))
                        .Cast<Enum.durum>()
                        .Select(y => new SelectListItem
                        {
                            Value = ((int)y).ToString(),
                            Text = y.ToString()
                        }).ToList();

                if (!ModelState.IsValid)
                    return View(model);
                model.AktifMi = true;
                model.KTarih = DateTime.Now;
                var result = service.sorulars.Add(model);
                var saveResult = service.SaveChanges();
                if (!result.BasariliMi || !saveResult.BasariliMi)
                {
                    ModelState.AddModelError("", result.Mesaj ?? saveResult.Mesaj);
                    return View(model);
                }

                return RedirectToAction("Listele");
            }
            catch
            {
                return RedirectToAction(nameof(Index));
            }
        }

        public ActionResult Edit(int id)
        {
            var AgResult = service.sorulars.GetById(id);
            if (!AgResult.BasariliMi || AgResult.Data == null)
            {
                return NotFound();
            }
            var kullanici = AgResult.Data;
            kullanici.DTarih = DateTime.Now; // Set DTarih to current date and time
            kullanici.AktifMi = true; // Ensure SilinsinMi is false for updates

            return View(AgResult);
          
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, SMQuestion model, IFormFile VideoFile)
        {
            try
            {
                var kullaniciResult = service.sorulars.GetById(id);
                if (!kullaniciResult.BasariliMi || kullaniciResult.Data == null)
                {
                    return NotFound();
                }
                var soru = kullaniciResult.Data;

                soru.QuestionText = model.QuestionText;
                soru.Detail = model.Detail;
                if (VideoFile != null && VideoFile.Length > 0)
                {
                    var videoDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/foto/video");
                    if (!Directory.Exists(videoDir))
                        Directory.CreateDirectory(videoDir);

                    var videoFileName = Guid.NewGuid() + Path.GetExtension(VideoFile.FileName);
                    var videoPath = Path.Combine(videoDir, videoFileName);
                    using (var stream = new FileStream(videoPath, FileMode.Create))
                    {
                        VideoFile.CopyTo(stream);
                    }
                    model.AnsweredVideoLink = videoFileName;
                }
                soru.AnsweredDate = model.AnsweredDate;
                soru.PlatformId = model.PlatformId;
                 soru.UserId = model.UserId;
                soru.TypeId = model.TypeId;
                soru.SocialUserName = model.SocialUserName;
                soru.durumu = model.durumu;
                soru.KTarih = model.KTarih;
                soru.DTarih = DateTime.Now; // Set DTarih to current date and time
                soru.AktifMi = true; // Ensure SilinsinMi is false for updates
                service.sorulars.Update(model);
                var result = service.SaveChanges();
                TempData["Mesaj"] = result.BasariliMi ? "Kayıt Düzeldi." : result.Mesaj;
                return RedirectToAction(nameof(Listele));
            }


            catch
            {
                return RedirectToAction(nameof(Index));
            }
          
        }
        // GET: QuestionController/Delete/5
        public ActionResult Delete(int id)
        {
            var sonuc = service.sorulars.GetById(id).Data;
            return View(sonuc);
        }

        // POST: QuestionController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, SMQuestion model)
        {
            try
            {
                var sonuc = service.sorulars.GetById(id).Data;
                if (sonuc == null)
                {
                    TempData["Mesaj"] = "Soru bulunamadı.";
                    return RedirectToAction(nameof(Listele));
                }

               
                var silmeSonucu = service.sorulars.Delete(id);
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
