using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzProcessSamplingDefects
    {
        public int PsdID { get; set; }
        public int PsgID { get; set; }
        public int DfpID { get; set; }
        public decimal? PsdWeight { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public virtual FrzProcessSamplingDetail FrzProcessSamplingDetail { get; set; }
    }
}
