#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Collections.Generic;
using System.Net;
using System.Net.Http;

namespace AB.API.HF
{
    public class ABAPIResponder
    {
        /// <summary>
        /// Logger
        /// </summary>
        public ABAPIWebLogger WebLogger { get; private set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="webLogger"></param>
        public ABAPIResponder(ABAPIWebLogger webLogger)
        {
            WebLogger = webLogger;
        }

        /// <summary>
        /// Write a OK respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="o"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteOK(HttpRequestMessage request, IList<object> o)
        {
            return request.CreateResponse(HttpStatusCode.OK, o);
        }

        /// <summary>
        /// Write a OK respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="o"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteOK(HttpRequestMessage request, object o)
        {
            return request.CreateResponse(HttpStatusCode.OK, o);
        }

        /// <summary>
        /// Write a Forbidden respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="o"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteForbidden(HttpRequestMessage request, string[] errors)
        {
            HttpResponseMessage ret = request.CreateResponse(HttpStatusCode.Forbidden, new
            {
                errors = errors
            });
            if (WebLogger != null && WebLogger.IsWebLoggerErrorsEnabled)
                WebLogger.LogError(request, null, ret, errors);
            return ret;
        }

        /// <summary>
        /// Write a NotFound respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteNotFound(HttpRequestMessage request, string[] errors)
        {
            HttpResponseMessage ret = request.CreateResponse(HttpStatusCode.NotFound, new
            {
                errors = errors
            });
            if (WebLogger != null && WebLogger.IsWebLoggerErrorsEnabled)
                WebLogger.LogError(request, null, ret, errors);
            return ret;
        }

        /// <summary>
        /// Write a InternalServerError respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteInternalServerError(HttpRequestMessage request, string[] errors)
        {
            HttpResponseMessage ret = request.CreateResponse(HttpStatusCode.InternalServerError, new
            {
                errors = errors
            });
            if (WebLogger != null && WebLogger.IsWebLoggerErrorsEnabled)
                WebLogger.LogError(request, null, ret, errors);
            return ret;
        }

        /// <summary>
        /// Write a ServiceUnavailable respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteServiceUnavailable(HttpRequestMessage request, string[] errors)
        {
            HttpResponseMessage ret = request.CreateResponse(HttpStatusCode.ServiceUnavailable, new
            {
                errors = errors
            });
            if (WebLogger != null && WebLogger.IsWebLoggerErrorsEnabled)
                WebLogger.LogError(request, null, ret, errors);
            return ret;
        }
    }
}