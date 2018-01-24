using AB.API.HF;
using AB.APIHFSample.Model.Entity;
using AB.APIHFSample.WebAPI.Controllers;
using NUnit.Framework;
using System;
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
        public void GenericDataController_List()
        {
            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());
            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx2").ToArray());

            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            Table1Controller controller = null;
            GenericDataControllerRequestResponse<table1>.PostListResponse listresponse = null;
            table1 table1test = null;

            PermissionsRemove(_application);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new Table1Controller(_injector);

            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(0));

            table1test = new table1()
            {
                dtvarchar = "testx1",
                dtbit = true,
                dtdate = DateTime.Now,
                dtdatetime = DateTime.Now,
                dtdecimal = (decimal)10.05,
                dtfloat = 10.1,
                dtint = 11,
                dttext = "test",
                dttime = new TimeSpan(10, 10, 0)
            };
            _APIHFSampleModel.Table1.Add(table1test);
            table1test = new table1()
            {
                dtvarchar = "testx1",
                dtbit = true,
                dtdate = DateTime.Now,
                dtdatetime = DateTime.Now,
                dtdecimal = (decimal)10.05,
                dtfloat = 10.1,
                dtint = 12,
                dttext = "test",
                dttime = new TimeSpan(10, 10, 0)
            };
            _APIHFSampleModel.Table1.Add(table1test);
            table1test = new table1()
            {
                dtvarchar = "testx2",
                dtbit = true,
                dtdate = DateTime.Now,
                dtdatetime = DateTime.Now,
                dtdecimal = (decimal)10.05,
                dtfloat = 10.2,
                dtint = 12,
                dttext = "test",
                dttime = new TimeSpan(10, 10, 0)
            };
            _APIHFSampleModel.Table1.Add(table1test);

            response = controller.List(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostListRequest()
            {
                expressionstring = null
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            listresponse = new JavaScriptSerializer().Deserialize<GenericDataControllerRequestResponse<table1>.PostListResponse>(response.Content.ReadAsStringAsync().Result);
            Assert.That(listresponse.items.Count(), Is.AtLeast(3));

            response = controller.List(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostListRequest()
            {
                expressionstring = new string[] { "r => r.dtvarchar == \"testx1\"" }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            listresponse = new JavaScriptSerializer().Deserialize<GenericDataControllerRequestResponse<table1>.PostListResponse>(response.Content.ReadAsStringAsync().Result);
            Assert.That(listresponse.items.Count(), Is.EqualTo(2));

            response = controller.List(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostListRequest()
            {
                expressionstring = new string[] { "r => r.dtvarchar == \"aaaa invalid\"" }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            listresponse = new JavaScriptSerializer().Deserialize<GenericDataControllerRequestResponse<table1>.PostListResponse>(response.Content.ReadAsStringAsync().Result);
            Assert.That(listresponse.items.Count(), Is.EqualTo(0));

            response = controller.List(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostListRequest()
            {
                expressionstring = new string[] { "invalid expression" }
            });
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            response = controller.List(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostListRequest()
            {
                expressionstring = new string[] { "r => r.dtvarchar == \"testx1\"" },
                take = 1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            listresponse = new JavaScriptSerializer().Deserialize<GenericDataControllerRequestResponse<table1>.PostListResponse>(response.Content.ReadAsStringAsync().Result);
            Assert.That(listresponse.items.Count(), Is.EqualTo(1));

            response = controller.List(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostListRequest()
            {
                expressionstring = null,
                orderby = new GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy[]
                {
                    new GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy()
                    {
                        order = GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy.Order.A,
                        selector = "invalid selector"
                    }
                }
            });
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            response = controller.List(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostListRequest()
            {
                expressionstring = new string[] { "r => r.dtvarchar == \"testx1\" || r.dtvarchar == \"testx2\" " },
                orderby = new GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy[]
                {
                    new GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy()
                    {
                        order = GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy.Order.A,
                        selector = "dtint"
                    },
                    new GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy()
                    {
                        order = GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy.Order.D,
                        selector = "dtfloat"
                    }
                }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            listresponse = new JavaScriptSerializer().Deserialize<GenericDataControllerRequestResponse<table1>.PostListResponse>(response.Content.ReadAsStringAsync().Result);
            Assert.That(listresponse.items.FirstOrDefault().dtint, Is.EqualTo(11));
            Assert.That(listresponse.items.LastOrDefault().dtfloat, Is.EqualTo(10.1));

            response = controller.List(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostListRequest()
            {
                expressionstring = new string[] { "r => r.dtvarchar == \"testx1\" || r.dtvarchar == \"testx2\" " },
                orderby = new GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy[]
                {
                    new GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy()
                    {
                        order = GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy.Order.D,
                        selector = "dtint"
                    }
                }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            listresponse = new JavaScriptSerializer().Deserialize<GenericDataControllerRequestResponse<table1>.PostListResponse>(response.Content.ReadAsStringAsync().Result);
            Assert.That(listresponse.items.FirstOrDefault().dtint, Is.EqualTo(12));

            response = controller.List(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostListRequest()
            {
                expressionstring = new string[] { "r => r.dtvarchar == \"testx1\"" },
                skip = 1,
                take = 1
            });
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            response = controller.List(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostListRequest()
            {
                expressionstring = new string[] { "r => r.dtvarchar == \"testx1\"" },
                orderby = new GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy[]
                {
                    new GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy()
                    {
                        order = GenericDataControllerRequestResponse<table1>.PostListRequest.OrderBy.Order.D,
                        selector = "dtint"
                    }
                },
                skip = 1,
                take = 1
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            listresponse = new JavaScriptSerializer().Deserialize<GenericDataControllerRequestResponse<table1>.PostListResponse>(response.Content.ReadAsStringAsync().Result);
            Assert.That(listresponse.items.Count(), Is.EqualTo(1));

            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());
            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx2").ToArray());
        }

        [Test]
        public void GenericDataController_Find()
        {
            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());

            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            Table1Controller controller = null;

            PermissionsRemove(_application);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new Table1Controller(_injector);

            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(0));

            table1 table1test = new table1()
            {
                dtvarchar = "testx1",
                dtbit = true,
                dtdate = DateTime.Now,
                dtdatetime = DateTime.Now,
                dtdecimal = (decimal)10.05,
                dtfloat = 10.1,
                dtint = 10,
                dttext = "test",
                dttime = new TimeSpan(10, 10, 0)
            };
            _APIHFSampleModel.Table1.Add(table1test);

            table1test = _APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").FirstOrDefault();

            response = controller.Find(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostFindRequest()
            {
                keys = null
            });
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            response = controller.Find(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostFindRequest()
            {
                keys = new object[] { table1test.id }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());
        }

        [Test]
        public void GenericDataController_CanAdd()
        {
            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            Table1Controller controller = null;

            PermissionsRemove(_application);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new Table1Controller(_injector);

            response = controller.CanAdd(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostCanAddRequest()
            {
                item = new table1()
                {
                    dtvarchar = "testx1",
                    dtbit = true,
                    dtdate = DateTime.Now,
                    dtdatetime = DateTime.Now,
                    dtdecimal = (decimal)10.05,
                    dtfloat = 10.1,
                    dtint = 10,
                    dttext = "test",
                    dttime = new TimeSpan(10, 10, 0)
                }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            response = controller.CanAdd(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostCanAddRequest()
            {
                item = new table1()
                {
                    dtvarchar = "testx1",
                    dtbit = true,
                    dtdate = DateTime.Now,
                    dtdatetime = DateTime.Now,
                    dtdecimal = (decimal)10.05,
                    dtfloat = 10.1,
                    dtint = 10,
                    dttext = null,
                    dttime = new TimeSpan(10, 10, 0)
                }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());
        }

        [Test]
        public void GenericDataController_CanUpdate()
        {
            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());

            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            Table1Controller controller = null;

            PermissionsRemove(_application);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new Table1Controller(_injector);

            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(0));

            table1 table1test = new table1()
            {
                dtvarchar = "testx1",
                dtbit = true,
                dtdate = DateTime.Now,
                dtdatetime = DateTime.Now,
                dtdecimal = (decimal)10.05,
                dtfloat = 10.1,
                dtint = 10,
                dttext = "test",
                dttime = new TimeSpan(10, 10, 0)
            };
            _APIHFSampleModel.Table1.Add(table1test);

            table1test = _APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").FirstOrDefault();
            Assert.That(table1test.dtint, Is.EqualTo(10));
            table1test.dtint = 12;

            response = controller.CanUpdate(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostCanUpdateRequest()
            {
                keys = new object[] { table1test.id },
                item = table1test
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());
        }

        [Test]
        public void GenericDataController_CanRemove()
        {
            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());

            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            Table1Controller controller = null;

            PermissionsRemove(_application);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new Table1Controller(_injector);

            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(0));

            table1 table1test = new table1()
            {
                dtvarchar = "testx1",
                dtbit = true,
                dtdate = DateTime.Now,
                dtdatetime = DateTime.Now,
                dtdecimal = (decimal)10.05,
                dtfloat = 10.1,
                dtint = 10,
                dttext = "test",
                dttime = new TimeSpan(10, 10, 0)
            };
            _APIHFSampleModel.Table1.Add(table1test);

            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(1));

            table1test = _APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").FirstOrDefault();
            response = controller.CanRemove(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostCanRemoveRequest()
            {
                keys = new object[] { table1test.id }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());
        }

        [Test]
        public void GenericDataController_Add()
        {
            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());

            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            Table1Controller controller = null;

            PermissionsRemove(_application);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new Table1Controller(_injector);

            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(0));
            response = controller.Add(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostAddRequest()
            {
                item = new table1()
                {
                    dtvarchar = "testx1",
                    dtbit = true,
                    dtdate = DateTime.Now,
                    dtdatetime = DateTime.Now,
                    dtdecimal = (decimal)10.05,
                    dtfloat = 10.1,
                    dtint = 10,
                    dttext = "test",
                    dttime = new TimeSpan(10, 10, 0)
                }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(1));

            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());

            response = controller.Add(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostAddRequest()
            {
                item = new table1()
                {
                    dtvarchar = "testx1",
                    dtbit = true,
                    dtdate = DateTime.Now,
                    dtdatetime = DateTime.Now,
                    dtdecimal = (decimal)10.05,
                    dtfloat = 10.1,
                    dtint = 10,
                    dttext = null,
                    dttime = new TimeSpan(10, 10, 0)
                }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());
        }

        [Test]
        public void GenericDataController_Update()
        {
            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());

            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            Table1Controller controller = null;

            PermissionsRemove(_application);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new Table1Controller(_injector);

            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(0));

            table1 table1test = new table1()
            {
                dtvarchar = "testx1",
                dtbit = true,
                dtdate = DateTime.Now,
                dtdatetime = DateTime.Now,
                dtdecimal = (decimal)10.05,
                dtfloat = 10.1,
                dtint = 10,
                dttext = "test",
                dttime = new TimeSpan(10, 10, 0)
            };
            _APIHFSampleModel.Table1.Add(table1test);
            table1 table1testori = _APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").FirstOrDefault();

            table1test = _APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").FirstOrDefault();
            Assert.That(table1test.dtint, Is.EqualTo(10));
            table1test.dtint = 12;

            response = controller.Update(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostUpdateRequest()
            {
                keys = null,
                item = table1test,
                previousitem = null
            });
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            table1testori.dtint = 12;
            response = controller.Update(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostUpdateRequest()
            {
                keys = new object[] { table1test.id },
                item = table1test,
                previousitem = table1testori,
            });
            Assert.That(response.StatusCode, Is.Not.EqualTo(HttpStatusCode.OK));

            table1testori = _APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").FirstOrDefault();
            response = controller.Update(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostUpdateRequest()
            {
                keys = new object[] { table1test.id },
                item = table1test,
                previousitem = table1testori,
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            table1test = _APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").FirstOrDefault();
            Assert.That(table1test.dtint, Is.EqualTo(12));

            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());
        }

        [Test]
        public void GenericDataController_Remove()
        {
            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());

            SetDefaultInjector();
            Logout();

            if (!_injector.IsPermissionsEnabled)
                return;

            HttpResponseMessage response = null;
            Table1Controller controller = null;

            PermissionsRemove(_application);
            UsersGroupsRemove();
            UsersGroupsAdd();
            PermissionsAdd(false);

            //do login
            Login();

            controller = new Table1Controller(_injector);

            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(0));

            table1 table1test = new table1()
            {
                dtvarchar = "testx1",
                dtbit = true,
                dtdate = DateTime.Now,
                dtdatetime = DateTime.Now,
                dtdecimal = (decimal)10.05,
                dtfloat = 10.1,
                dtint = 10,
                dttext = "test",
                dttime = new TimeSpan(10, 10, 0)
            };
            _APIHFSampleModel.Table1.Add(table1test);

            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(1));

            table1test = _APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").FirstOrDefault();
            response = controller.Remove(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostRemoveRequest()
            {
                keys = new object[] { -99 }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

            table1test = _APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").FirstOrDefault();
            response = controller.Remove(ABAPIHttpHelper.BuildHttpRequestMessage(), new GenericDataControllerRequestResponse<table1>.PostRemoveRequest()
            {
                keys = new object[] { table1test.id }
            });
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            Assert.That(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").Count, Is.EqualTo(0));

            _APIHFSampleModel.Table1.Remove(_APIHFSampleModel.Table1.List(r => r.dtvarchar == "testx1").ToArray());
        }
    }
}
