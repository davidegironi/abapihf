#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion


using AB.Data.Model;

namespace AB.API.HF
{
    public interface IGenericDataLoggedController<T, M, R> : IGenericDataController<T, M, R>
        where T : class
        where M : class
        where R : IGenericDataLoggedRepository<T, M>
    {
        bool IsLoggerEnabled { get; set; }
    }
}
