using AB.API.HF;
using AB.APIHFSample.Model.Entity;
using AB.APIHFSample.WebAPI.Controllers;
using AB.Logger.Objects;
using MongoDB.Bson;
using NUnit.Framework;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Script.Serialization;

namespace AB.APIHFSample.WebAPI.Test
{
    [TestFixture]
    public partial class ABAPIHFSampleWebAPITest
    {
        [Test]
        public void GenericDataLoggedController_AddUpdateRemove()
        {
            _APIHFSampleLoggedModel.Table3.Remove(_APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").ToArray());
            _APIHFSampleLoggedModel.Table2.Remove(_APIHFSampleLoggedModel.Table2.List(r => r.id1 == 1).ToArray());

            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            Table3Controller controller = null;
            table3 table3test = null;
            Table2Controller controller2 = null;

            PermissionsRemove(_application);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new Table3Controller(_injector);
            controller2 = new Table2Controller(_injector);

            Assert.That(_APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(0));
            response = controller.Add(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table3>.PostAddRequest()
            {
                item = new table3()
                {
                    dtvarchar = "testx1"
                }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(_APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(1));

            table3test = _APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").FirstOrDefault();
            table3test.dtvarchar = "testx4";

            response = controller.Update(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table3>.PostUpdateRequest()
            {
                keys = new object[] { table3test.id },
                item = table3test,
                previousitem = null
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            table3test = _APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx4").FirstOrDefault();
            Assert.That(table3test.dtvarchar, Is.EqualTo("testx4"));
            table3test.dtvarchar = "testx1";
            _APIHFSampleLoggedModel.Table3.Update(table3test);
            table3test = _APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").FirstOrDefault();
            Assert.That(table3test.dtvarchar, Is.EqualTo("testx1"));

            response = controller.Remove(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table3>.PostRemoveRequest()
            {
                keys = new object[] { table3test.id },
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            Assert.That(_APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").Count(), Is.EqualTo(0));

            //check table2 which is not logged
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            response = controller2.Add(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table2>.PostAddRequest()
            {
                item = new table2()
                {
                    id1 = 1,
                    id2 = 2,
                    value = "test"
                }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            _APIHFSampleLoggedModel.Table3.Remove(_APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").ToArray());
            _APIHFSampleLoggedModel.Table2.Remove(_APIHFSampleLoggedModel.Table2.List(r => r.id1 == 1 && r.id2 == 2).ToArray());
        }

        [Test]
        public void GenericDataLoggedController_GetLogs()
        {
            _APIHFSampleLoggedModel.Table3.Remove(_APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").ToArray());

            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            Table3Controller controller = null;
            table3 table3test = null;

            PermissionsRemove(_application);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new Table3Controller(_injector);

            response = controller.Add(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table3>.PostAddRequest()
            {
                item = new table3()
                {
                    dtvarchar = "testx1"
                }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(_APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(1));

            table3test = _APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").FirstOrDefault();

            response = controller.GetLogs(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table3>.PostGetLogsRequest()
            {
                keys = new object[] { table3test.id }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            LoggerSQL[] loggersql = _APIHFSampleLoggedModel.Table3.GetLogs(table3test).ToArray();
            LoggerSQL[] loggersqlget = MongoDB.Bson.Serialization.BsonSerializer.Deserialize<GenericDataControllerRequestResponse<table3>.PostGetLogsResponse>(BsonDocument.Parse(response.Content.ReadAsStringAsync().Result)).loggersql;

            Assert.That(new JavaScriptSerializer().Serialize(loggersqlget), Is.EqualTo(new JavaScriptSerializer().Serialize(loggersql)));

            _APIHFSampleLoggedModel.Table3.Remove(_APIHFSampleLoggedModel.Table3.List(r => r.dtvarchar == "testx1").ToArray());
        }
    }
}
