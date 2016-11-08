using AB.API.HF;
using AB.APIHFSample.WebAPI.Controllers;
using NUnit.Framework;
using System.Net;
using System.Net.Http;
using System.Web.Script.Serialization;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        [Test]
        public void ABAPIConcurrencyHelper_Test()
        {
            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            ABConcurrencyHelperController controller = null;

            PermissionsRemove(_application);
            PermissionsRemove(_applicationtest);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new ABConcurrencyHelperController(_injector);

            response = controller.Delete(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABConcurrencyHelperController.DeleteRequest()
            {
                database = "db1",
                table = "table1",
                recordid = "1"
            });

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABConcurrencyHelperController.PostRequest()
            {
                database = "db1",
                table = "table1",
                recordid = "1"
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Put(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABConcurrencyHelperController.PutRequest()
            {
                database = "db1",
                table = "table1",
                recordid = "1"
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var xxx = response.Content.ReadAsStringAsync().Result;
            string x = xxx.ToString();

            var listresponse = new JavaScriptSerializer().Deserialize<ABConcurrencyHelperController.PutResponse>(x);
            Assert.That((new JavaScriptSerializer().Deserialize<ABConcurrencyHelperController.PutResponse>(response.Content.ReadAsStringAsync().Result)).locked, Is.EqualTo(true));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABConcurrencyHelperController.PostRequest()
            {
                database = "db1",
                table = "table1",
                recordid = "1"
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((new JavaScriptSerializer().Deserialize<ABConcurrencyHelperController.PostResponse>(response.Content.ReadAsStringAsync().Result)).locked, Is.EqualTo(true));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABConcurrencyHelperController.PostRequest()
            {
                database = "db1",
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            response = controller.Delete(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABConcurrencyHelperController.DeleteRequest()
            {
                database = "db1",
                table = "table1",
                recordid = "1"
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((new JavaScriptSerializer().Deserialize<ABConcurrencyHelperController.DeleteResponse>(response.Content.ReadAsStringAsync().Result)).locked, Is.EqualTo(false));

            response = controller.Post(ABAPIHttpHelper.BuildHttpRequestMessage(), new ABConcurrencyHelperController.PostRequest()
            {
                database = "db1",
                table = "table1",
                recordid = "1"
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            PermissionsRemove(_application);
            PermissionsRemove(_applicationtest);
            UsersGroupsRemove();
        }
    }
}
