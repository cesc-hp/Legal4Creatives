using Microsoft.AspNetCore.Http;
using System;

namespace Evince.Utility
{
    public static class CookieHelper
    {
        #region || *** Variables *** ||
        public static string AspNetCookieConsent = "AspNetCookieConsentForL4C";
        public static string CookieDecline = "AspNetCookieDeclineForL4C";
        #endregion

        #region || *** Methods *** ||
        public static void AddSelectedCookieTerm(this HttpContext httpContext, string cookieName)
        {
            CookieOptions MyCookie = new CookieOptions();
            DateTime now = DateTime.Now;
            MyCookie.Expires = now.AddYears(1);

            var role = httpContext.Request.Cookies[AspNetCookieConsent];
            if (!string.IsNullOrWhiteSpace(role))
                httpContext.Response.Cookies.Delete(AspNetCookieConsent);

            httpContext.Response.Cookies.Append(AspNetCookieConsent, cookieName, MyCookie);
        }

        public static string GetSelectedCookieTerm(HttpContext httpContext)
        {
            // check which cookie is used consent or decline
            var declineCookie = httpContext.Request.Cookies[CookieDecline];

            var consentCookie = httpContext.Request.Cookies[AspNetCookieConsent];
            if (!string.IsNullOrEmpty(consentCookie))
            {
                return consentCookie;
            }
            else if (!string.IsNullOrEmpty(declineCookie))
            {
                return declineCookie;
            }
            else
            {
                return null;
            }
        }

        public static void DeclineCookie(this HttpContext httpContext, string cookieName)
        {
            CookieOptions MyCookie = new CookieOptions();
            DateTime now = DateTime.Now;
            MyCookie.Expires = now.AddYears(1);

            var role = httpContext.Request.Cookies[CookieDecline];
            if (!string.IsNullOrWhiteSpace(role))
                httpContext.Response.Cookies.Delete(CookieDecline);

            httpContext.Response.Cookies.Append(CookieDecline, cookieName, MyCookie);
        }
        #endregion
    }
}
