using AB.API.HF;
using AB.APIHFSample.Model;
using AB.APIHFSample.Model.Entity;

namespace AB.APIHFSample.WebAPI.Controllers
{
    public class Table1Controller : GenericDataController<table1, ABAPIHFSampleModel, Table1Repository>
    {
        public Table1Controller(IABAPIControllerInjector injector)
            : base(injector)
        { }
    }
}