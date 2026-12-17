using AB.API.HF;
using AB.APIHFSample.Model;
#if NET472
using AB.APIHFSample.Model.Entity;
#else
using AB.APIHFSample.Model.Entity.Models;
#endif

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class Table1Controller : GenericDataController<table1, ABAPIHFSampleModel, Table1Repository>
    {
        public Table1Controller(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }
}