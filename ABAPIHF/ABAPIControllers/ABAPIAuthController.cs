#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq;
using System.Net.Http;
using System.Web.Http;

namespace AB.API.HF.Controllers
{
    public class ABAPIAuthController : GenericController
    {
        /// <summary>
        /// Check if the refresh login token expires days can be set by user
        /// </summary>
        public bool CanRefreshLoginTokenExpiresdays { get; set; }

        /// <summary>
        /// Get response
        /// </summary>
        public class GetResponse
        {
            public bool islogin { get; set; }
        }

        /// <summary>
        /// Post response
        /// </summary>
        public class PostResponse
        {
            public bool islogin { get; set; }
            public string token { get; set; }
        }

        /// <summary>
        /// Delete response
        /// </summary>
        public class DeleteResponse
        {
            public bool islogin { get; set; }
        }

        /// <summary>
        /// Put request
        /// </summary>
        public class PutRequest
        {
            public Nullable<int> expiresdays { get; set; }
        }

        /// <summary>
        /// Put response
        /// </summary>
        public class PutResponse
        {
            public bool islogin { get; set; }
            public string token { get; set; }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="injector"></param>
        public ABAPIAuthController(IABAPIControllerInjector injector)
            : base(injector)
        {
            CanRefreshLoginTokenExpiresdays = false;
        }

        /// <summary>
        /// Check if user is login
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public HttpResponseMessage Get(HttpRequestMessage request)
        {
            //check if logged in
            if (APIAgent.IsLogin(authToken))
                return APIResponder.WriteOK(request, new GetResponse()
                {
                    islogin = true
                });
            else
                return APIResponder.WriteInternalServerError(request, new string[] { ABAPIAgentMessages.NotLoggedIn });
        }

        /// <summary>
        /// Try a login
        /// </summary>
        /// <param name="body"></param>
        /// <returns></returns>
        [HttpPost]
        public HttpResponseMessage Post(HttpRequestMessage request, [FromBody]object body)
        {
            string token = null;

            string[] errors = new string[] { };
            string[] errorst = new string[] { };

            //check if user is already login
            if (APIAgent.IsLogin(authToken))
            {
                APIAgent.Logout(APIAgent.GetUsernameByToken(authToken), ref errorst);
                token = APIAgent.Login((body != null ? body.ToString() : null), ref errorst);
            }
            else
                token = APIAgent.Login((body != null ? body.ToString() : null), ref errorst);

            //output token if logged in
            if (token != null)
                return APIResponder.WriteOK(request, new PostResponse()
                {
                    islogin = true,
                    token = token
                });
            else
            {
                if (errorst != null && errorst.Count() > 0)
                    errors = errors.Concat(errorst).ToArray();
                else
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.LoginError }).ToArray();

                return APIResponder.WriteInternalServerError(request, errors);
            }
        }

        /// <summary>
        /// Do a logout
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        public HttpResponseMessage Delete(HttpRequestMessage request)
        {
            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            string[] errors = new string[] { };
            string[] errorst = new string[] { };

            //try the logout
            if (APIAgent.Logout(APIAgent.GetUsernameByToken(authToken), ref errorst))
            {
                return APIResponder.WriteOK(request, new DeleteResponse()
                {
                    islogin = false
                });
            }
            else
            {
                if (errorst != null && errorst.Count() > 0)
                    errors = errors.Concat(errorst).ToArray();
                else
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.LogoutError }).ToArray();

                return APIResponder.WriteInternalServerError(request, errors);
            }
        }

        /// <summary>
        /// Refresh the login token
        /// </summary>
        /// <param name="body"></param>
        /// <returns></returns>
        [HttpPut]
        public HttpResponseMessage Put(HttpRequestMessage request, [FromBody]PutRequest body)
        {
            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //check if refresh token is enabled
            if (!CanRefreshLoginTokenExpiresdays)
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.RefrehLoginTokenIsDisabled });

            string[] errors = new string[] { };
            string[] errorst = new string[] { };

            //perform the refresh
            string token = APIAgent.RefreshLoginToken(authToken, false, body.expiresdays, ref errorst);

            //output token if logged in
            if (token != null)
                return APIResponder.WriteOK(request, new PutResponse()
                {
                    islogin = true,
                    token = token
                });
            else
            {
                if (errorst != null && errorst.Count() > 0)
                    errors = errors.Concat(errorst).ToArray();
                else
                    errors = errors.Concat(new string[] { ABAPIAgentMessages.RefrehLoginTokenError }).ToArray();

                return APIResponder.WriteInternalServerError(request, errors);
            }
        }
    }

}