using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;

namespace Legal4Creatives.Controllers
{
    /// <summary>
    /// Base Controller
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    public class BaseController : Controller
    {

        /// <summary>
        /// To Fetch Logged in UserId
        /// </summary>         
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
