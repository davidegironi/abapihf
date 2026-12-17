using AB.API.HF;
using AB.APIHFSample.Model;
using AB.Permissions.Model;
using AB.Settings.Model;
using AB.UsersGroups.Model;
using MongoDB.Bson;
using MongoDB.Driver;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        private IABAPIControllerInjector _injector = null;

        private IMongoCollection<BsonDocument> _collection_logwebaccess = null;
        private IMongoCollection<BsonDocument> _collection_logweberrors = null;
        private IMongoCollection<BsonDocument> _collection_logwebexceptions = null;
        private IMongoCollection<BsonDocument> _collection_loggerevents = null;
        private IMongoCollection<BsonDocument> _collection_loggersql = null;

        private ABAPIHFSampleModel _APIHFSampleModel = null;
        private ABAPIHFSampleLoggedModel _APIHFSampleLoggedModel = null;

        private Assembly application = null;

        public ABAPIHFSampleWebAPITest()
        {
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            _modelPermissions = new ABPermissionsModel(false);
            _modelSettings = new ABSettingsModel(false);
            _modelUsersGroups = new ABUsersGroupsModel(false);

            //initialize logger mongo for test
            string loggerAccessConnectionString = ConfigurationManager.ConnectionStrings["loggerAccessConnectionString"].ConnectionString;
            IMongoDatabase logwebAccessDatabase = (new MongoClient(loggerAccessConnectionString)).GetDatabase(MongoUrl.Create(loggerAccessConnectionString).DatabaseName);
            _collection_logwebaccess = logwebAccessDatabase.GetCollection<BsonDocument>("log_webaccess");
            string loggerErrorsConnectionString = ConfigurationManager.ConnectionStrings["loggerErrorsConnectionString"].ConnectionString;
            IMongoDatabase logwebErrorsDatabase = (new MongoClient(loggerErrorsConnectionString)).GetDatabase(MongoUrl.Create(loggerErrorsConnectionString).DatabaseName);
            _collection_logweberrors = logwebErrorsDatabase.GetCollection<BsonDocument>("log_weberrors");
            string loggerExceptionsConnectionString = ConfigurationManager.ConnectionStrings["loggerExceptionsConnectionString"].ConnectionString;
            IMongoDatabase logwebExceptionsDatabase = (new MongoClient(loggerExceptionsConnectionString)).GetDatabase(MongoUrl.Create(loggerExceptionsConnectionString).DatabaseName);
            _collection_logwebexceptions = logwebExceptionsDatabase.GetCollection<BsonDocument>("log_webexceptions");
            string loggerEventsConnectionString = ConfigurationManager.AppSettings["loggerEventsConnectionString"];
            IMongoDatabase loggerEventsDatabase = (new MongoClient(loggerEventsConnectionString)).GetDatabase(MongoUrl.Create(loggerEventsConnectionString).DatabaseName);
            _collection_loggerevents = loggerEventsDatabase.GetCollection<BsonDocument>("log_loggerevents");
            string loggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"];
            IMongoDatabase loggerSQLDatabase = (new MongoClient(loggerSQLConnectionString)).GetDatabase(MongoUrl.Create(loggerSQLConnectionString).DatabaseName);
            _collection_loggersql = loggerSQLDatabase.GetCollection<BsonDocument>("log_loggersql");

            if (application == null)
            {
                try
                {
                    string applicationPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "ABAPIHFSampleWebAPI.dll");
                    if (!File.Exists(applicationPath))
                        applicationPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "ABAPIHFSampleWebAPI.exe");
                    application = Assembly.LoadFrom(applicationPath);
                }
                catch { }
            }
            if (application == null)
            {
                throw new Exception(TestContext.CurrentContext.TestDirectory);
            }

            _APIHFSampleModel = new ABAPIHFSampleModel(
                true,
                true,
                ConfigurationManager.AppSettings["loggerSQLConnectionString"].ToString(),
                null,
                application.GetName().Name,
                null,
                10,
                true);
            _APIHFSampleLoggedModel = new ABAPIHFSampleLoggedModel(
                true,
                true,
                ConfigurationManager.AppSettings["loggerSQLConnectionString"].ToString(),
                null,
                application.GetName().Name,
                null,
                10,
                true);

            _APIHFSampleLoggedModel.Table1.Remove(_APIHFSampleLoggedModel.Table1.List().ToArray());
            _APIHFSampleLoggedModel.Table2.Remove(_APIHFSampleLoggedModel.Table2.List().ToArray());
            _APIHFSampleLoggedModel.Table3.Remove(_APIHFSampleLoggedModel.Table3.List().ToArray());

            SetDefaultInjector();
        }

        /// <summary>
        /// Set the default injector
        /// </summary>
        public void SetDefaultInjector()
        {
            SetDefaultInjector(false);
        }

        /// <summary>
        /// Set the default injector
        /// </summary>
        /// <param name="loadUserLoginSample"></param>
        public void SetDefaultInjector(bool loadUserLoginSample)
        {
            //Injected Objects
            IDictionary<string, object> injObjects = new Dictionary<string, object>()
            {
                 { typeof(ABAPIHFSampleModel).Name, _APIHFSampleModel },
                 { typeof(ABAPIHFSampleLoggedModel).Name, _APIHFSampleLoggedModel }
            };

            string userLoginPath = ConfigurationManager.AppSettings["userLoginPath"].ToString();
            object[] userLoginArgs = ConfigurationManager.AppSettings.AllKeys.Where(key => key.StartsWith("userLoginArgs")).Select(key => ConfigurationManager.AppSettings[key]).ToArray();
            if (loadUserLoginSample)
            {
                userLoginPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "ABAPIHFSampleWebAPI.ABUserLogin.dll");
                userLoginArgs = new object[] { };
            }

            //API Injector config
            ABAPIControllerInjector.Config apiInjectorConfig = new ABAPIControllerInjector.Config()
            {
                Application = application,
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
                UserLoginPath = userLoginPath,
                UserLoginArgs = userLoginArgs,
                InjObjects = injObjects
            };

            _injector = ABAPIControllerInjector.BuildFromConfig(apiInjectorConfig);
        }

        private string GetRandomString(int length)
        {
            string ret = "";

            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            char[] stringT = new char[length];
            Random random = new Random((int)System.DateTime.Now.Ticks);
            for (int i = 0; i < stringT.Length; i++)
            {
                stringT[i] = chars[random.Next(chars.Length)];
            }
            ret = new String(stringT);

            return ret;
        }

    }
}