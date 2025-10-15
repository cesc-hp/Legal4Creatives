using Evince.Utility;
using Legal4Creatives.Models;
using Legal4Creatives.Service.Contract.User;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Legal4Creatives.Controllers
{
    /// <summary>
    /// Faq Management Controller
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    public class FaqManagementController : Controller
    {
        #region || *** Private Variables *** ||
        private readonly IFaqManagementService _faqManagementService;
        #endregion

        #region || *** CTOR *** ||
        public FaqManagementController(IFaqManagementService faqManagementService)
        {
            _faqManagementService = faqManagementService;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Fetch Faq List
        /// </summary>
        /// <returns>Faq List</returns>
        [Route(RoutingHelpers.FAQ)]
        public IActionResult Index()
        {
            var faqDataList = _faqManagementService.GetList();
            if (faqDataList.Status && faqDataList.Data != null)
            {
                var model = faqDataList.Data.ToType<List<FaqManagementViewModel>>();
                // set default data count to 8 items in ViewBag or we can set it dynamically based on the records we get
                ViewBag.DataCount = faqDataList.Data.Count;
                return View(model);
            }
            return View(new List<FaqManagementViewModel>());
        }


        /// <summary>
        /// Fetch Faq List Load More based on data count
        /// </summary>
        /// <returns>Faq List</returns>
        public IActionResult LoadMoreFaqListData(int dataCount)
        {
            var faqData = _faqManagementService.LoadMoreFaqListData(dataCount);
            if (faqData.Status && faqData.Data != null)
            {
                var model = faqData.Data.ToType<List<FaqManagementViewModel>>();
                // set datacount to previous data count plus the records which are fetched now
                ViewBag.DataCount = dataCount + faqData.Data.Count;
                return View(model);
            }
            return View(new List<FaqManagementViewModel>());
        }
        #endregion
    }
}
