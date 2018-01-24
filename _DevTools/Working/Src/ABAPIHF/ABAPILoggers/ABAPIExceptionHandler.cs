#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Results;

namespace AB.API.HF
{
    public class ABAPIExceptionHandler : IExceptionHandler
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
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public virtual Task HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken)
        {
            if (!ShouldHandle(context))
            {
                return Task.FromResult(0);
            }
            return HandleAsyncCore(context, cancellationToken);
        }

        /// <summary>
        /// Exception handler core asyc
        /// </summary>
        /// <param name="context"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public virtual Task HandleAsyncCore(ExceptionHandlerContext context, CancellationToken cancellationToken)
        {
            HandleCore(context);
            return Task.FromResult(0);
        }

        /// <summary>
        /// Exception handler core
        /// </summary>
        /// <param name="context"></param>
        public virtual void HandleCore(ExceptionHandlerContext context)
        {
            //get exception string
            string exceptionTrace = "";
            try
            {
                ABAPIWebLogger.GetExceptionString(ref exceptionTrace, 0, context.Exception);
            }
            catch
            { }

            //try to emit exception
            HttpResponseMessage response = null;
            try
            {
                response = (new ABAPIResponder(WebLogger)).WriteInternalServerError(context.Request, new string[] { exceptionTrace });
                context.Result = new ResponseMessageResult(response);
            }
            catch
            { }

            //try to log exception
            try
            {
                if (WebLogger != null && WebLogger.IsWebLoggerExceptionsEnabled)
                    WebLogger.LogException(context.Request, response, context.Exception);
            }
            catch
            { }
        }

        /// <summary>
        /// Check if exception has to be handled
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public virtual bool ShouldHandle(ExceptionHandlerContext context)
        {
            return context.ExceptionContext.CatchBlock.IsTopLevel;
        }
    }
}
