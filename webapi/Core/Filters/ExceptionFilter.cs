using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FINTECH_PROJECT.Core.Filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            context.Result = new ObjectResult(new { ok = false, message = context.Exception.Message })
            {
                StatusCode = 400
            };
            context.ExceptionHandled = true;
        }
    }
}