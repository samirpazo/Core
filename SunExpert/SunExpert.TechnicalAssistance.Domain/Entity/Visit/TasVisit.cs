using System;
using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasVisit
    {
        public virtual List<TasVisitActivityCultural> TasVisitActivityCulturals { get; set; }
        public virtual List<TasVisitInstallationEvaluation> TasVisitInstallationEvaluations { get; set; }
        public virtual List<TasVisitPerformedActivities> TasVisitPerformedActivities { get; set; }
        public virtual List<TasVisitPerformedApplication> TasVisitPerformedApplications { get; set; }
        public virtual List<TasVisitPhytosanitaryEvaluation> TasVisitPhytosanitaryEvaluations { get; set; }
        //public virtual List<TasVisitRecomendation> TasVisitRecomendations { get; set; }
        public virtual List<TasVisitStagePhenological> TasVisitStagePhenologicals { get; set; }
        public virtual List<TasVisitRecomendationObs> TasVisitRecomendationObs { get; set; }
        public virtual List<TasVisitRecomendationHead> TasVisitRecomendationHead { get; set; }

        public int VstID { get; set; }
        public int TvID { get; set; }
        //public int NtpID { get; set; }
        public DateTime VstDate { get; set; }
        public int FltID { get; set; }
        public byte? VstWasteFree { get; set; }
        public string VstNoteRecomendation { get; set; }

        public string VstObservation { get; set; }
        public byte? VstStatus { get; set; }
        public byte? SecStatus { get; set; }

        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }

        public int VstSupervisorPrsID { get; set; }
        public int ZonID { get; set; }
        public int SzoID { get; set; }
        public string VstNumber { get; set; }
        public string VstSerie { get; set; }

        public byte PrdSignature { get; set; }
        public int CmaId { get; set; }
        public string VstLatitude { get; set; }
        public string VstLongitude { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public Guid? UUID { get; set; }
        //public virtual TasTechnicalVisit TasTechnicalVisit { get; set; }
    }
}
