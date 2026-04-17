using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVisitPhytosanitaryEvaluationCE
    {
        public int PheID { get; set; }
        public decimal? PhePercentage { get; set; }
        public byte? TypeOrganPlant { get; set; }
        public int? PlID { get; set; }
        public string TypeOrganName { get; set; }
        public string PlName { get; set; }
        public int Line { get; set; }
        public int? VstID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public Guid? UUID { get; set; }
    }
}
