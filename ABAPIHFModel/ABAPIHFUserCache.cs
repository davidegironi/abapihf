#region License
// Copyright (c) 2018 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;

namespace AB.API.HF
{
    public class ABAPIHFUserCache
    {
        public Nullable<DateTime> expirationdate { get; set; }
        public string username { get; set; }

        public UserInfo userinfo { get; set; }
        public Permission permissions { get; set; }
        public Nullable<DateTime> permissionsrefreshdate { get; set; }

        /// <summary>
        /// User informations
        /// </summary>
        public class UserInfo
        {
            public int UserId { get; set; }
            public string Username { get; set; }
            public string Displayname { get; set; }
            public string LogUsername { get; set; }
        }

        /// <summary>
        /// Permission class
        /// </summary>
        public class Permission
        {
            public class Module
            {
                public class Permission
                {
                    public string name { get; set; }
                }

                public string name { get; set; }
                public IList<Permission> permissions { get; set; }
            }

            public IList<Module> modules { get; set; }
        }
    }
}