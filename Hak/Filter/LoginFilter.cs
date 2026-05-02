using hak_Model.Data;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Hak.Filter
{
    
public class LoginFilter : ActionFilterAttribute, IActionFilter
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Safely handle potential null values using null-coalescing operator  
            string? loginUser = context.HttpContext.Session.GetString("lgnUser");

            if (string.IsNullOrEmpty(loginUser))
            {
                context.Result = new RedirectToActionResult("Login", "Home", null);
            }
            else if (context.HttpContext.Request.Path == "/Home/Login")
            {
                context.Result = new RedirectToActionResult("Index", "Home", null);
            }
        }
    }
}
