using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasParamTypeMaterialCE
    {
        public int PtmID { get; set; }
        public int TypeMaterial { get; set; }
        public string TypeMaterialName { get; set; }
        public decimal Parameter { get; set; }
        public decimal Quantity { get; set; }
        public byte SecStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
