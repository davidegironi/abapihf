using AB.API.HF;
using AB.APIHFSample.Model;
using AB.APIHFSample.Model.Entity;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class Table2Controller : GenericDataController<table2, ABAPIHFSampleLoggedModel, Table2Repository>
    {
        public Table2Controller(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }
}