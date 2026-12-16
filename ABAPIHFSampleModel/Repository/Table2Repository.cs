using AB.Data.Model;
#if NETFRAMEWORK
using AB.APIHFSample.Model.Entity;
#else
using AB.APIHFSample.Model.Entity.Models;
#endif

namespace AB.APIHFSample.Model
{
    public class Table2Repository : GenericDataRepository<table2, ABAPIHFSampleLoggedModel>
    {
        public Table2Repository() : base() { }
    }
}
