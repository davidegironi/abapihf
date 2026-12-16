#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Threading.Tasks;

namespace AB.API.HF
{
    public class ABAPIExceptionHandler : IAsyncExceptionFilter
    {
        internal ABAPIWebLogger WebLogger { get; private set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="isWebLoggerExceptionsEnabled"></param>
        public ABAPIExceptionHandler(bool isWebLoggerExceptionsEnabled)
        {
            WebLogger = new ABAPIWebLogger(false, false, isWebLoggerExceptionsEnabled);
        }

        /// <summary>
        /// Exception handler async
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public virtual Task OnExceptionAsync(ExceptionContext context)
        {
            string exceptionTrace = "";
            try
            {
                ABAPIWebLogger.GetExceptionString(ref exceptionTrace, 0, context.Exception);
            }
            catch
            { }

            try
            {
                if (WebLogger != null && WebLogger.IsWebLoggerExceptionsEnabled)
                    WebLogger.LogException(context.HttpContext, context.Exception);
            }
            catch
            { }

            context.Result = new ObjectResult(new { errors = new[] { exceptionTrace } })
            {
                StatusCode = 500
            };
            context.ExceptionHandled = true;
            return Task.CompletedTask;
        }
    }
}
