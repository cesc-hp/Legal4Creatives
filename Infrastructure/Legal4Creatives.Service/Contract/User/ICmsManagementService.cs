using Evince.Utility;
using Legal4Creatives.Model.User;

namespace Legal4Creatives.Service.Contract.User
{  /// <summary>
   /// CMS Service Interface
   /// </summary>
    public interface ICmsManagementService
    {

        /// <summary>
        /// Get CMS by Key identifier.
        /// </summary>
        /// <param name="key">The identifier.</param>
        /// <returns>CMS Details</returns>
        public ResponseData<CmsModel> GetByKey(string key);
    }
}
