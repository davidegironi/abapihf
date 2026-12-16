using System;
using System.Collections.Generic;

#nullable disable

namespace AB.APIHFSample.Model.Entity.Models
{
    public partial class table1
    {
        public int id { get; set; }
        public string dtvarchar { get; set; }
        public int dtint { get; set; }
        public double dtfloat { get; set; }
        public string dttext { get; set; }
        public decimal dtdecimal { get; set; }
        public bool dtbit { get; set; }
        public DateTime dtdate { get; set; }
        public DateTime dtdatetime { get; set; }
        public TimeSpan dttime { get; set; }
    }
}
