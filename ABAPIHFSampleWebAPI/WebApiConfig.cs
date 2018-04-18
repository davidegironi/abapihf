using AB.API.HF;
using AB.APIHFSample.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Web.Http;

namespace AB.APIHFSample.WebAPI
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
#if DEBUG
            //reload the app config on DEBUG
            ABAPIAppConfig.Change("bin\\Web.config");
#endif

            //Register services
            ABAPIWebApiConfig.RegisterServices(config, Convert.ToBoolean(ConfigurationManager.AppSettings["isWebLoggerAccessEnabled"].ToString()), Convert.ToBoolean(ConfigurationManager.AppSettings["isWebLoggerExceptionsEnabled"].ToString()));

            //Check license
            bool checkLicense = false;
            if (checkLicense)
                ABAPILicenseCheck.Check();

            //Injected Objects
            IDictionary<string, object> injObjects = new Dictionary<string, object>()
            {
                 { typeof(ABAPIHFSampleModel).Name, new ABAPIHFSampleModel(
                       true,
                       true,
                       ConfigurationManager.AppSettings["loggerSQLConnectionString"].ToString(),
                       null,
                       Assembly.GetExecutingAssembly().GetName().Name,
                       null,
                       10,
                       true) },
                 { typeof(ABAPIHFSampleLoggedModel).Name, new ABAPIHFSampleLoggedModel(
                       true,
                       true,
                       ConfigurationManager.AppSettings["loggerSQLConnectionString"].ToString(),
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
                IsLoggerSQLEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["isLoggerSQLEnabled"].ToString()),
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
                LoggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"].ToString(),
                UserLoginPath = ConfigurationManager.AppSettings["userLoginPath"].ToString(),
                UserLoginArgs = ConfigurationManager.AppSettings.AllKeys.Where(key => key.StartsWith("userLoginArgs")).Select(key => ConfigurationManager.AppSettings[key]).ToArray(),
                InjObjects = injObjects
            };

            //Depedency injector
            ABAPIWebApiConfig.Inject(config, apiInjectorConfig);

            //Map routes
            ABAPIWebApiConfig.MapRoutes(config, "api");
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
