#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Net.Http;
using System.Web.Http;

namespace AB.API.HF.Controllers
{
    public class ABAPIAuthController : GenericController
    {
        /// <summary>
        /// Post Body
        /// </summary>
        public class PostRequest
        {
            public string username { get; set; }
            public string password { get; set; }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="injector"></param>
        public ABAPIAuthController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        /// <summary>
        /// Check if user is login
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public HttpResponseMessage Get(HttpRequestMessage request)
        {
            if (APIAgent.IsLogin(authToken))
                return APIResponder.WriteOK(request, new { islogin = true });
            else
                return APIResponder.WriteInternalServerError(request, new string[] { ABAPIAgentMessages.NotLoggedIn });
        }

        /// <summary>
        /// Try a login
        /// </summary>
        /// <param name="body"></param>
        /// <returns></returns>
        [HttpPost]
        public HttpResponseMessage Post(HttpRequestMessage request, [FromBody]PostRequest body)
        {
            string token = null;

            //check if user is already login
            string[] errors = new string[] { };
            if (APIAgent.IsLogin(authToken))
            {
                string[] errorst = new string[] { };
                APIAgent.Logout(authToken, ref errorst);
                token = APIAgent.Login(body.username, body.password, ref errors);
            }
            else
                token = APIAgent.Login(body.username, body.password, ref errors);

            if (token != null)
                return APIResponder.WriteOK(request, new { islogin = true, token = token });
            else
                return APIResponder.WriteInternalServerError(request, errors);
        }

        /// <summary>
        /// Do a logout
        /// </summary>
        /// <returns></returns>
        [HttpDelete]
        public HttpResponseMessage Delete(HttpRequestMessage request)
        {
            string[] errors = new string[] { };

            if (APIAgent.Logout(authToken, ref errors))
            {
                return APIResponder.WriteOK(request, new { islogin = false });
            }
            else
            {
                if (errors.Length == 0)
                    return APIResponder.WriteInternalServerError(request, new string[] { "Errore performing logout." });
                else
                    return APIResponder.WriteInternalServerError(request, errors);
            }
        }
    }

}