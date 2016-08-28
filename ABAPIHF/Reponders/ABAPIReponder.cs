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
        public ABAPIResponder()
        { }

        public class ABAPIResponderError
        {
            public string[] errors { get; set; }
        }

        public HttpResponseMessage WriteOK(HttpRequestMessage request, IList<object> o)
        {
            return request.CreateResponse(HttpStatusCode.OK, o);
        }

        public HttpResponseMessage WriteOK(HttpRequestMessage request, object o)
        {
            return request.CreateResponse(HttpStatusCode.OK, o);
        }

        public HttpResponseMessage WriteForbidden(HttpRequestMessage request, string[] errors)
        {
            return request.CreateResponse(HttpStatusCode.Forbidden, new ABAPIResponderError()
                {
                    errors = errors
                });
        }

        public HttpResponseMessage WriteNotFound(HttpRequestMessage request, string[] errors)
        {
            return request.CreateResponse(HttpStatusCode.NotFound, new ABAPIResponderError()
            {
                errors = errors
            });
        }

        public HttpResponseMessage WriteInternalServerError(HttpRequestMessage request, string[] errors)
        {
            return request.CreateResponse(HttpStatusCode.InternalServerError, new ABAPIResponderError()
            {
                errors = errors
            });
        }

        public HttpResponseMessage WriteServiceUnavailable(HttpRequestMessage request, string[] errors)
        {
            return request.CreateResponse(HttpStatusCode.ServiceUnavailable, new ABAPIResponderError()
            {
                errors = errors
            });
        }

    }
}