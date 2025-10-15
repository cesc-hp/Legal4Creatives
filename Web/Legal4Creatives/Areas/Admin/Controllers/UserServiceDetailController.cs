using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Filter;
using Legal4Creatives.Service.Contract.Admin;
using Microsoft.AspNetCore.Mvc;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    /// <summary>
    /// User Template and Form Service Details Controller Admin 
    /// </summary>
    /// Created By:- Pranjal Chaudhari
    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class UserServiceDetailController : BaseController
    {

        #region || *** Private Variables *** ||
        private readonly IUserFormTemplateDetailService _userFormTemplateDetailService;
        #endregion


        #region || *** CTOR *** ||
        public UserServiceDetailController(IUserFormTemplateDetailService userFormTemplateDetailService)
        {
            _userFormTemplateDetailService = userFormTemplateDetailService;
        }
        #endregion


        #region || *** Methods *** ||
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Gets the Template service purchase list.
        /// </summary>
        /// <param name="param">The parameter.</param>
        [HttpPost]
        public IActionResult GetList(DTParameters param)
        {
            var result = _userFormTemplateDetailService.GetList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }

        #endregion
    }
}
