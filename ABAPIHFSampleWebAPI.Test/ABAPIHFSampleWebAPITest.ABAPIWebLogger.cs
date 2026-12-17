using AB.API.HF;
using AB.APIHFSample.WebAPI.Controllers;
using NUnit.Framework;
using System.Net;
using System.Net.Http;
using MongoDB.Bson;
using MongoDB.Driver;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        [Test]
        public void ABAPIWebLogger_TestWebAccess()
        {
            SetDefaultInjector();
            Logout();

            Login();

            if (!_injector.IsWebLoggerAccessEnabled)
                return;

            long countPre = _collection_logwebaccess.CountDocuments(FilterDefinition<BsonDocument>.Empty);

            HttpResponseMessage response = null;
            TestABAPIWebLoggerAccessController controller = null;

            controller = new TestABAPIWebLoggerAccessController(_injector);
            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage());
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            //log access is not done by the controller
            Assert.That(countPre, Is.EqualTo(_collection_logwebaccess.CountDocuments(FilterDefinition<BsonDocument>.Empty)));
        }

        [Test]
        public void ABAPIWebLogger_TestWebErrors()
        {
            SetDefaultInjector();
            Logout();

            Login();

            if (!_injector.IsWebLoggerErrorsEnabled)
                return;

            long countPre = _collection_logweberrors.CountDocuments(FilterDefinition<BsonDocument>.Empty);

            HttpResponseMessage response = null;
            TestABAPIWebLoggerErrorsController controller = null;

            controller = new TestABAPIWebLoggerErrorsController(_injector);
            response = controller.Get(ABAPIHttpHelper.BuildHttpRequestMessage());
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));
            Assert.That(countPre + 1, Is.EqualTo(_collection_logweberrors.CountDocuments(FilterDefinition<BsonDocument>.Empty)));
        }

        [Test]
        public void ABAPIWebLogger_TestWebExceptions()
        {
            SetDefaultInjector();
            Logout();
            Login();

            if (!_injector.IsWebLoggerExceptionsEnabled)
                return;

            //log exception is not done by the controller, it can not be tested here
        }
    }
}
