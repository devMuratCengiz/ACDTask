using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ACDTask.Extensions
{
    public class RoleAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly string _role;

        public RoleAuthorizeAttribute(string role)
        {
            _role = role;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var sessionRole = context.HttpContext.Session.GetString("Role");

            if(string.IsNullOrEmpty(sessionRole) || sessionRole != _role)
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
            }
        }
    }
}
