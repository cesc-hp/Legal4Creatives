using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    public class BaseController : Controller
    {
        /// <summary>
        /// Used to get Logged in UserId
        /// </summary>
        /// Created by :- Pranjal Chaudhari
        public string UserId
        {
            get
            {
                if (!User.Identity.IsAuthenticated)
                    return null;

                ClaimsPrincipal currentUser = User;
                return currentUser.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).Select(c => c.Value).FirstOrDefault();
            }

        }
    }
}
