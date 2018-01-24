#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion


namespace AB.API.HF.Controllers
{
    public class ABAPIAuthLoginLogoutController : ABAPIAuthController
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="injector"></param>
        public ABAPIAuthLoginLogoutController(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }

}