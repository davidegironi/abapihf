using AB.Data.Model;
using System;
using System.Linq;
#if NETFRAMEWORK
using AB.APIHFSample.Model.Entity;
#else
using AB.APIHFSample.Model.Entity.Models;
#endif

namespace AB.APIHFSample.Model
{
    public class Table1Repository : GenericDataLoggedRepository<table1, ABAPIHFSampleModel>
    {
        public Table1Repository() : base() { }

        public override bool CanAdd(ref string[] errors, params table1[] items)
        {
            errors = new string[] { };

            bool ret = base.CanAdd(ref errors, items);
            if (!ret)
                return ret;

            foreach (table1 item in items)
            {
                if (String.IsNullOrEmpty(item.dttext))
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "dttext can not be empty" }).ToArray();
                }

                if (String.IsNullOrEmpty(item.dtvarchar))
                {
                    ret = false;
                    errors = errors.Concat(new string[] { "dtvarchar can not be empty" }).ToArray();
                }

                if (!ret)
                    break;
            }

            return ret;
        }
    }
}
