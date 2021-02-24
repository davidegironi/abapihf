#region License
// Copyright (c) 2016 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;

namespace AB.API.HF.Service
{
    public class Log4NetMongoDBPurger
    {
        /// <summary>
        /// Mongo collection for the usercache
        /// </summary>
        private MongoCollection<BsonDocument> _logcollection = null;

        /// <summary>
        /// Back days to purge
        /// </summary>
        private readonly int _purgeDaysBack = 60;

#pragma warning disable
        public Log4NetMongoDBPurger(string connectionString, string collectionName, int purgeDaysBack)
        {
            this._purgeDaysBack = purgeDaysBack;

            try
            {
                MongoServer loggersql_server = (new MongoClient(connectionString)).GetServer();
                MongoDatabase loggersql_database = loggersql_server.GetDatabase(MongoUrl.Create(connectionString).DatabaseName);
                _logcollection = loggersql_database.GetCollection<BsonDocument>(collectionName);
            }
            catch { }
        }

        /// <summary>
        /// Purge older user entry
        /// </summary>
        /// <returns></returns>
        public bool Purge()
        {
            bool ret = false;

            if (_logcollection == null)
                return ret;

            try
            {
                //purge old cache document
                _logcollection.Remove(Query.And(
                    Query.LT("timestamp", DateTime.UtcNow.AddDays(-_purgeDaysBack))
                    ));
                ret = true;
            }
            catch { }

            return ret;
        }

    }
}
