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
using System.Reflection;

namespace AB.API.HF.Service
{
    public class ServiceWorker
    {
        private log4net.ILog log = null;

        private readonly string apiAgentConnectionString = "";

        private readonly bool apiAgentPurgeEnabled = false;
        private readonly string apiAgentPurgeCronTab = "";
        private DateTime apiAgentPurgeNextOccurrence = DateTime.Now;

        private ABAPIAgent _apiAgent = null;

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");

            apiAgentConnectionString = ConfigurationManager.AppSettings["apiAgentConnectionString"];

            _apiAgent = new ABAPIAgent(
                Assembly.GetExecutingAssembly(),
                null,
                null,
                0,
                null,
                apiAgentConnectionString,
                null,
                null,
                null,
                null,
                null);

            apiAgentPurgeEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["apiAgentPurgeEnabled"]);
            apiAgentPurgeCronTab = ConfigurationManager.AppSettings["apiAgentPurgeCronTab"];
        }

        public void Do()
        {
            log.Info("starting...");

            if (apiAgentPurgeNextOccurrence < DateTime.Now || apiAgentPurgeNextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(apiAgentPurgeCronTab);
                apiAgentPurgeNextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));
                if (apiAgentPurgeEnabled)
                    ApiAgentPurge();
            }
        }

        /// <summary>
        /// Purge old user data
        /// </summary>
        private void ApiAgentPurge()
        {
            log.Info("ApiAgent Purge, starting...");
            try
            {
                _apiAgent.Purge();
            }
            catch
            {
                log.Error("Exception happened running ApiAgent Purge.");
            }
            log.Info("ApiAgent Purge, end.");
        }

    }
}
