#region License
// Copyright (c) 2018 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.API.HF
{
    public interface IABAPIHFModel
    {
        IABAPIHFUserCacheRepository UserCache { get; set; }
    }
}