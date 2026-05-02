using hak_bill.Absract;
using hak_Model.Data;
using Microsoft.AspNetCore.Mvc;

namespace hak_ul.Controllers
{
    public class VideoController : Controller
    {
        private readonly IUnicOfWork service;

        public VideoController(IUnicOfWork _service)
        {
            service = _service;
        }
        public IActionResult Index()
        {
            var sonuc = service.videolar.GetAll();
            return View(sonuc);
        }
        [HttpGet]
        public IActionResult VideoGetirID(int kulId)
        {
            var sonuc = service.videolar.GetAll(x => x.Id == kulId);
            return View(sonuc);
        }
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Ekle(Video model)
        {
            model.KTarih = DateTime.Now;
            model.SilindiMi = false;
            service.videolar.Add(model);
            service.SaveChanges();
            return View();
        }
        [HttpPost]

        public IActionResult Guncelle(Video model)
        {
            model.DTarih = DateTime.Now;
            model.SilindiMi = false;
            service.videolar.Update(model);
            service.SaveChanges();
            return View();
        }
        [HttpPost]
        public IActionResult SoftDelete(int id)
        {

            service.videolar.SoftDelete(id);
            service.SaveChanges();
            return View();
        }
    }
}
