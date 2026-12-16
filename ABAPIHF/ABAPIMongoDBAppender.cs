using log4net.Appender;
using log4net.Core;
using MongoDB.Bson;
using MongoDB.Driver;
using System;
using System.Configuration;

namespace AB.API.HF
{
    public sealed class ABAPIMongoDBAppender : AppenderSkeleton
    {
        private IMongoCollection<BsonDocument> collection;

        public string ConnectionStringName { get; set; }
        public string CollectionName { get; set; }

        protected override void Append(LoggingEvent loggingEvent)
        {
            try
            {
                var target = GetCollection();
                if (target == null)
                    return;

                var document = new BsonDocument
                {
                    { "timestamp", loggingEvent.TimeStamp },
                    { "level", loggingEvent.Level.Name },
                    { "message", loggingEvent.RenderedMessage }
                };

                var properties = loggingEvent.GetProperties();
                AddProperty(document, properties, "errors");
                AddProperty(document, properties, "meta");
                target.InsertOne(document);
            }
            catch
            {
                // Logging failures must not fail the API request.
            }
        }

        private IMongoCollection<BsonDocument> GetCollection()
        {
            if (collection != null)
                return collection;

            var configuredConnection = ConfigurationManager.ConnectionStrings[ConnectionStringName];
            if (configuredConnection == null || String.IsNullOrWhiteSpace(configuredConnection.ConnectionString))
                return null;

            var mongoUrl = MongoUrl.Create(configuredConnection.ConnectionString);
            if (String.IsNullOrWhiteSpace(mongoUrl.DatabaseName))
                return null;

            collection = new MongoClient(configuredConnection.ConnectionString)
                .GetDatabase(mongoUrl.DatabaseName)
                .GetCollection<BsonDocument>(CollectionName);
            return collection;
        }

        private static void AddProperty(BsonDocument document, System.Collections.IDictionary properties, string name)
        {
            if (properties != null && properties.Contains(name))
            {
                var value = properties[name];
                if (value != null)
                    document[name] = value.ToString();
            }
        }
    }
}
