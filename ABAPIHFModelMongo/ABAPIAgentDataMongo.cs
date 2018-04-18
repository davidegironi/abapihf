#region License
// Copyright (c) 2018 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;

namespace AB.API.HF
{
    public class ABAPIHFUserCacheMongo : ABAPIHFUserCache
    {
        public ObjectId _id { get; set; }
        public string _idstring { get; set; }
    }
}