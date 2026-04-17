using SunExpert.TechnicalAssistance.Domain.Customize.TasVisit;
using System;
using System.Collections.Generic;

namespace SunExpert.TechnicalAssistance.Domain.Customize
{
    public class TasVisitCE
    {
        public int? VstID { get; set; }
        public int? TvID { get; set; }
        public int? NtpID { get; set; }
        public string NtpSupervisorName { get; set; }
        public DateTime? VstDate { get; set; }
        public int? FltID { get; set; }
        public string FltName { get; set; }
        public byte? VstWasteFree { get; set; }
        public string VstNoteRecomendation { get; set; }

        public string VstObservation { get; set; }
        public byte? VstStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }

        public int? SzoID { get; set; }
        public string FagName { get; set; }
        public string TypeCultiveName { get; set; }
        public byte? TypeCultive { get; set; }
        public string VrtName { get; set; }
        public string TypeCropName { get; set; }
        public string TypeSupplierName { get; set; }
        public string PrdCardName { get; set; }
        public string FagAddress { get; set; }

        public DateTime? VstBeginDate { get; set; }
        public DateTime? VstEndDate { get; set; }

        public int? VstSupervisorPrsID { get; set; }
        public int? ZonID { get; set; }
        public string SzoDescription { get; set; }
        public string ZonDescription { get; set; }
        public string VstNumber { get; set; }
        public string VstSerie { get; set; }
        public byte? PrdSignature { get; set; }

        public int? CountApplications { get; set; }
        public int? CountPhenological { get; set; }
        public int? CountActiCult { get; set; }
        public int? CountPhytoEval { get; set; }
        public int? CountActivi { get; set; }
        public int? CountRecomen { get; set; }
        public int? CountInstallEvaluat { get; set; }
        public int? CountRecomObs { get; set; }


        public int? DaysLastDateVisit { get; set; }
        public int? CmaID { get; set; }
        public string CmaName { get; set; }
        public string VstLatitude { get; set; }
        public string VstLongitude { get; set; }

        public virtual List<TasVisitActivityCulturalCE> TasVisitActivityCulturals { get; set; }
        public virtual List<TasVisitInstallationEvaluationCE> TasVisitInstallationEvaluations { get; set; }
        public virtual List<TasVisitPerformedActivitiesCE> TasVisitPerformedActivities { get; set; }
        public virtual List<TasVisitPerformedApplicationCE> TasVisitPerformedApplications { get; set; }
        public virtual List<TasVisitPhytosanitaryEvaluationCE> TasVisitPhytosanitaryEvaluations { get; set; }
        public virtual List<TasVisitRecomendationCE> TasVisitRecomendations { get; set; }
        public virtual List<TasVisitStagePhenologicalCE> TasVisitStagePhenologicals { get; set; }

        #region PDF Leyner
        public virtual List<TasVisitRecomendationObsCE> TasVisitRecomendationObs { get; set; }
        public virtual List<TasVisitRecomendationHeadCE> TasVisitRecomendationHeads { get; set; }
        #endregion
    }
}
