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
        /// <param name="o"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteOK(IList<object> o)
        {
            HttpRequestMessage request = ABAPIHttpHelper.BuildHttpRequestMessage();
            return WriteOK(request, (IList<object>)o);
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
        /// Write a OK respose
        /// </summary>
        /// <param name="o"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteOK(object o)
        {
            HttpRequestMessage request = ABAPIHttpHelper.BuildHttpRequestMessage();
            return WriteOK(request, (object)o);
        }

        /// <summary>
        /// Write a error code response
        /// </summary>
        /// <param name="statusCode"></param>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        private HttpResponseMessage WriteErrorsGeneric(HttpStatusCode statusCode, HttpRequestMessage request, string[] errors)
        {
            HttpResponseMessage ret = request.CreateResponse(statusCode, new
            {
                errors = errors
            });
            if (WebLogger != null && WebLogger.IsWebLoggerErrorsEnabled)
                WebLogger.LogError(request, null, ret, errors);
            return ret;
        }

        /// <summary>
        /// Write a Forbidden respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="o"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteForbidden(HttpRequestMessage request, string[] errors)
        {
            return WriteErrorsGeneric(HttpStatusCode.Forbidden, request, errors);
        }

        /// <summary>
        /// Write a Forbidden respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteForbidden(string[] errors)
        {
            HttpRequestMessage request = ABAPIHttpHelper.BuildHttpRequestMessage();
            return WriteForbidden(request, errors);
        }

        /// <summary>
        /// Write a NotFound respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteNotFound(HttpRequestMessage request, string[] errors)
        {
            return WriteErrorsGeneric(HttpStatusCode.NotFound, request, errors);
        }

        /// <summary>
        /// Write a NotFound respose
        /// </summary>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteNotFound(string[] errors)
        {
            HttpRequestMessage request = ABAPIHttpHelper.BuildHttpRequestMessage();
            return WriteNotFound(request, errors);
        }

        /// <summary>
        /// Write a BadRequest respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteBadRequest(HttpRequestMessage request, string[] errors)
        {
            return WriteErrorsGeneric(HttpStatusCode.BadRequest, request, errors);
        }

        /// <summary>
        /// Write a BadRequest respose
        /// </summary>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteBadRequest(string[] errors)
        {
            HttpRequestMessage request = ABAPIHttpHelper.BuildHttpRequestMessage();
            return WriteBadRequest(request, errors);
        }

        /// <summary>
        /// Write a Conflict respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="o"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteConflict(HttpRequestMessage request, string[] errors)
        {
            return WriteErrorsGeneric(HttpStatusCode.Conflict, request, errors);
        }

        /// <summary>
        /// Write a Forbidden respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteConflict(string[] errors)
        {
            HttpRequestMessage request = ABAPIHttpHelper.BuildHttpRequestMessage();
            return WriteConflict(request, errors);
        }

        /// <summary>
        /// Write a InternalServerError respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteInternalServerError(HttpRequestMessage request, string[] errors)
        {
            return WriteErrorsGeneric(HttpStatusCode.InternalServerError, request, errors);
        }

        /// <summary>
        /// Write a InternalServerError respose
        /// </summary>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteInternalServerError(string[] errors)
        {
            HttpRequestMessage request = ABAPIHttpHelper.BuildHttpRequestMessage();
            return WriteInternalServerError(request, errors);
        }

        /// <summary>
        /// Write a ServiceUnavailable respose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteServiceUnavailable(HttpRequestMessage request, string[] errors)
        {
            return WriteErrorsGeneric(HttpStatusCode.ServiceUnavailable, request, errors);
        }

        /// <summary>
        /// Write a ServiceUnavailable respose
        /// </summary>
        /// <param name="errors"></param>
        /// <returns></returns>
        public HttpResponseMessage WriteServiceUnavailable(string[] errors)
        {
            HttpRequestMessage request = ABAPIHttpHelper.BuildHttpRequestMessage();
            return WriteServiceUnavailable(request, errors);
        }
    }
}