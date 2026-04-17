using System;

namespace SunExpert.FrozenProduction.Domain.Customize
{
    public class FrzTypeCutPackingCE
    {
        public int TcpID { get; set; }
        public int? TypeCut { get; set; }
        public byte? TcpStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string TypeCutName { get; set; }
        public string TcpDescription { get; set; }
    }
}
