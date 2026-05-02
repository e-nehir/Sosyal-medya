using hak_bill.Absract;
using hak_Model.Data;
using Microsoft.AspNetCore.Mvc;

namespace hak_ul.Controllers
{
    public class KategoriController1 : Controller
    {
        private readonly IUnicOfWork service;

        public KategoriController1(IUnicOfWork _service)
        {
            service = _service;
        }

        public IActionResult Index()
        {
            var sonuc = service.kategoriler.GetAll();
            return View(sonuc);
        }

        [HttpGet]
        public IActionResult KategoriGetirID(int katId)
        {
            var sonuc = service.kategoriler.GetAll(x => x.Id == katId);
            return View(sonuc);
        }
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Ekle(Kategori model)
        {
            model.KTarih = DateTime.Now;
            model.SilindiMi = false;
           service.kategoriler.Add(model);
            service.SaveChanges();
            return View();
        }
        [HttpPost]
      
        public IActionResult Guncelle(Kategori model)
        {
            model.DTarih = DateTime.Now;
            model.SilindiMi = false;
            service.kategoriler.Update(model);
            service.SaveChanges();
            return View();
        }
        [HttpPost]
        public IActionResult SoftDelete(int id)
        {

            service.kategoriler.SoftDelete(id);
            service.SaveChanges();
            return View();
        }
    }
}
