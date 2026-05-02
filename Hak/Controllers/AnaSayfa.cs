using hak_bill.Absract;
using hak_bill.Concare;
using hak_Model.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Enum = hak_Model.Data.Enum;
namespace Sosyal.Controllers
{
    public class AnaSayfaController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _accessor;

        public AnaSayfaController(IUnitOfWork unitOfWork, IHttpContextAccessor accessor)
        {
            _unitOfWork = unitOfWork;
            _accessor = accessor;
        }

        public IActionResult Listele()
        {
            // Oturumdaki kullanıcıyı al
            var user = _unitOfWork.kullanicis.GetById((int)_accessor.HttpContext.Session.GetInt32("lgnUser")).Data;
            if (user == null)
            {
                return RedirectToAction("Login", "Home");
            }
            var result = _unitOfWork.sorulars.GetAll(v=>v.UserId==user.Id).Data ?? new List<SMQuestion>();
            // Sadece kullanıcıya ait videoları getir
          
            return View(result);
        }
    }
}
