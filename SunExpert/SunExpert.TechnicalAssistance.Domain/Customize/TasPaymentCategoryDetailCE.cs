using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasPaymentCategoryDetailCE
    {
        public int CtgID { get; set; }
        public int DctgID { get; set; }
        public string CtgDescription { get; set; }
        public string Estado { get; set; }
        public string DctgDescription { get; set; }
        public byte? TypeCaliber { get; set; }
        public string DctgObservation { get; set; }
        public byte? SecStatus { get; set; }
        public int DctgStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public DateTime? DctgDateStar { get; set; }
        public DateTime? DctgDateEnd { get; set; }
    }
}
