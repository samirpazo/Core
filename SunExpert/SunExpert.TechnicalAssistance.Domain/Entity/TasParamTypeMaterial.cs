using System;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasParamTypeMaterial
    {
        public int PtmID { get; set; }
        public int TypeMaterial { get; set; }
        public decimal Parameter { get; set; }
        public decimal Quantity { get; set; }
        public byte SecStatus { get; set; }
        public int UsrCreateID { get; set; }
    }
}
