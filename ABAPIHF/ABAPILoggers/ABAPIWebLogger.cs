#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using log4net;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Script.Serialization;

namespace AB.API.HF
{
    public class ABAPIWebLogger
    {
        // Log4Net configuration filename
        public const string Log4netConfigurationFilename = "Config.log4net";

        // Log4Net
        public log4net.ILog LoggerAccess { get; set; }
        public log4net.ILog LoggerErrors { get; set; }
        public log4net.ILog LoggerExceptions { get; set; }

        /// <summary>
        /// Check LogAccess enabled status
        /// </summary>
        public bool IsWebLoggerAccessEnabled { get; private set; }

        /// <summary>
        /// Check LogErrors enabled status
        /// </summary>
        public bool IsWebLoggerErrorsEnabled { get; private set; }

        /// <summary>
        /// Check LogExceptions enabled status
        /// </summary>
        public bool IsWebLoggerExceptionsEnabled { get; private set; }

        /// <summary>
        /// Exception String Builder max depth
        /// </summary>
        private const int ExceptionStringBuilderMaxDepth = 10;

        public ABAPIWebLogger(bool isWebLoggerAccessEnabled, bool isWebLoggerErrorsEnabled, bool isWebLoggerExceptionsEnabled)
        {
            IsWebLoggerAccessEnabled = isWebLoggerAccessEnabled;
            IsWebLoggerErrorsEnabled = isWebLoggerErrorsEnabled;
            IsWebLoggerExceptionsEnabled = isWebLoggerExceptionsEnabled;

            if (IsWebLoggerAccessEnabled || IsWebLoggerErrorsEnabled || IsWebLoggerExceptionsEnabled)
            {
                try
                {
                    log4net.Config.XmlConfigurator.Configure(new FileInfo(HttpRuntime.AppDomainAppPath + "\\bin\\" + Log4netConfigurationFilename));
                }
                catch
                {
                    if (File.Exists(Log4netConfigurationFilename))
                        log4net.Config.XmlConfigurator.Configure(new FileInfo(Log4netConfigurationFilename));
                }
            }
            if (IsWebLoggerAccessEnabled)
                LoggerAccess = log4net.LogManager.GetLogger("LoggerAccess");
            if (IsWebLoggerErrorsEnabled)
                LoggerErrors = log4net.LogManager.GetLogger("LoggerErrors");
            if (IsWebLoggerExceptionsEnabled)
                LoggerExceptions = log4net.LogManager.GetLogger("LoggerExceptions");
        }

        /// <summary>
        /// Log an Access
        /// </summary>
        /// <param name="request"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        public void LogAccess()
        {
            if (!IsWebLoggerAccessEnabled)
                return;

            //try get message
            string logMessage = null;
            try
            {
                logMessage = String.Format("{0} - {1} {2}", HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"].ToString(), HttpContext.Current.Request.HttpMethod, HttpContext.Current.Request.Url);
            }
            catch { }

            //try log access
            try
            {
                LoggerAccess.Info(logMessage);
            }
            catch { }
        }

        /// <summary>
        /// Log an Errors
        /// </summary>
        /// <param name="request"></param>
        /// <param name="reqbody"></param>
        /// <param name="response"></param>
        /// <param name="errors"></param>
        public void LogError(HttpRequestMessage request, object reqbody, HttpResponseMessage response, string[] errors)
        {
            if (!IsWebLoggerErrorsEnabled)
                return;

            //try generate meta
            try
            {
                ThreadContext.Properties["meta"] = new JavaScriptSerializer().Serialize(new
                {
                    status = (response != null ? response.StatusCode : HttpStatusCode.SeeOther),
                    uri = (request != null ? request.RequestUri : null),
                    header = (request != null ? ABAPIHttpHelper.HeadersToDictionary(request.Headers) : null),
                    reqbody = (reqbody != null ? reqbody : (request != null && request.Content != null ? request.Content.ReadAsStringAsync().Result : null)),
                    resbody = (response != null ? response.Content.ReadAsStringAsync().Result : null)
                });
            }
            catch
            { }
            //try to generate errors
            try
            {
                ThreadContext.Properties["errors"] = new JavaScriptSerializer().Serialize(new
                {
                    errors = errors
                });
            }
            catch
            { }

            //try log exception
            try
            {
                LoggerErrors.Error(String.Format("Error {0}.{1}", response != null ? response.StatusCode : HttpStatusCode.InternalServerError, (errors != null && errors.Length > 0 ? " " + String.Join(" ", errors) : null)));
            }
            catch { }
        }

        /// <summary>
        /// Log an Errors
        /// </summary>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <param name="errors"></param>
        public void LogError(HttpRequestMessage request, HttpResponseMessage response, string[] errors)
        {
            LogError(request, null, response, errors);
        }

        /// <summary>
        /// Log an Exception
        /// </summary>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <param name="ex"></param>
        public void LogException(HttpRequestMessage request, HttpResponseMessage response, Exception ex)
        {
            if (!IsWebLoggerExceptionsEnabled)
                return;

            //get exception string
            string exceptionTrace = "";
            GetExceptionString(ref exceptionTrace, 0, ex);

            //try generate meta
            try
            {
                //generate meta
                ThreadContext.Properties["meta"] = new JavaScriptSerializer().Serialize(new
                {
                    uri = (request != null ? request.RequestUri : null),
                    header = (request != null ? ABAPIHttpHelper.HeadersToDictionary(request.Headers) : null),
                    reqbody = (request != null ? request.Content.ReadAsStringAsync().Result : null),
                    resbody = (response != null ? response.Content.ReadAsStringAsync().Result : null),
                });
            }
            catch { }

            //try log exception
            try
            {
                LoggerExceptions.Error(ex.Message);
            }
            catch { }
        }

        /// <summary>
        /// Build the Exception string
        /// </summary>
        /// <param name="s"></param>
        /// <param name="depth"></param>
        /// <param name="ex"></param>
        public static void GetExceptionString(ref string s, int depth, Exception ex)
        {
            if (ex == null)
            {
                s += "EXCEPTIONERR   : No Exception found." + Environment.NewLine;
            }
            else
            {
                if (depth < ExceptionStringBuilderMaxDepth)
                {
                    if (depth > 0)
                    {
                        s += "INNEREXCEPTION   " + depth + Environment.NewLine;
                    }
                    s += "MESSAGE        : " + ex.Message + Environment.NewLine;
                    s += "SOURCE         : " + ex.Source + Environment.NewLine;
                    s += "TARGETSITE     : " + ex.TargetSite + Environment.NewLine;
                    s += "STACKTRACE     : " + Environment.NewLine + ex.StackTrace.ToString() + Environment.NewLine;
                    if (ex.InnerException != null)
                    {
                        s += "-------------------------------------------------------" + Environment.NewLine;
                        s += Environment.NewLine;
                        depth++;
                        try
                        {
                            GetExceptionString(ref s, depth, ex.InnerException);
                        }
                        catch
                        {
                            s += "EXCEPTIONERR   : There was an error loading this exception." + Environment.NewLine;
                        }
                    }
                }
            }
        }
    }
}