using System;
using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Entity;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTechnicalVisit
    {
        public int TvID { get; set; }
        public int FltID { get; set; }
        public DateTime TvDate { get; set; }
        public int TvSupervisorPrsID { get; set; }
        public int TypeVisit { get; set; }
        public string TvObservation { get; set; }
        public int TvCultiveID { get; set; }
        public byte? SecStatus { get; set; }
        public byte? TvStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public Guid? UUID { get; set; }


        public virtual List<TasVisitArticle> DetailsMaterial { get; set; }
        public virtual List<TasVisit> TasVisits { get; set; }
    }
}


