using Legal4Creatives.Model;
using Microsoft.AspNetCore.Http;
using System;
using System.Security.Claims;

namespace Legal4Creatives.Service.Helper
{
    /// <summary>
    /// Base Service Class
    /// </summary>
    public class BaseService
    {
        /// <summary>
        /// The HTTP context accesor
        /// </summary>
        protected readonly IHttpContextAccessor _httpContextAccesor;

        /// <summary>
        /// Gets the HTTP context.
        /// </summary>
        /// <value>
        /// The HTTP context.
        /// </value>
        protected HttpContext HttpContext => _httpContextAccesor.HttpContext;

        /// <summary>
        /// Gets the request.
        /// </summary>
        /// <value>
        /// The request.
        /// </value>
        protected HttpRequest Request => _httpContextAccesor.HttpContext.Request;

        /// <summary>
        /// Gets the response.
        /// </summary>
        /// <value>
        /// The response.
        /// </value>
        protected HttpResponse Response => _httpContextAccesor.HttpContext.Response;

        /// <summary>
        /// Gets the user.
        /// </summary>
        /// <value>
        /// The user.
        /// </value>
        protected ClaimsPrincipal User => _httpContextAccesor.HttpContext.User;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseService"/> class.
        /// </summary>
        /// <param name="httpContextAccesor">The HTTP context accesor.</param>
        public BaseService(IHttpContextAccessor httpContextAccesor)
        {
            _httpContextAccesor = httpContextAccesor;
        }

        /// <summary>
        /// Sets the base value.
        /// </summary>
        /// <param name="model">The model.</param>
        /// <param name="id">The identifier.</param>
        /// <returns></returns>
        public BaseModel SetBaseValue(BaseModel model, string id)
        {
            if (!string.IsNullOrEmpty(id) && id != Guid.Empty.ToString())
            {
                model.UpdatedBy = User.Identity.Name;
                model.UpdatedOn = DateTime.UtcNow;
            }
            else
            {
                model.CreatedBy = User.Identity.Name;
                model.CreatedOn = DateTime.UtcNow;
            }

            return model;
        }

    }
}
