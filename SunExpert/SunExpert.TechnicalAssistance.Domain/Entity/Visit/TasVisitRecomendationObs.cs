using System;

namespace SunExpert.TechnicalAssistance.Domain.Entity.Visit
{
    public class TasVisitRecomendationObs
    {
        public virtual TasVisit TasVisit { get; set; }
        public int RobID { get; set; }
        public string RobObs { get; set; }
        public byte SecStatus { get; set; }

        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int VstID { get; set; }
        public Guid? UUID { get; set; }

        //public TasVisitRecomendationObs()
        //{
        //    SecCreate = DateTime.Now;
        //    SecUpdate = DateTime.Now;
        //}
    }
}
