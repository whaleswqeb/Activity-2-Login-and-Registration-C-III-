using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RegisterAndLoginApp.Filters
{
    public class SessionCheckFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var sessionUser = context.HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(sessionUser))
            {
                context.Result = new RedirectToActionResult("Index", "User", null);
            }
            base.OnActionExecuting(context);
        }
    }
}
