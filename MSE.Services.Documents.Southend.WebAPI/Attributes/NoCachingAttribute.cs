using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MSE.Services.Documents.Southend.WebAPI.Attributes;

public sealed class NoCachingAttribute : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        context.HttpContext.Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
        context.HttpContext.Response.Headers["Pragma"] = "no-cache";
        context.HttpContext.Response.Headers["Expires"] = "0";
        await next();
    }
}
