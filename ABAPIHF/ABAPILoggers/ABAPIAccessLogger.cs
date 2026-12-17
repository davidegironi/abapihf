#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion
using Microsoft.AspNetCore.Mvc.Filters;
using System.Threading.Tasks;

namespace AB.API.HF
{
    public class ABAPIAccessLogger : IAsyncActionFilter
    {
        ABAPIWebLogger WebLogger = null;

        public ABAPIAccessLogger()
        {
            WebLogger = new ABAPIWebLogger(true, false, false);
        }

        /// <summary>
        /// Log an access
        /// </summary>
        /// <param name="context"></param>
        /// <param name="next"></param>
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            await next();
            WebLogger.LogAccess(context.HttpContext);
        }

    }
}
