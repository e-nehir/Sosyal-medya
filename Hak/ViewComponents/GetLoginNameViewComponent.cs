using hak_Model.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;



public class GetLoginNameViewComponent : ViewComponent
{
    private readonly IHttpContextAccessor _accessor;

    public GetLoginNameViewComponent(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public IViewComponentResult Invoke()
    {
        User kullanici = null;
        var userJson = _accessor.HttpContext?.Session?.GetString("lgnUser");
        if (!string.IsNullOrEmpty(userJson))
        {
            kullanici = JsonSerializer.Deserialize<User>(userJson);
        }
        return View(kullanici);
    }
}


