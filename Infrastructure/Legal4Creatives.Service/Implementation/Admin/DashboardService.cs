using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Admin;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Helper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Implementation.Admin
{
    /// <summary>
    /// Dasboard Service
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public class DashboardService : BaseService, IDashboardService
    {
        #region || *** Private Variables *** ||
        private readonly LCContext _lCContext;
        #endregion


        #region || *** CTOR *** ||

        /// <summary>
        /// Initializes a new instance of the <see cref="DashboardService"/> class.
        /// </summary>
        /// <param name="httpContextAccesor">The HTTP context accesor.</param>
        /// <param name="context">The context.</param>
        public DashboardService(LCContext lCContext, IHttpContextAccessor httpContextAccesor) : base(httpContextAccesor)
        {
            _lCContext = lCContext;
        }
        #endregion

        #region || *** Methods *** ||
        /// <summary>
        /// Get Dashboard details
        /// </summary>
        /// <returns></returns>

        public async Task<ResponseData<DashboardModel>> GetDashboardDetails()
        {
            // need to update using await method async programming
            var response = new ResponseData<DashboardModel>()
            {
                Data = new DashboardModel()
            };
            try
            {
                var users =  _lCContext.AspNetUsers.Include(x => x.AspNetUserRoles).ThenInclude(x => x.Role)
                    .Where(x => x.Status == (short)Status.Active).AsQueryable();
                

                var usersWithRole = users.Select(x => x.AspNetUserRoles.Select(x => x.Role.Name).FirstOrDefault());
                response.Data.TotalUsers = usersWithRole.Where(x => x.Contains(Legal4CreativesRoles.User)).Count();
                response.Data.TotalUserPurchaseSubscriptions = await _lCContext.UserSubscriptionDetails.Where(x => x.SubscriptionStatus == (short)Status.Active).CountAsync();
                //response.Data.TotalUserPurchaseServices = await (from p in _lCContext.UserServicePurchaseDetails
                //                                           select p.UserId).Distinct().CountAsync();
                response.Data.TotalUserPurchaseFormServices = await _lCContext.UserServicePurchaseDetails.Include(x => x.Service)
                    .Where(x => x.Service.IsFormBasedService == (short)IsFormBasedService.True).Select(x => x.UserId).Distinct().CountAsync();

                response.Data.TotalUserPurchaseTemplateServices = await _lCContext.UserServicePurchaseDetails.Include(x => x.Service)
                   .Where(x => x.Service.IsTemplateBasedService == (short)IsTemplateBasedService.True).Select(x => x.UserId).Distinct().CountAsync();


                response.Status = true;
            }
            catch (Exception ex)
            {
                response.Status = false;
                response.Message = ex.Message;
            }
            return response;
        }
        #endregion
    }

}
