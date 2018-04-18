#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;

namespace AB.API.HF
{
    public interface IABAPIToken
    {
        string GetToken(string username, string displayname, Nullable<DateTime> expiresIn);
        bool ValidateToken(string token, ref string username);
    }
}
