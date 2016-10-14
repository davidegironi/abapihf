#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;

namespace AB.API.HF
{
    public interface IABAPIToken
    {
        string GetToken(string username, Nullable<DateTime> expiresIn);
        bool ValidateToken(string token, ref string username);
    }
}
