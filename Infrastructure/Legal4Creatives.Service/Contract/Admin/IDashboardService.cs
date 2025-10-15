using Evince.Utility;
using Legal4Creatives.Model.Admin;
using System.Threading.Tasks;

namespace Legal4Creatives.Service.Contract.Admin
{
    /// <summary>
    /// Dashboard service interface
    /// Created By:- Pranjal Chaudhari
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>
        /// Use to fetch dashboard counts i.e. total users, subscriptions data
        /// </summary>
        /// <returns></returns>
        Task<ResponseData<DashboardModel>> GetDashboardDetails();
    }
}
