using System.Data.Common;
using Microsoft.AspNetCore.Mvc.Filters;
using FINTECH.Connection;
using FINTECH.Session;
using DotNetEnv;
using FINTECH_PROJECT.Core.Bases;
using FINTECH_PROJECT.Core.Attributes;
using Microsoft.AspNetCore.Mvc;
namespace FINTECH_PROJECT.Core.Filters
{
    public class SessionFilter(IConnectionX db, ISessionX session) : IActionFilter
    {
        public void OnActionExecuted(ActionExecutedContext context)
        {
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            db.ApplicationName = Env.GetString("Instance");

            var ip = context.HttpContext.Connection.RemoteIpAddress?.ToString();
            foreach (var arg in context.ActionArguments.Values)
            {
                if (arg is ModelBase dto)
                {
                    dto.PC_NAME = "";
                    dto.IP_ADDRESS = ip;
                }
            }

            if (Env.GetBool("Credential"))
            {
                bool skipCred = context.ActionDescriptor.EndpointMetadata.OfType<SkipCred>().Any();
                if (skipCred) return;

                if (string.IsNullOrEmpty(db.Credential))
                {
                    context.Result = new ObjectResult(new { ok = false, message = "Company ID is not registered." })
                    {
                        StatusCode = 406
                    };
                    return;
                }
            }

            // Check Sessions
            bool skipAuth = context.ActionDescriptor.EndpointMetadata.OfType<SkipAuth>().Any();
            if (skipAuth) return;

            var auth = context.HttpContext.Request.Headers["x-auth"].FirstOrDefault();
            var cred = db.Credential;
            var user = context.HttpContext.Request.Headers["x-user"].FirstOrDefault();
            if (!SessionX.IsValid(auth, cred, user, ip, Env.GetInt("ExpireTimeout")))
            {
                context.Result = new ObjectResult(new { ok = false, message = "Session expired." }) { StatusCode = 401 };
                return;
            }

            // Modify Connection
            var USER_NAME = session.Get("USER_NAME");
            db.ApplicationName += USER_NAME == null ? "" : " - " + USER_NAME;

        }
    }
}