using AB.API.HF;
using AB.APIHFSample.Model;
using AB.Data.Model;
using Microsoft.Practices.Unity;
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
            bool isWebLoggerAccessEnabled = true;
            bool isWebLoggerErrorsEnabled = true;
            bool isWebLoggerExceptionsEnabled = true;

            ABAPIWebApiConfig.Register(config, isWebLoggerAccessEnabled, isWebLoggerExceptionsEnabled);

#if DEBUG
            bool isPermissionsEnabled = false;
            bool isSettingsEnabled = false;
#else
            bool isPermissionsEnabled = true;
            bool isSettingsEnabled = true;
#endif
            bool isLoggerEventsEnabled = true;
            bool isLoggerSQLEnabled = true;
            string apiAgentConnectionString = ConfigurationManager.AppSettings["apiAgentConnectionString"].ToString();
            string permissionsConnectionString = ConfigurationManager.AppSettings["permissionsConnectionString"].ToString();
            string settingsConnectionString = ConfigurationManager.AppSettings["settingsConnectionString"].ToString();
            string loggerEventsConnectionString = ConfigurationManager.AppSettings["loggerEventsConnectionString"].ToString();
            string loggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"].ToString();

            string userLoginPath = ConfigurationManager.AppSettings["userLoginPath"].ToString();
            object[] userLoginArgs = ConfigurationManager.AppSettings.AllKeys.Where(key => key.StartsWith("userLoginArgs")).Select(key => ConfigurationManager.AppSettings[key]).ToArray();
            GenericDataModel _dataModel = new ABAPIHFSampleModel(
                       true,
                       true,
                       ConfigurationManager.AppSettings["loggerSQLConnectionString"].ToString(),
                       null,
                       Assembly.GetExecutingAssembly().GetName().Name,
                       null,
                       10,
                       true);

            Assembly application = Assembly.GetExecutingAssembly();
            UnityContainer container = new UnityContainer();
            ABAPIInjectorInitializer.RegisterTypes(
                container,
                config,
                application,
                isWebLoggerAccessEnabled,
                isWebLoggerErrorsEnabled,
                isWebLoggerExceptionsEnabled,
                isPermissionsEnabled,
                isSettingsEnabled,
                isLoggerEventsEnabled,
                isLoggerSQLEnabled,
                apiAgentConnectionString,
                permissionsConnectionString,
                settingsConnectionString,
                loggerEventsConnectionString,
                loggerSQLConnectionString,
                userLoginPath,
                userLoginArgs,
                new Dictionary<string, object>() {
                    { typeof(ABAPIHFSampleModel).Name, _dataModel }
                });
            config.DependencyResolver = new ABAPIUnityResolver(container);

            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }

        public static IList<AB.Permissions.ABPermissionsClient.PermissionsSchema.Permission> GetPermissionsSchema()
        {
            return new ABAPIHFControllerPermissionsSchemaBuilder().BuildAndGetPermissionsSchema();
        }
        public static IList<AB.Settings.ABSettingsClient.SettingsSchema.Setting> GetSettingsSchema()
        {
            return new ABAPIHFControllerSettingsSchemaBuilder().BuildAndGetSettingsSchema();
        }
    }
}
