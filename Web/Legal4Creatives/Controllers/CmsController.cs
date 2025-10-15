using Evince.Utility;
using Legal4Creatives.Models;
using Legal4Creatives.Service.Contract.User;
using Microsoft.AspNetCore.Mvc;

namespace Legal4Creatives.Controllers
{    
     /// <summary>
     /// CMS Controller
     /// Created By:- Pranjal Chaudhari
     /// </summary>
     /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    public class CmsController : Controller
    {
        #region || *** Private Variables *** ||
        private readonly ICmsManagementService _cmsService; 
        #endregion


        #region || *** CTOR *** ||
        public CmsController(ICmsManagementService cmsService)
        {
            _cmsService = cmsService;
        }
        #endregion


        #region || *** Methods *** ||
        /// <summary>
        /// Fetch respected CMS based on key
        /// </summary>
        /// <param name="key">The return URL.</param>
        /// <returns>CMS</returns>
        public IActionResult Index(string key)
        {
            var data = _cmsService.GetByKey(key);
            var model = data.Data.ToType<CmsViewModel>();
            model.LastUpdatedDateString = data.Data.UpdatedOn?.ToString("MMMM dd, yyyy");
            return View(model);
        }
        #endregion
    }
}
