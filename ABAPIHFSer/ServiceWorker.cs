#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using NCrontab;
using System;
using System.Configuration;
using System.IO;
using System.Linq;

namespace AB.API.HF.Service
{
#if NETFRAMEWORK
    public class ServiceWorker
#else
    public class ServiceWorker : AB.Service.ABServiceBase
#endif
    {
        private log4net.ILog log = null;

        private readonly string apiModelConnectionString = "";

        private readonly bool apiModelUserCachePurgeEnabled = false;
        private readonly string apiModelUserCachePurgeCronTab = "";
        private DateTime apiModelUserCachePurgeNextOccurrence = DateTime.Now;

        private readonly bool log4netMongoDbPurgeEnabled = false;
        private readonly string log4netMongoDbPurgeCronTab = "";
        private DateTime log4netMongoDbPurgeNextOccurrence = DateTime.Now;
        private readonly string[] log4netMongoDbPurgeConnections = new string[] { };

        private readonly int log4netMongoDbPurgeDayback = 60;
        private IABAPIHFModel _model = null;

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");

            apiModelConnectionString = ConfigurationManager.AppSettings["apiModelConnectionString"];

            _model = new ABAPIHFModelMongo(apiModelConnectionString);

            apiModelUserCachePurgeEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["apiModelUserCachePurgeEnabled"]);
            apiModelUserCachePurgeCronTab = ConfigurationManager.AppSettings["apiModelUserCachePurgeCronTab"];

            log4netMongoDbPurgeEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["log4netMongoDbPurgeEnabled"]);
            log4netMongoDbPurgeCronTab = ConfigurationManager.AppSettings["log4netMongoDbPurgeCronTab"];
            log4netMongoDbPurgeConnections = ConfigurationManager.AppSettings["log4netMongoDbPurgeConnections"].Split('|').Where(r => !String.IsNullOrEmpty(r)).ToArray();
            log4netMongoDbPurgeDayback = Convert.ToInt16(ConfigurationManager.AppSettings["log4netMongoDbPurgeDayback"]);

#if !NETFRAMEWORK
            ServiceManager = new AB.Service.ABServiceManager(60, Do);
#endif
        }

        public void Do()
        {
            log.Info("starting...");

            if (apiModelUserCachePurgeNextOccurrence < DateTime.Now || apiModelUserCachePurgeNextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(apiModelUserCachePurgeCronTab);
                apiModelUserCachePurgeNextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));
                if (apiModelUserCachePurgeEnabled)
                    ApiModelUserCachePurge();
            }

            if (log4netMongoDbPurgeNextOccurrence < DateTime.Now || log4netMongoDbPurgeNextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(log4netMongoDbPurgeCronTab);
                log4netMongoDbPurgeNextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));
                if (log4netMongoDbPurgeEnabled)
                    Log4netMongoDbPurge();
            }
        }

        /// <summary>
        /// Purge old user data
        /// </summary>
        private void ApiModelUserCachePurge()
        {
            log.Info("ApiModelUserCache Purge, starting...");
            try
            {
                _model.UserCache.Purge();
            }
            catch
            {
                log.Error("Exception happened running ApiModelUserCache Purge.");
            }
            log.Info("ApiModelUserCache Purge, end.");
        }

        /// <summary>
        /// Purge old log data from log4net mongodb
        /// </summary>
        private void Log4netMongoDbPurge()
        {
            log.Info("Log4Net MongoDb Purge, starting...");
            try
            {
                //iterate all collections
                foreach (string connectionItem in log4netMongoDbPurgeConnections)
                {
                    //get connection string and collection name
                    string connectionString = connectionItem.Substring(0, connectionItem.Length - connectionItem.Split('/').Last().Length - 1);
                    string collectionName = connectionItem.Split('/').Last();

                    //instantiate the purger
                    Log4NetMongoDBPurger log4NetMongoDBPurger = new Log4NetMongoDBPurger(connectionString, collectionName, log4netMongoDbPurgeDayback);

                    //purge
                    log4NetMongoDBPurger.Purge();
                }

                _model.UserCache.Purge();
            }
            catch
            {
                log.Error("Exception happened running Log4Net MongoDb Purge.");
            }
            log.Info("Log4Net MongoDb Purge, end.");
        }
    }
}
