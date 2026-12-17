using AB.API.HF;
using AB.APIHFSample.WebAPI.Controllers;
using MongoDB.Bson;
using MongoDB.Driver;
using NUnit.Framework;
using System.Net;
using System.Net.Http;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        [Test]
        public void ABAPILoggerEvents_Test()
        {
            SetDefaultInjector();
            Logout();

            Login();

            if (!_injector.IsLoggerEventsEnabled)
                return;

            long countPre = _collection_loggerevents.CountDocuments(FilterDefinition<BsonDocument>.Empty);
            
            HttpResponseMessage response = null;
            TestABLoggerEventsController controller = null;

            controller = new TestABLoggerEventsController(_injector);
            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage());
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            Assert.That(countPre + 1, Is.EqualTo(_collection_loggerevents.CountDocuments(FilterDefinition<BsonDocument>.Empty)));
        }

        [Test]
        public void ABAPILoggerSQL_Test()
        {
            SetDefaultInjector();
            Logout();

            Login();

            if (!_injector.IsLoggerSQLEnabled)
                return;

            long countPre = _collection_loggersql.CountDocuments(FilterDefinition<BsonDocument>.Empty);

            HttpResponseMessage response = null;
            TestABLoggerSQLController controller = null;

            controller = new TestABLoggerSQLController(_injector);
            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage());
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            Assert.That(countPre + 1, Is.EqualTo(_collection_loggersql.CountDocuments(FilterDefinition<BsonDocument>.Empty)));
        }
    }
}
