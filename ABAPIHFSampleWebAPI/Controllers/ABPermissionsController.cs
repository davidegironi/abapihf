#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.API.HF;
using AB.API.HF.Controllers;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class ABPermissionsController : ABAPIPermissionsController
    {
        public ABPermissionsController(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }
}