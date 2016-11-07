#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model;

namespace AB.API.HF
{
    public class GenericDataLoggedController<T, M, R> : GenericDataController<T, M, R>
        where T : class
        where M : class
        where R : IGenericDataRepository<T, M>
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="injector"></param>
        public GenericDataLoggedController(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }
}