using System;
using System.Collections.Generic;

namespace SunExpert.FrozenProduction.Domain.Entity
{
    public class FrzProcessSampling
    {
        public int PcsID { get; set; }
        public byte? TypeCultive { get; set; }
        public int? ClpID { get; set; }
        public int? PchID { get; set; }
        public int? TurnID { get; set; }
        public int? CecID { get; set; }
        public byte? TypeCut { get; set; }
        public string PcsTimeBegin { get; set; }
        public string PcsTimeEnd { get; set; }
        public decimal PcsPpa { get; set; }
        public decimal PcsPpb { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public virtual List<FrzProcessSamplingDetail> FrzProcessSamplingDetail { get; set; }
    }
}
