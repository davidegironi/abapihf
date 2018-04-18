#region License
// Copyright (c) 2018 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

namespace AB.API.HF
{
    public interface IABAPIHFUserCacheRepository
    {
        ABAPIHFUserCache Find(string username);
        bool Add(ABAPIHFUserCache document);
        bool Upsert(string username, ABAPIHFUserCache document);
        bool Remove(string username);
        bool Purge();
    }
}