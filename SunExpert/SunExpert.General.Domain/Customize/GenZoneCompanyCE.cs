using System;

namespace SunExpert.General.Domain.Customize
{
    public class GenZoneCompanyCE
    {
        public int ZncID { get; set; }
        public string ZncCode { get; set; }
        public int? CceID { get; set; }
        public string CceName { get; set; }
        public string ZncName { get; set; }
        public byte? ZncStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? SecCreate { get; set; }
    }
}
