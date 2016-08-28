#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System.Reflection;

namespace AB.API.HF
{
    public interface IABAPIAgent
    {
        Assembly ApplicationAssembly { get; }
        string ApplicationName { get; }
        string Login(string username, string password, ref string[] errors);
        bool Logout(string token, ref string[] errors);
        bool IsLogin(string token);
        ABAPIHFUser Get(string token);
    }
}