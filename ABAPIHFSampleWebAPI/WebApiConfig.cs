using AB.API.HF;
using AB.APIHFSample.Model;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;

namespace AB.APIHFSample.WebAPI
{
    public static class WebApiConfig
    {
        public static void RegisterServices(IServiceCollection services)
        {
            //Check license
            bool checkLicense = false;
            if (checkLicense)
                ABAPILicenseCheck.Check();

            bool isLoggerSQLEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["isLoggerSQLEnabled"]);
            string loggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"];

            //Injected Objects
            IDictionary<string, object> injObjects = new Dictionary<string, object>()
            {
                 { typeof(ABAPIHFSampleModel).Name, new ABAPIHFSampleModel(
                       true,
                       isLoggerSQLEnabled,
                       loggerSQLConnectionString,
                       null,
                       Assembly.GetExecutingAssembly().GetName().Name,
                       null,
                       10,
                       true) },
                 { typeof(ABAPIHFSampleLoggedModel).Name, new ABAPIHFSampleLoggedModel(
                       true,
                       isLoggerSQLEnabled,
                       loggerSQLConnectionString,
                       null,
                       Assembly.GetExecutingAssembly().GetName().Name,
                       null,
                       10,
                       true) }
            };

            //API Injector config
            ABAPIControllerInjector.Config apiInjectorConfig = new ABAPIControllerInjector.Config()
            {
                Application = Assembly.GetExecutingAssembly(),
                IsWebLoggerAccessEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["isWebLoggerAccessEnabled"].ToString()),
                IsWebLoggerErrorsEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["isWebLoggerErrorsEnabled"].ToString()),
                IsWebLoggerExceptionsEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["isWebLoggerExceptionsEnabled"].ToString()),
                IsPermissionsEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["isPermissionsEnabled"].ToString()),
                IsSettingsEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["isSettingsEnabled"].ToString()),
                IsConcurrencyHelperEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["isConcurrencyHelperEnabled"].ToString()),
                IsLoggerEventsEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["isLoggerEventsEnabled"].ToString()),
                IsLoggerSQLEnabled = isLoggerSQLEnabled,
                TokenSecret = ConfigurationManager.AppSettings["tokenSecret"].ToString(),
                TokenAudience = ConfigurationManager.AppSettings["tokenAudience"].ToString(),
                TokenExpiresdaysString = ConfigurationManager.AppSettings["tokenExpiresdays"].ToString(),
                UsercacheExpiresdaysString = ConfigurationManager.AppSettings["usercacheExpiresdays"].ToString(),
                APIModelConnectionString = ConfigurationManager.AppSettings["apiModelConnectionString"].ToString(),
                PermissionsConnectionString = ConfigurationManager.AppSettings["permissionsConnectionString"].ToString(),
                PermissionsRefreshhoursString = ConfigurationManager.AppSettings["permissionsRefreshhoursString"].ToString(),
                SettingsConnectionString = ConfigurationManager.AppSettings["settingsConnectionString"].ToString(),
                ConcurrencyHelperConnectionString = ConfigurationManager.AppSettings["concurrencyHelperConnectionString"].ToString(),
                LoggerEventsConnectionString = ConfigurationManager.AppSettings["loggerEventsConnectionString"].ToString(),
                LoggerSQLConnectionString = loggerSQLConnectionString,
                UserLoginPath = ConfigurationManager.AppSettings["userLoginPath"].ToString(),
                UserLoginArgs = ConfigurationManager.AppSettings.AllKeys.Where(key => key.StartsWith("userLoginArgs")).Select(key => ConfigurationManager.AppSettings[key]).ToArray(),
                InjObjects = injObjects
            };

            ABAPIWebApiConfig.RegisterServices(services, apiInjectorConfig,
                apiInjectorConfig.IsWebLoggerAccessEnabled, apiInjectorConfig.IsWebLoggerExceptionsEnabled);
        }

        public static void Configure(IApplicationBuilder app)
        {
#if NET472
            app.UseMvc(routes =>
            {
                routes.MapRoute("DataActions", "api/{controller}/{action}");
                routes.MapRoute("DefaultApi", "api/{controller}/{id?}");
                routes.MapRoute("NotFound", "{*path}", new { controller = "ABAPINotFound", action = "NotFound" });
            });
#else
            app.UseRouting();
            app.UseEndpoints(endpoints => ABAPIWebApiConfig.MapRoutes(endpoints, "api"));
#endif
        }

        /// <summary>
        /// Get the permissions schema
        /// </summary>
        /// <returns></returns>
        public static IList<AB.Permissions.ABPermissionsClient.PermissionsSchema.Permission> GetPermissionsSchema()
        {
            return new ABAPIHFControllerPermissionsSchemaBuilder().BuildAndGetPermissionsSchema();
        }

        /// <summary>
        /// Get the settings schema
        /// </summary>
        /// <returns></returns>
        public static IList<AB.Settings.ABSettingsClient.SettingsSchema.Setting> GetSettingsSchema()
        {
            return new ABAPIHFControllerSettingsSchemaBuilder().BuildAndGetSettingsSchema();
        }
    }
}
