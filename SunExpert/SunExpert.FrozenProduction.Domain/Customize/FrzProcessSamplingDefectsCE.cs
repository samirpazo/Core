using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzProcessSamplingDefectsCE
    {
        public int PsdID { get; set; }
        public int PsgID { get; set; }
        public int DfpID { get; set; }
        public decimal? PsdWeight { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public string DfpName { get; set; }
    }
}
