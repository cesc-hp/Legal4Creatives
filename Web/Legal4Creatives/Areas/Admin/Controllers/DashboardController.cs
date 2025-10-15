using Evince.Utility;
using Legal4Creatives.Areas.Admin.Models;
using Legal4Creatives.Filter;
using Legal4Creatives.Service.Contract.Admin;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Legal4Creatives.Areas.Admin.Controllers
{
    /// <summary>
    /// Dashboard Controller
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    /// <seealso cref="Microsoft.AspNetCore.Mvc.Controller" />
    [Area(AreaConstants.AdminArea)]
    [CustomAuthorize]
    public class DashboardController : Controller
    {
        #region || *** Private Methods *** ||
        private readonly IDashboardService _dashboardService;
        #endregion

        #region || *** CTOR *** ||
        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }
        #endregion

        #region || *** Methods *** ||
        public async Task<IActionResult> Index()
        {
             var dashboardDetails = await _dashboardService.GetDashboardDetails();
            var dashboardDetailsViewModel = dashboardDetails.Data.ToType<DashboardViewModel>();
            return View(dashboardDetailsViewModel);
        }
        #endregion


    }
}
