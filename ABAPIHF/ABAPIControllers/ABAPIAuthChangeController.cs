#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Linq;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

namespace AB.API.HF.Controllers
{
    public class ABAPIAuthChangeController : GenericController
    {
        /// <summary>
        /// Post response
        /// </summary>
        public class PostResponse
        {
            public string[] messages { get; set; }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="injector"></param>
        public ABAPIAuthChangeController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        /// <summary>
        /// Recover a parameter
        /// </summary>
        /// <param name="body"></param>
        /// <returns></returns>
        [HttpPost]
        public HttpResponseMessage Post(HttpRequestMessage request, [FromBody]object body)
        {
            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            string[] messages = new string[] { };
            string[] errors = new string[] { };
            string[] errorst = new string[] { };

            //try to Change a parameter
            if (APIAgent.ChangeParameter(body.ToString(), ref messages, ref errorst))
                return APIResponder.WriteOK(request, new PostResponse()
                {
                    messages = messages
                });
            else
            {
                if (errorst != null && errorst.Count() > 0)
                    errors = errors.Concat(errorst).ToArray();
                else
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.ChangeParameterErrorUnknown }).ToArray();

                return APIResponder.WriteInternalServerError(request, errors);
            }
        }
    }

}