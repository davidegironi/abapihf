using AB.APIHFSample.WebAPI.Controllers;
using NUnit.Framework;
using System;
using System.Net.Http;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        [Test]
        public void ABAPIWebLogger_Test1()
        {
            var controller = new Table1Controller(injector);

            HttpRequestMessage request = new HttpRequestMessage()
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("api/table1")
            };

            var result = controller.Get(request);
        }

        [Test]
        public void ABAPIWebLogger_Test2()
        { }
    }
}
