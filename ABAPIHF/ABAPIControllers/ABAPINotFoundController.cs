#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Net;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace AB.API.HF.Controllers
{
    public class ABAPINotFoundController : ControllerBase
    {
        [ActionName("NotFound")]
        [HttpGet, HttpPost, HttpPut, HttpDelete, HttpHead, HttpOptions, AcceptVerbs("PATCH")]
        public HttpResponseMessage Get()
        {
            //output the not found message
            HttpRequestMessage request = ABAPIHttpHelper.BuildHttpRequestMessage();
            HttpResponseMessage ret = request.CreateResponse(HttpStatusCode.NotFound, new
            {
                errors = new string[] { ABAPIAgentMessages.NotFound }
            });
            return ret;
        }
    }
}
