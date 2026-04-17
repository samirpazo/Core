using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVarietyCE
    {
        public int? VrtID { get; set; }
        public int? DedID { get; set; }
        public string VrtDescription { get; set; }
        public string Estado { get; set; }
        public string DedDescription { get; set; }
        public byte? SecStatus { get; set; }
        public byte? VrtStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public string VrtHelper { get; set; }
    }
}
