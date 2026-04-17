using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Entity.Visit
{
    public class TasVisitRecomendationHead
    {
        public virtual TasVisit TasVisit { get; set; }
        public int RchID { get; set; }
        public string RchNote { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int VstID { get; set; }
        public Guid? UUID { get; set; }


        public virtual List<TasVisitRecomendation> TasVisitRecomendations { get; set; }

        //public TasVisitRecomendationHead()
        //{
        //    //SecCreate = DateTime.Now;
        //    SecUpdate = DateTime.Now;
        //}
    }
}
