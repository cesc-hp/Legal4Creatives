using Evince.DataTable;
using Legal4Creatives.Model.Admin;
using System;
using System.Linq;

namespace Legal4Creatives.Service.Helper
{
    /// <summary>
    /// Field Sorting Utility Class
    /// </summary>
    /// Created By :- Pranjal Chaudhari
    public static class FieldSortingUtility
    {
        #region || *** Sorting Methods for Admin *** ||

        /// <summary>
        /// Entities the sort by datatable parameter.
        /// </summary>
        /// <typeparam name="TEntity">The type of the entity.</typeparam>
        /// <param name="queryTable">The query table.</param>
        /// <param name="param">The parameter.</param>
        /// <param name="orderCall">The order call.</param>
        /// Created By:- Pranjal Chaudhari
        /// <returns></returns>
        public static IQueryable<TEntity> EntitySortByDatatableParam<TEntity>(IQueryable<TEntity> queryTable, DTParameters param, Func<IOrderedQueryable<TEntity>, string, IOrderedQueryable<TEntity>> orderCall)
        {
            var query = queryTable.OrderBy(p => 0);
            if (param.Order != null && param.Order.Length > 0)
            {
                foreach (var item in param.Order)
                {
                    var columnOrderKey = param.Columns[item.Column].Data + (item.Dir == DTOrderDir.DESC ? " " + item.Dir : string.Empty);
                    query = orderCall(query, columnOrderKey);
                }
            }
            queryTable = query;
            return queryTable;
        }

