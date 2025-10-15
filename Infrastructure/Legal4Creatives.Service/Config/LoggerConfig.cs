using Evince.Utility;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Serilog;

namespace Legal4Creatives.Service.Config
{
    public static class LoggerConfig
    {
        public static void AddLogService(this IServiceCollection services)
        {

            var serviceProvider = services.BuildServiceProvider();
            var appSetting = serviceProvider.GetService<IOptions<Logger>>().Value;

            Log.Logger = new LoggerConfiguration()
                    .WriteTo.MySQL(appSetting.ConnectionString, appSetting.TableName, Serilog.Events.LogEventLevel.Error, true, 1)
                    .CreateLogger();
        }
    }
}
