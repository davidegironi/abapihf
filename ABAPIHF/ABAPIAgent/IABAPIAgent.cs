#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Reflection;

namespace AB.API.HF
{
    public interface IABAPIAgent
    {
        Assembly ApplicationAssembly { get; }
        string ApplicationName { get; }
        string Login(string request, ref string[] errors);
        bool Logout(string username, ref string[] errors);
        bool IsLogin(string token);
        string RefreshLoginToken(string token, Nullable<int> expiresdays, ref string[] errors);
        Nullable<int> LoadUserId(string token);
        ABAPIHFUserCache Get(string username);
        string GetUsernameByToken(string token);
        bool SignUp(string request, ref string[] messages, ref string[] errors);
        bool SignOut(string request, ref string[] messages, ref string[] errors);
        bool RestoreParameter(string request, ref string[] messages, ref string[] errors);
        bool ChangeParameter(string request, ref string[] messages, ref string[] errors);
    }
}