        /// <summary>
        /// FAQs the field sort.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <returns></returns>
        public static IOrderedQueryable<AdminFaqModel> FaqFieldSort(IOrderedQueryable<AdminFaqModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "question":
                        query = query.ThenBy(x => x.Question);
                        break;

                    case "question DESC":
                        query = query.ThenByDescending(x => x.Question);
                        break;

                    case "displayOrder":
                        query = query.ThenBy(x => x.DisplayOrder);
                        break;

                    case "displayOrder DESC":
                        query = query.ThenByDescending(x => x.DisplayOrder);
                        break;

                    case "status":
                        query = query.ThenBy(x => x.Status);
                        break;

                    case "status DESC":
                        query = query.ThenByDescending(x => x.Status);
                        break;

                    default:
                        query = query.ThenBy(x => x.DisplayOrder);
                        break;
                }
            }
            return query;
        }



        /// <summary>
        /// FAQs the field sort.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <returns></returns>
        public static IOrderedQueryable<AdminNewsLetterModel> NewsLetterFieldSort(IOrderedQueryable<AdminNewsLetterModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "email":
                        query = query.ThenBy(x => x.Email);
                        break;

                    case "email DESC":
                        query = query.ThenByDescending(x => x.Email);
                        break;

                    case "status":
                        query = query.ThenBy(x => x.Status);
                        break;

                    case "status DESC":
                        query = query.ThenByDescending(x => x.Status);
                        break;

                    default:
                        query = query.ThenBy(x => x.Email);
                        break;
                }
            }
            return query;
        }

        /// <summary>
        /// CMS field sort.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <returns></returns>
        public static IOrderedQueryable<AdminCmsModel> CmsFieldSort(IOrderedQueryable<AdminCmsModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "key":
                        query = query.ThenBy(x => x.Key);
                        break;
                    case "key DESC":
                        query = query.ThenByDescending(x => x.Key);
                        break;
                    case "title":
                        query = query.ThenBy(x => x.Title);
                        break;
                    case "title DESC":
                        query = query.ThenByDescending(x => x.Title);
                        break;
                    case "metaKeyword":
                        query = query.ThenBy(x => x.MetaKeyword);
                        break;
                    case "metaKeyword DESC":
                        query = query.ThenByDescending(x => x.MetaKeyword);
                        break;
                    case "status":
                        query = query.ThenBy(x => x.Status);
                        break;
                    case "status DESC":
                        query = query.ThenByDescending(x => x.Status);
                        break;
                    default:
                        query = query.ThenByDescending(x => x.CreatedOn);
                        break;
                }
            }
            return query;
        }


        /// <summary>
        /// Email field sort.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <returns></returns>

        public static IOrderedQueryable<AdminEmailTemplateModel> EmailTemplateFieldSort(IOrderedQueryable<AdminEmailTemplateModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "key":
                        query = query.ThenBy(x => x.Key);
                        break;
                    case "key DESC":
                        query = query.ThenByDescending(x => x.Key);
                        break;
                    case "title":
                        query = query.ThenBy(x => x.Title);
                        break;
                    case "title DESC":
                        query = query.ThenByDescending(x => x.Title);
                        break;
                    case "subject":
                        query = query.ThenBy(x => x.Subject);
                        break;
                    case "subject DESC":
                        query = query.ThenByDescending(x => x.Subject);
                        break;
                    case "fromName":
                        query = query.ThenBy(x => x.FromName);
                        break;
                    case "fromName DESC":
                        query = query.ThenByDescending(x => x.FromName);
                        break;
                    case "fromEmail":
                        query = query.ThenBy(x => x.FromEmail);
                        break;
                    case "fromEmail DESC":
                        query = query.ThenByDescending(x => x.FromEmail);
                        break;
                    case "status":
                        query = query.ThenBy(x => x.Status);
                        break;
                    case "status DESC":
                        query = query.ThenByDescending(x => x.Status);
                        break;
                    default:
                        query = query.ThenByDescending(x => x.CreatedOn);
                        break;
                }
            }
            return query;
        }

        /// <summary>
        /// Users the field sort.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <returns></returns>
        public static IOrderedQueryable<UserListModel> UserFieldSort(IOrderedQueryable<UserListModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "firstName":
                        query = query.ThenBy(x => x.FirstName);
                        break;

                    case "firstName DESC":
                        query = query.ThenByDescending(x => x.FirstName);
                        break;

                    case "lastName":
                        query = query.ThenBy(x => x.LastName);
                        break;

                    case "lastName DESC":
                        query = query.ThenByDescending(x => x.LastName);
                        break;

                    case "email":
                        query = query.ThenBy(x => x.Email);
                        break;

                    case "email DESC":
                        query = query.ThenByDescending(x => x.Email);
                        break;

                    case "status":
                        query = query.ThenBy(x => x.Status);
                        break;

                    case "status DESC":
                        query = query.ThenByDescending(x => x.Status);
                        break;

                    default:
                        break;
                }
            }
            return query;
        }


        /// <summary>
        /// Email field sort.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <returns></returns>

        public static IOrderedQueryable<AdminSubscriptionModel> SubscriptionFieldSort(IOrderedQueryable<AdminSubscriptionModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "subscriptionName":
                        query = query.ThenBy(x => x.SubscriptionName);
                        break;
                    case "subscriptionName DESC":
                        query = query.ThenByDescending(x => x.SubscriptionName);
                        break;
                    case "recurringInterval":
                        query = query.ThenBy(x => x.RecurringInterval);
                        break;
                    case "recurringInterval DESC":
                        query = query.ThenByDescending(x => x.RecurringInterval);
                        break;
                    case "amount":
                        query = query.ThenBy(x => x.Amount);
                        break;
                    case "amount DESC":
                        query = query.ThenByDescending(x => x.Amount);
                        break;
                    case "currency":
                        query = query.ThenBy(x => x.Currency);
                        break;
                    case "currency DESC":
                        query = query.ThenByDescending(x => x.Currency);
                        break;
                    case "status":
                        query = query.ThenBy(x => x.Status);
                        break;
                    case "status DESC":
                        query = query.ThenByDescending(x => x.Status);
                        break;
                    default:
                        query = query.ThenByDescending(x => x.CreatedOn);
                        break;
                }
            }
            return query;
        }

        public static IOrderedQueryable<AdminUserSubscriptionDetailModel> UserSubscriptionFieldSort(IOrderedQueryable<AdminUserSubscriptionDetailModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "subscriptionName":
                        query = query.ThenBy(x => x.SubscriptionName);
                        break;
                    case "subscriptionName DESC":
                        query = query.ThenByDescending(x => x.SubscriptionName);
                        break;
                    case "userEmail":
                        query = query.ThenBy(x => x.UserEmail);
                        break;
                    case "userEmail DESC":
                        query = query.ThenByDescending(x => x.UserEmail);
                        break;
                    case "subscriptionStatus":
                        query = query.ThenBy(x => x.SubscriptionStatus);
                        break;
                    case "subscriptionStatus DESC":
                        query = query.ThenByDescending(x => x.SubscriptionStatus);
                        break;
                    default:
                        query = query.ThenByDescending(x => x.CreatedOn);
                        break;
                }
            }
            return query;
        }


        /// <summary>
        /// Industry Service Sort
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <returns></returns>
        public static IOrderedQueryable<AdminIndustryModel> IndustryFieldSort(IOrderedQueryable<AdminIndustryModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "industryName":
                        query = query.ThenBy(x => x.IndustryName);
                        break;
                    case "industryName DESC":
                        query = query.ThenByDescending(x => x.IndustryName);
                        break;
                    case "status":
                        query = query.ThenBy(x => x.Status);
                        break;
                    case "status DESC":
                        query = query.ThenByDescending(x => x.Status);
                        break;
                    default:
                        query = query.ThenByDescending(x => x.CreatedOn);
                        break;
                }
            }
            return query;
        }

        /// <summary>
        /// Service Sort
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <returns></returns>
        public static IOrderedQueryable<AdminServiceModel> ServiceFieldSort(IOrderedQueryable<AdminServiceModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "serviceName":
                        query = query.ThenBy(x => x.ServiceName);
                        break;
                    case "serviceName DESC":
                        query = query.ThenByDescending(x => x.ServiceName);
                        break;
                    case "price":
                        query = query.ThenBy(x => x.Price);
                        break;
                    case "price DESC":
                        query = query.ThenByDescending(x => x.Price);
                        break;
                    case "status":
                        query = query.ThenBy(x => x.Status);
                        break;
                    case "status DESC":
                        query = query.ThenByDescending(x => x.Status);
                        break;
                    default:
                        query = query.ThenByDescending(x => x.CreatedOn);
                        break;
                }
            }
            return query;
        }


        /// <summary>
        /// Service Sort
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="sortOrder">The sort order.</param>
        /// <returns></returns>
        public static IOrderedQueryable<UserTemplatePurchaseDataModel> UserTemplateDataFieldSort(IOrderedQueryable<UserTemplatePurchaseDataModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "userEmail":
                        query = query.ThenBy(x => x.UserEmail);
                        break;
                    case "userEmail DESC":
                        query = query.ThenByDescending(x => x.UserEmail);
                        break;
                    case "firstName":
                        query = query.ThenBy(x => x.FirstName);
                        break;
                    case "firstName DESC":
                        query = query.ThenByDescending(x => x.FirstName);
                        break;
                    case "lastName":
                        query = query.ThenBy(x => x.LastName);
                        break;
                    case "lastName DESC":
                        query = query.ThenByDescending(x => x.LastName);
                        break;
                    case "serviceName":
                        query = query.ThenBy(x => x.ServiceName);
                        break;
                    case "serviceName DESC":
                        query = query.ThenByDescending(x => x.ServiceName);
                        break;
                    default:
                        query = query.ThenByDescending(x => x.UserEmail);
                        break;
                }
            }
            return query;
        }

        public static IOrderedQueryable<UserFormPurchaseDataListModel> UserFormDataFieldSort(IOrderedQueryable<UserFormPurchaseDataListModel> query, string sortOrder)
        {
            if (!string.IsNullOrEmpty(sortOrder))
            {
                switch (sortOrder)
                {
                    case "userEmail":
                        query = query.ThenBy(x => x.UserEmail);
                        break;
                    case "userEmail DESC":
                        query = query.ThenByDescending(x => x.UserEmail);
                        break;
                    case "firstName":
                        query = query.ThenBy(x => x.FirstName);
                        break;
                    case "firstName DESC":
                        query = query.ThenByDescending(x => x.FirstName);
                        break;
                    case "lastName":
                        query = query.ThenBy(x => x.LastName);
                        break;
                    case "lastName DESC":
                        query = query.ThenByDescending(x => x.LastName);
                        break;
                    case "serviceName":
                        query = query.ThenBy(x => x.ServiceName);
                        break;
                    case "serviceName DESC":
                        query = query.ThenByDescending(x => x.ServiceName);
                        break;
                    default:
                        query = query.ThenByDescending(x => x.UserEmail);
                        break;
                }
            }
            return query;
        }



        #endregion
    }
}
