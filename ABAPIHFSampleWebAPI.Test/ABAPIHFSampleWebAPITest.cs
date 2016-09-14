using AB.API.HF;
using AB.APIHFSample.Model;
using AB.Data.Model;
using NUnit.Framework;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        IABAPIControllerInjector injector = null;

        public ABAPIHFSampleWebAPITest()
        {
            Assembly application = Assembly.GetExecutingAssembly();

            bool isWebLoggerAccessEnabled = true;
            bool isWebLoggerErrorsEnabled = true;
            bool isWebLoggerExceptionsEnabled = true;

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

            injector = new ABAPIControllerInjector(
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
        }
    }
}
