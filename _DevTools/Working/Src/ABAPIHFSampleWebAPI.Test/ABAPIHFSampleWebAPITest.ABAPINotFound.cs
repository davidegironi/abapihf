using AB.APIHFSample.WebAPI.Controllers;
using NUnit.Framework;
using System.Net;
using System.Net.Http;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        [Test]
        public void ABAPINotFound_Test()
        {
            SetDefaultInjector();
            Logout();

            //not found can not be tested by a controller test, not done by the controller we just test that a not found controller exists

            HttpResponseMessage response = null;
            ABNotFoundController controller = null;

            controller = new ABNotFoundController();
            response = controller.Get();
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
        }
    }
}
