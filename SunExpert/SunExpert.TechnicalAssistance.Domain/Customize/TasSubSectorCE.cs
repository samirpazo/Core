using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasSubSectorCE
    {
        public int? SstrID { get; set; }
        public int? StrID { get; set; }
        public int? SstrIDText { get; set; }
        public string SstrDescription { get; set; }
        public byte? SstrStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
