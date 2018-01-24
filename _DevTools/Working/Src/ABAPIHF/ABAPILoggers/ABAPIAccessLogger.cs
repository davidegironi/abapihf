#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Web.Http.Filters;

namespace AB.API.HF
{
    public class ABAPIAccessLogger : ActionFilterAttribute
    {
        ABAPIWebLogger WebLogger = null;

        public ABAPIAccessLogger()
        {
            WebLogger = new ABAPIWebLogger(true, false, false);
        }

        /// <summary>
        /// Log an access
        /// </summary>
        /// <param name="actionExecutedContext"></param>
        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            base.OnActionExecuted(actionExecutedContext);
            WebLogger.LogAccess();
        }

    }
}
