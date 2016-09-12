#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Web.Http;
using System.Web.Http.ExceptionHandling;

namespace AB.API.HF
{
    public class ABAPIWebApiConfig
    {
        /// <summary>
        /// Register main Serivces and Filters
        /// </summary>
        /// <param name="config"></param>
        /// <param name="isWebLoggerAccessEnabled"></param>
        /// <param name="isWebLoggerExceptionsEnabled"></param>
        public static void Register(HttpConfiguration config, bool isWebLoggerAccessEnabled, bool isWebLoggerExceptionsEnabled)
        {
            //register the exception handler
            config.Services.Replace(typeof(IExceptionHandler), new ABAPIExceptionHandler(isWebLoggerExceptionsEnabled));

            //register the logger access filter
            if (isWebLoggerAccessEnabled)
                config.Filters.Add(new ABAPIAccessLogger());

            //reload the app config on DEBUG
            ABAPIAppConfig.ChangeWebConfigOnDebug();
        }
    }
}
