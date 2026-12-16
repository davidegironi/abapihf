using AB.API.HF;
using AB.APIHFSample.Model;
#if NET472
using AB.APIHFSample.Model.Entity;
#else
using AB.APIHFSample.Model.Entity.Models;
#endif

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class Table2Controller : GenericDataController<table2, ABAPIHFSampleLoggedModel, Table2Repository>
    {
        public Table2Controller(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }
}