#region License
// Copyright (c) 2018 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Driver;
using System;

namespace AB.API.HF
{
    public class ABAPIHFUserCacheRepository : IABAPIHFUserCacheRepository
    {
        /// <summary>
        /// Default Mongo collection name
        /// </summary>
        public const string UserCacheCollectionName = "che_usercache";

        /// <summary>
        /// Mongo collection for the usercache
        /// </summary>
        private IMongoCollection<ABAPIHFUserCacheMongo> _userCache = null;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionString"></param>
        public ABAPIHFUserCacheRepository(string connectionString)
        {
            try
            {
                IMongoDatabase loggersql_database = new MongoClient(connectionString).GetDatabase(MongoUrl.Create(connectionString).DatabaseName);
                _userCache = loggersql_database.GetCollection<ABAPIHFUserCacheMongo>(UserCacheCollectionName);
                //create indexes
                _userCache.Indexes.CreateOne(new CreateIndexModel<ABAPIHFUserCacheMongo>(Builders<ABAPIHFUserCacheMongo>.IndexKeys.Ascending("username")));
                _userCache.Indexes.CreateOne(new CreateIndexModel<ABAPIHFUserCacheMongo>(Builders<ABAPIHFUserCacheMongo>.IndexKeys.Ascending("expirationdate")));
            }
            catch { }
        }

        /// <summary>
        /// Get a user entry
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public ABAPIHFUserCache Find(string username)
        {
            ABAPIHFUserCache ret = null;

            if (_userCache == null)
                return ret;
            if (String.IsNullOrWhiteSpace(username))
                return ret;

            try
            {
                //get cache document
                ABAPIHFUserCacheMongo document = _userCache.Find(Builders<ABAPIHFUserCacheMongo>.Filter.Eq("username", username)).FirstOrDefault();

                //load output
                if (document != null)
                {
                    ret = new ABAPIHFUserCache()
                    {
                        expirationdate = document.expirationdate,
                        username = document.username,
                        userinfo = document.userinfo,
                        permissions = document.permissions,
                        permissionsrefreshdate = document.permissionsrefreshdate
                    };
                }
            }
            catch { }


            return ret;
        }

        /// <summary>
        /// Set a user entry
        /// </summary>
        /// <param name="document"></param>
        /// <returns></returns>
        public bool Add(ABAPIHFUserCache document)
        {
            bool ret = false;

            if (_userCache == null)
                return ret;

            if (document == null)
                return ret;

            //load input
            ABAPIHFUserCacheMongo item = new ABAPIHFUserCacheMongo()
            {
                expirationdate = document.expirationdate,
                username = document.username,
                userinfo = document.userinfo,
                permissions = document.permissions,
                permissionsrefreshdate = document.permissionsrefreshdate
            };

            try
            {
                //set cache document
                _userCache.InsertOne(item);
                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Upsert a user entry
        /// </summary>
        /// <param name="username"></param>
        /// <param name="document"></param>
        /// <returns></returns>
        public bool Upsert(string username, ABAPIHFUserCache document)
        {
            bool ret = false;

            if (_userCache == null)
                return ret;

            if (document == null)
                return ret;

            try
            {
                UpdateDefinition<ABAPIHFUserCacheMongo> update = Builders<ABAPIHFUserCacheMongo>.Update
                    .Set(x => x.expirationdate, document.expirationdate)
                    .Set(x => x.username, document.username)
                    .Set(x => x.userinfo, document.userinfo)
                    .Set(x => x.permissions, document.permissions)
                    .Set(x => x.permissionsrefreshdate, document.permissionsrefreshdate);

                //upsert cache document
                _userCache.UpdateOne(
                    Builders<ABAPIHFUserCacheMongo>.Filter.Eq("username", username),
                    update,
                    new UpdateOptions { IsUpsert = true });
                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Remove a user entry
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public bool Remove(string username)
        {
            bool ret = false;

            if (_userCache == null)
                return ret;
            if (String.IsNullOrWhiteSpace(username))
                return ret;

            try
            {
                //remove cache document
                _userCache.DeleteOne(Builders<ABAPIHFUserCacheMongo>.Filter.Eq("username", username));
                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Purge older user entry
        /// </summary>
        /// <returns></returns>
        public bool Purge()
        {
            bool ret = false;

            if (_userCache == null)
                return ret;

            try
            {
                //purge old cache document
                _userCache.DeleteMany(Builders<ABAPIHFUserCacheMongo>.Filter.Lt("expirationdate", DateTime.UtcNow));
                ret = true;
            }
            catch { }

            return ret;
        }
    }
}
