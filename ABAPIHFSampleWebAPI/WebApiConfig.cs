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
            Assembly application = Assembly.GetExecutingAssembly();
#if DEBUG
            bool isPermissionsEnabled = false;
            bool isSettingsEnabled = false;
            bool isLoggerEnabled = false;
#else
            bool isPermissionsEnabled = true;
            bool isSettingsEnabled = false;
            bool isLoggerEnabled= false;
#endif
            string apiAgentConnectionString = ConfigurationManager.AppSettings["apiAgentConnectionString"].ToString();
            string permissionsConnectionString = ConfigurationManager.AppSettings["permissionsConnectionString"].ToString();
            string settingsConnectionString = ConfigurationManager.AppSettings["settingsConnectionString"].ToString();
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

            UnityContainer container = new UnityContainer();
            ABAPIInjectorInitializer.RegisterTypes(
                container,
                config,
                application,
                isPermissionsEnabled,
                isSettingsEnabled,
                isLoggerEnabled,
                apiAgentConnectionString,
                permissionsConnectionString,
                settingsConnectionString,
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
