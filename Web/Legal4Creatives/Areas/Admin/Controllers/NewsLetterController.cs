using Evince.DataTable;
using Evince.Utility;
using Legal4Creatives.Filter;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Mvc;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    /// <summary>
    /// NewsLetter Controller Admin 
    /// </summary>
    /// Created By:- Pranjal Chaudhari

    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class NewsLetterController : Controller
    {

        #region || *** Private Variable *** 
        private readonly INewsLetterService _newsLetterService;
        #endregion

        #region || *** CTOR *** ||
        public NewsLetterController(INewsLetterService newsLetterService)
        {
            _newsLetterService = newsLetterService;
        }
        #endregion


        #region || *** Methods *** ||
        public IActionResult Index()
        {
            BindViewBag();
            return View();
        }

        /// <summary>
        /// Gets the NewsLetter Email list.
        /// </summary>
        /// <param name="param">The parameter.</param>
        [HttpPost]
        public IActionResult GetList(DTParameters param)
        {
            var result = _newsLetterService.GetList(param);
            return result.Status ? Json(result.Data) : Json(result);
        }


        #endregion

        #region || *** Private Methods *** ||
        /// <summary>
        /// Bind the view parameters other then view model propertise
        /// </summary>
        private void BindViewBag()
        {
            ViewBag.StatusList = Helper.GetStatus();
        }

        #endregion
    }
}
