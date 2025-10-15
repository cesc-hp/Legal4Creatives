using Evince.EmailSender;
using Evince.FileUploader;
using Evince.Utility;
using Legal4Creatives.Filter;
using Legal4Creatives.Service.Config;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.CookiePolicy;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Net;
using Vereyon.Web;

namespace Legal4Creatives
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            _env = env;
        }

        public IConfiguration Configuration { get; }
        private readonly IWebHostEnvironment _env;
        // This method gets called by the runtime. Use this method to add services to the container.


        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<AppSettings>(Configuration.GetSection("AppSettings"));
            services.Configure<Logger>(Configuration.GetSection("Logger"));
            services.Configure<FileStorageSettings>(Configuration.GetSection(nameof(FileStorageSettings)));
            services.Configure<EmailSettings>(Configuration.GetSection("EmailSettings"));
            services.Configure<StripeSettings>(Configuration.GetSection("StripeSettings"));
            services.Configure<GoogleAuthLoginGmailSettings>(Configuration.GetSection("GoogleAuthLoginGmailSettings"));
            services.AddScoped<IFlashMessage, FlashMessage>();
            services.AddHttpClient();

            
            // DI for Service Layer
            services.AddService();

            // Add External Authentication Code from here
            var googleAuthSettings = Configuration.GetSection(nameof(GoogleAuthLoginGmailSettings)).Get<GoogleAuthLoginGmailSettings>();
            services.AddAuthentication()
                    .AddGoogle(options =>
                    {
                        options.ClientId = googleAuthSettings.ClientId;
                        options.ClientSecret = googleAuthSettings.ClientSecret;
                    });


          
            // File Uploader Service
            //if (_env.IsDevelopment())
            //{
            var fileStorageSettings = Configuration.GetSection(nameof(FileStorageSettings)).Get<FileStorageSettings>();
                services.AddFileUploader(options => { options = Configuration.GetSection("FileStorageSettings").Value; }, fileStorageSettings.DefaultUploader);
            //}
            //else
            //{
            //    services.AddFileUploader(options => { options = Configuration.GetSection("AWSS3Settings").Value; }, "AWS");
            //}
            services.AddLogService();
            services.AddEmailSender(options => { options = Configuration.GetSection("EmailSettings").Value; });
            services.AddControllersWithViews().AddRazorRuntimeCompilation().AddNewtonsoftJson();
            services.AddRazorPages();
            services.AddRouting(options => options.LowercaseUrls = true);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseDatabaseErrorPage();
            }
            else
            {
                // this status code is good and best practice to use it 
                // retains the url and also show the client the error status code
                app.UseStatusCodePagesWithReExecute("/Home/Error");
                //app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseForwardedHeaders();
            app.UseStaticFiles();

            app.UseRouting();

            // add cookie policy
            app.UseCookiePolicy();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapRazorPages();
            });
        }
    }
}
