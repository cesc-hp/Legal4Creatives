using Evince.EmailSender.Smtp;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Evince.EmailSender
{
    /// <summary>
    /// Email Service Collection Extensions
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds the email sender.
        /// </summary>
        /// <param name="services">The services.</param>
        /// <param name="options">The options.</param>
        public static void AddEmailSender(this IServiceCollection services, Action<object> options)
        {
            OptionsServiceCollectionExtensions.Configure(services, options);
            services.AddScoped<IEmailService, SmtpEmailService>();
        }
    }
}
