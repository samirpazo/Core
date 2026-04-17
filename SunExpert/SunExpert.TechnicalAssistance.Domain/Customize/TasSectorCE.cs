using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasSectorCE
    {
        public int StrID { get; set; }
        public int SrtIDText { get; set; }
        public string StrDescription { get; set; }
        public byte? StrStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
