using hak_bill.Absract;
using hak_Model.Data;
using Microsoft.AspNetCore.Mvc;
using System;
using Enum = System.Enum;

namespace hak_ul.Controllers
{
    public class KullaniciControllercs : Controller
    {
        private readonly IUnicOfWork service;

        public KullaniciControllercs(IUnicOfWork _service)
        {
            service = _service;
        }

        public IActionResult Index()
        {
            var sonuc = service.kullanicilar.GetAll();
            return View(sonuc);
        }
        [HttpGet]
        public IActionResult KullaniciGetirID(int kulId)
        {
            var sonuc = service.kullanicilar.GetAll(x => x.Id == kulId);
            return View(sonuc);
        }
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Ekle(Kullanici model)
        {
            model.KTarih = DateTime.Now;
            model.SilindiMi = false;
             service.kullanicilar.Add(model);
            service.SaveChanges();
            return View();
        }
        [HttpPost]

        public IActionResult Guncelle(Kullanici model)
        {
            model.DTarih = DateTime.Now;
            model.SilindiMi = false;
            service.kullanicilar.Update(model);
            service.SaveChanges();
            return View();
        }
        [HttpPost]
        public IActionResult SoftDelete(int id)
        {

            service.kullanicilar.SoftDelete(id);
            service.SaveChanges();
            return View();
        }
    }
}
