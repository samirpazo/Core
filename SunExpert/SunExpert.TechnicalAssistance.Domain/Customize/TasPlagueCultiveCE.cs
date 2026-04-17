using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasPlagueCultiveCE
    {
        public int PlID { get; set; }
        public int PcID { get; set; }
        public int DedID { get; set; }
        public string Estado { get; set; }
        public string PlDescription { get; set; }
        public string DedDescription { get; set; }
        public byte? SecStatus { get; set; }
        public byte? PcStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}