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
    public class ABAuthController : ABAPIAuthController
    {
        public ABAuthController(IABAPIControllerInjector injector)
            : base(injector)
        {
            LogEventsEnabledGet = true;
            LogEventsEnabledPost = true;
            LogEventsEnabledDelete = true;
            LogEventsEnabledPut = false;
            CanRefreshLoginTokenExpiresdays = true;
        }
    }
}