using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Legal4Creatives.Filter
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CustomAuthorizeAttribute : Attribute, IAsyncAuthorizationFilter
    {
        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)


        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            // Allow Anonymous skips all authorization
            if (context.Filters.Any(item => item is IAllowAnonymousFilter))
            {
                return;
            }

            var Policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            var policyEvaluator = context.HttpContext.RequestServices.GetRequiredService<IPolicyEvaluator>();
            var authenticateResult = await policyEvaluator.AuthenticateAsync(Policy, context.HttpContext);
            var authorizeResult = await policyEvaluator.AuthorizeAsync(Policy, authenticateResult, context.HttpContext, context);
            string url = context.HttpContext.Request.Path;
            var IsAdmin = context.HttpContext.User.IsInRole("Admin");
            //string qstring = context.HttpContext.Request.Query["ReturnUrl"];

            if (authorizeResult.Challenged)
            {
                if (url.ToLower().StartsWith("/admin"))
                {
                    if (url.ToLower() != "/admin/account/login")
                        context.Result = new RedirectToRouteResult(new RouteValueDictionary(new { area = "Admin", controller = "Account", action = "Login" }));
                }
                else
                {
                    //if(!string.IsNullOrWhiteSpace(qstring) &&  qstring.ToLower().StartsWith("/admin"))
                    //    context.Result = new RedirectToRouteResult(new RouteValueDictionary(new { area = "Admin", controller = "Account", action = "Login" }));
                    //else 
                    if (url.ToLower() != "/account/login")
                        context.Result = new RedirectToRouteResult(new RouteValueDictionary(new { controller = "Account", action = "Login" }));
                }
            }
            else if (authorizeResult.Forbidden)
            {
                // Return default 403 result
                context.Result = new ForbidResult(Policy.AuthenticationSchemes.ToArray());
            }
            else if (authenticateResult.Succeeded)
            {
                if (url.ToLower().StartsWith("/admin") && !IsAdmin)
                {
                    if (url.ToLower() != "/admin/account/login")
                        context.Result = new RedirectToRouteResult(new RouteValueDictionary(new { area = "Admin", controller = "Account", action = "Login" }));
                }
                else if (!url.ToLower().StartsWith("/admin") && IsAdmin)
                {
                    if (url.ToLower() != "/account/login")
                        context.Result = new RedirectToRouteResult(new RouteValueDictionary(new { controller = "Account", action = "Login" }));
                }

            }
        }
    }
}
