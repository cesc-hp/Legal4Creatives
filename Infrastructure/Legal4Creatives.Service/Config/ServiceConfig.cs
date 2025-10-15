using Evince.Utility;
using Legal4Creatives.Data.Entity;
using Legal4Creatives.Model.Identity;
using Legal4Creatives.Service.Contract.Admin;
using Legal4Creatives.Service.Contract.Common;
using Legal4Creatives.Service.Contract.Stripe_Payment;
using Legal4Creatives.Service.Contract.User;
using Legal4Creatives.Service.Implementation.Admin;
using Legal4Creatives.Service.Implementation.Common;
using Legal4Creatives.Service.Implementation.Stripe_Payment;
using Legal4Creatives.Service.Implementation.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Legal4Creatives.Service.Config
{
    /// <summary>
    /// Service Config Class
    /// Created by :-Pranjal Chaudhari
    /// </summary>
    public static class ServiceConfig
    {
        /// <summary>
        /// Adds the service.
        /// </summary>
        /// <param name="services">The services.</param>
        public static void AddService(this IServiceCollection services)
        {
            // Get App Settings
            var serviceProvider = services.BuildServiceProvider();
            var settings = serviceProvider.GetService<IOptions<AppSettings>>().Value;

            // DbContext Configuration
            services.AddDbContext<LCContext>(options => options.UseMySQL(settings.ConnectionString));
            services.AddDbContext<ApplicationDbContext>(options => options.UseMySQL(settings.ConnectionString));

            // Identity Configuration
            services.AddDefaultIdentity<ApplicationUser>(options => {
                options.SignIn.RequireConfirmedEmail = true;
            })
                .AddRoles<ApplicationRole>()
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders();


            #region || *** Activation for Dependency Injection Admin Services *** ||
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<IWorkFlowEmailAdminService, WorkFlowEmailAdminService>();
            services.AddScoped<IAdminProfileService, AdminProfileService>();
            services.AddScoped<IFaqService, FaqService>();
            services.AddScoped<INewsLetterService, NewsLetterService>();
            services.AddScoped<ICmsService, CmsService>();
            services.AddScoped<IEmailTemplateService, EmailTemplateService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();
            services.AddScoped<IUserSubscriptionDetailService, UserSubscriptionDetailService>();
            services.AddScoped<IAdminIndustryService, AdminIndustryServce>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IUserFormTemplateDetailService, UserFormTemplateDetailService>();
            #endregion

            #region || *** Activation for Dependency Injection User Services *** ||
            services.AddScoped<IWorkFlowEmailUserService, WorkFlowEmailUserService>();
            services.AddScoped<ICmsManagementService, CmsManagementService>();
            services.AddScoped<IFaqManagementService, FaqManagementService>();
            services.AddScoped<IContactUsService, ContactUsService>();
            services.AddScoped<IUserRegistrationService, UserRegistrationService>();
            services.AddScoped<IUserProfileService, UserProfileService>();
            services.AddScoped<IUserSubscriptionService, UserSubscriptionService>();
            services.AddScoped<ILegalService, LegalService>();
            services.AddScoped<IUserFormService, UserFormService>();
            #endregion

            #region || *** Activation for Dependency Injection Common Service *** ||
            services.AddScoped<ICommonService, CommonService>();
            #endregion

            #region || *** Activation for Dependency Injection Stripe Payment Service *** ||
            services.AddScoped<IStripePaymentService, StripePaymentService>();
            #endregion
        }
    }
}
