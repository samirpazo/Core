using System;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVisitStagePhenologicalCE
    {
        public int StpID { set; get; }
        public byte? TypeStatePhenological { set; get; }
        public string TypeStagePheologicalName { get; set; }
        public decimal? StpPercentage { set; get; }
        public int VstID { set; get; }
        public byte? SecStatus { set; get; }
        public DateTime? SecCreate { set; get; }
        public DateTime? SecUpdate { set; get; }
        public int? UsrCreateID { set; get; }
        public int? UsrUpdateID { set; get; }
        public Guid? UUID { set; get; }
    }
}
