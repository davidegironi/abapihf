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

namespace AB.API.HF.Service
{
    public class ServiceWorker
    {
        private log4net.ILog log = null;

        private readonly string apiModelConnectionString = "";

        private readonly bool apiModelUserCachePurgeEnabled = false;
        private readonly string apiModelUserCachePurgeCronTab = "";
        private DateTime apiModelUserCachePurgeNextOccurrence = DateTime.Now;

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

    }
}
