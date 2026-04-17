using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasArticleTypeVisitaCE
    {
        public int? AtvID { get; set; }
        public int? ArtID { get; set; }
        public int? DedValue { get; set; }
        public string ArtDescription { get; set; }
        public string ArtUnitMeasure { get; set; }
        public string DedDescription { get; set; }
        public byte? SecStatus { get; set; }
        public byte? AtvStatus { get; set; }
        public int? UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecUpdate { get; set; }
    }
}
