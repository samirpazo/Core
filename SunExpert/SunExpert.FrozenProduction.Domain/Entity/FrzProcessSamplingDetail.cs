using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzProcessSamplingDetail
    {
        public int PsgID { get; set; }
        public int PcsID { get; set; }
        public int? RcfID { get; set; }
        public int? PchID { get; set; }
        public byte? TypeCultive { get; set; }
        public decimal? PsgTotalWeight { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public virtual List<FrzProcessSamplingDefects> FrzProcessSamplingDefects { get; set; }
        public virtual FrzProcessSampling FrzProcessSampling { get; set; }
    }
}
