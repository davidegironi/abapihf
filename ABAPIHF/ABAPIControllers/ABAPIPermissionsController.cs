#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions;
using System;
using System.Net.Http;
using System.Web.Http;

namespace AB.API.HF.Controllers
{
    public class ABAPIPermissionsController : GenericController
    {
        /// <summary>
        /// Custom control permissions
        /// </summary>
        public enum CustomPermissions { ViewAllApplication }

        /// <summary>
        /// Post request
        /// </summary>
        public class PostRequest
        {
            public string application { get; set; }
            public string module { get; set; }
            public string permission { get; set; }
        }

        /// <summary>
        /// Post response
        /// </summary>
        public class PostResponse
        {
            public bool value { get; set; }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="injector"></param>
        public ABAPIPermissionsController(IABAPIControllerInjector injector)
            : base(injector)
        { }

        /// <summary>
        /// Setup the controller
        /// </summary>
        public override void Setup()
        {
            customPermissionsSchema.Add(new ABPermissionsClient.PermissionsSchema.Permission(APIAgent.ApplicationName, this.GetType().Name, CustomPermissions.ViewAllApplication.ToString()));
        }

        /// <summary>
        /// Get a permission
        /// </summary>
        /// <param name="request"></param>
        /// <param name="body"></param>
        /// <returns></returns>
        [HttpPost]
        public HttpResponseMessage Post(HttpRequestMessage request, [FromBody]PostRequest body)
        {
            //check login
            if (!APIAgent.IsLogin(authToken))
                return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.NotLoggedIn });

            //check permissions is enabled
            if (permissionsLevel == PermissionsLevel.Disabled)
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.PermissionsIsDisabled });

            //check null application
            if (String.IsNullOrEmpty(body.application))
                body.application = APIAgent.ApplicationName;

            //check different application
            if (body.application != APIAgent.ApplicationName)
            {
                if (!CheckPermission(CustomPermissions.ViewAllApplication.ToString()))
                    return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });
            }

            //check null permission
            if (String.IsNullOrEmpty(body.permission))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });

            //check null module
            if (String.IsNullOrEmpty(body.module))
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.ParameterMissing });

            //check for permission
            string permission = body.permission;
            if (CheckPermission(body.application, body.module, body.permission))
                return APIResponder.WriteOK(request, new PostResponse() { value = true });
            else
                return APIResponder.WriteBadRequest(request, new string[] { ABAPIAgentMessages.InvalidPermission });
        }

    }

}