#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Permissions;
using System;
using System.Linq;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc;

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
        /// Post all response
        /// </summary>
        public class PostAllResponse
        {
            public class Application
            {
                public class Module
                {
                    public class Permission
                    {
                        public string name { get; set; }
                    }

                    public string name { get; set; }
                    public Permission[] permissions { get; set; }

                    public Module()
                    {
                        permissions = new Permission[] { };
                    }
                }

                public string name { get; set; }
                public Module[] modules { get; set; }

                public Application()
                {
                    modules = new Module[] { };
                }
            }

            public Application[] applications { get; set; }

            public PostAllResponse()
            {
                applications = new Application[] { };
            }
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

            if (String.IsNullOrEmpty(body.permission) && String.IsNullOrEmpty(body.module))
            {
                //get all permissions

                //check all applications
                if (String.IsNullOrEmpty(body.application) && !CheckPermission(CustomPermissions.ViewAllApplication.ToString()))
                    return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });
                //check different application
                else if (body.application != APIAgent.ApplicationName && !CheckPermission(CustomPermissions.ViewAllApplication.ToString()))
                    return APIResponder.WriteForbidden(request, new string[] { ABAPIAgentMessages.PermissionDenied });

                //get permissions
                PostAllResponse response = new PostAllResponse();

                foreach (ABPermissionsClient.PermissionsSchema.Permission permissions in GetPermissions(body.application).ToList())
                {
                    PostAllResponse.Application application = response.applications.FirstOrDefault(r => r.name == permissions.ApplicationName);
                    if (application == null)
                    {
                        response.applications = response.applications.Concat(new PostAllResponse.Application[] { new PostAllResponse.Application() { name = permissions.ApplicationName } }).ToArray();
                        application = response.applications.FirstOrDefault(r => r.name == permissions.ApplicationName);
                    }
                    PostAllResponse.Application.Module module = application.modules.FirstOrDefault(r => r.name == permissions.ModuleName);
                    if (module == null)
                    {
                        application.modules = application.modules.Concat(new PostAllResponse.Application.Module[] { new PostAllResponse.Application.Module() { name = permissions.ModuleName } }).ToArray();
                        module = application.modules.FirstOrDefault(r => r.name == permissions.ModuleName);
                    }
                    PostAllResponse.Application.Module.Permission permission = module.permissions.FirstOrDefault(r => r.name == permissions.PermissionName);
                    if (permission == null)
                        module.permissions = module.permissions.Concat(new PostAllResponse.Application.Module.Permission[] { new PostAllResponse.Application.Module.Permission() { name = permissions.PermissionName } }).ToArray();
                }

                return APIResponder.WriteOK(request, response);
            }
            else
            {
                //get single permission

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

}