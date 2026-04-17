using SunExpert.TechnicalAssistance.Domain.Entity;
using SunExpert.TechnicalAssistance.Domain.Entity.Visit;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTechnicalVisitSync
    {
        public int TvID { get; set; }
        public int FltID { get; set; }
        public DateTime TvDate { get; set; }
        public int TvSupervisorPrsID { get; set; }
        public int TypeVisit { get; set; }
        public string TvObservation { get; set; }
        public string TvSupervisorName { get; set; }
        public int TvCultiveID { get; set; }
        public byte? SecStatus { get; set; }
        public byte? TvStatus { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int? ZonID { get; set; }
        public int? SzoID { get; set; }
        public Guid? UUID { get; set; }

        public virtual List<TasVisitArticleSync> TasVisitArticleSync { get; set; }
        public virtual List<TasVisitSync> TasVisitSync { get; set; }
    }

    public class TasVisitArticleSync
    {
        public string AtvID { get; set; }
        public int TvID { get; set; }
        public decimal TvaQuantity { get; set; }
        public string Unit { get; set; }
        public int TvaID { get; set; }
        public byte? SecStatus { get; set; }
        public Guid? UUID { get; set; }
        public virtual TasTechnicalVisitSync TasTechnicalVisitSync { get; set; }
    }

    public class TasVisitSync
    {
        public int VstID { get; set; }
        public int TvID { get; set; }
        public DateTime VstDate { get; set; }
        public DateTime? SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int FltID { get; set; }
        public byte? VstWasteFree { get; set; }
        public string VstNoteRecomendation { get; set; }
        public string VstObservation { get; set; }
        public byte? VstStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public int VstSupervisorPrsID { get; set; }
        public int CmaID { get; set; }
        public int ZonID { get; set; }
        public int SzoID { get; set; }
        public string VstNumber { get; set; }
        public string VstSerie { get; set; }
        public byte PrdSignature { get; set; }
        public int CmaId { get; set; }
        public string VstLatitude { get; set; }
        public string VstLongitude { get; set; }
        public Guid? UUID { get; set; }

        public virtual List<TasVisitPerformedApplicationSync> TasVisitPerformedApplicationSync { get; set; }
        public virtual List<TasVisitStagePhenologicalSync> TasVisitStagePhenologicalSync { get; set; }
        public virtual List<TasVisitPhytosanitaryEvaluationSync> TasVisitPhytosanitaryEvaluationSync { get; set; }
        public virtual List<TasVisitPerformedActivitiesSync> TasVisitPerformedActivitiesSync { get; set; }
        public virtual List<TasVisitInstallationEvaluationSync> TasVisitInstallationEvaluationSync { get; set; }
        public virtual List<TasVisitRecomendationHeadSync> TasVisitRecomendationHeadSync { get; set; }
        public virtual List<TasVisitActivityCulturalSync> TasVisitActivityCulturalSync { get; set; }
        public virtual List<TasVisitRecomendationObsSync> TasVisitRecomendationObsSync { get; set; }
    }

    public class TasVisitPerformedApplicationSync
    {
        public virtual TasVisitSync TasVisitSync { get; set; }
        public virtual List<TasVisitProductApplicationSync> TasVisitProductApplicationSync { get; set; }
        public int PapID { get; set; }
        public int VstID { get; set; }
        public decimal PapLiterWater { get; set; }
        public DateTime PapDate { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeFocused { get; set; }
        public byte? TypeApplication { get; set; }
        public DateTime PapDateEnd { get; set; }
        public decimal PapFuelExpense { get; set; }
        public Guid? UUID { get; set; }
    }

    public class TasVisitProductApplicationSync
    {
        public virtual TasVisitPerformedApplicationSync TasVisitPerformedApplicationSync { get; set; }
        public int PpaID { get; set; }
        public int PapID { get; set; }
        public string PpaObservation { get; set; }
        public byte TypeUnit { get; set; }
        public int? LsID { get; set; }
        public decimal PpaDose { get; set; }
        public decimal AmountTotal { get; set; }
        public byte TypeAplication { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public Guid? UUID { get; set; }
    }

    public class TasVisitStagePhenologicalSync
    {
        public virtual TasVisitSync TasVisitSync { get; set; }
        public int StpID { set; get; }
        public byte TypeStatePhenological { set; get; }
        public decimal StpPercentage { set; get; }
        public int VstID { set; get; }
        public byte? SecStatus { set; get; }
        public DateTime SecCreate { set; get; }
        public DateTime? SecUpdate { set; get; }
        public int UsrCreateID { set; get; }
        public int? UsrUpdateID { set; get; }
        public Guid? UUID { get; set; }
    }

    public class TasVisitPhytosanitaryEvaluationSync
    {
        public virtual TasVisitSync TasVisitSync { get; set; }
        public int PheID { get; set; }
        public decimal PhePercentage { get; set; }
        public byte TypeOrganPlant { get; set; }
        public int PlID { get; set; }
        public int VstID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public Guid? UUID { get; set; }
    }

    public class TasVisitPerformedActivitiesSync
    {
        public virtual TasVisitSync TasVisitSync { get; set; }
        public int PacID { get; set; }
        public DateTime PacBeginDate { get; set; }
        public DateTime PacEndDate { get; set; }
        public byte? TypeActivity { get; set; }
        public int VstID { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeIrrigation { get; set; }
        public byte? TypeDetailIrrigation { get; set; }
        public decimal? PacFlowIrrigation { get; set; }
        public decimal? PacTimeIrrigation { get; set; }
        public decimal? PacFuelCost { get; set; }
        public int? PacNumberOfTrees { get; set; }
        public byte? TypeWeeding { get; set; }
        public int? PacAmountFuelGallons { get; set; }
        public byte? TypeTrap { get; set; }
        public int? PacNumberTrap { get; set; }
        public Guid? UUID { get; set; }
    }

    public class TasVisitInstallationEvaluationSync
    {
        public virtual TasVisitSync TasVisitSync { get; set; }
        public int IneID { get; set; }
        public int VstID { get; set; }
        public byte? TypeInstallation { get; set; }
        public byte? IneStatus { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public Guid? UUID { get; set; }
    }

    public class TasVisitRecomendationHeadSync
    {
        public virtual TasVisitSync TasVisitSync { get; set; }
        public virtual List<TasVisitRecomendationSync> TasVisitRecomendationSync { get; set; }
        public int RchID { get; set; }
        public string RchNote { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public int UsrCreateID { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int? UsrUpdateID { get; set; }
        public int VstID { get; set; }
        public Guid? UUID { get; set; }
    }

    public class TasVisitRecomendationSync
    {
        public int RcmID { get; set; }
        public int RchID { get; set; }
        public int PlID { get; set; }
        public byte? TypeApplication { get; set; }
        public int LsID { get; set; }
        public decimal RcmDose { get; set; }
        public byte TypeUnit { get; set; }
        public byte? SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public byte? TypeOrder { get; set; }
        public Guid? UUID { get; set; }
        public virtual TasVisitRecomendationHeadSync TasVisitRecomendationHeadSync { get; set; }


    }

    public class TasVisitActivityCulturalSync
    {
        public virtual TasVisitSync TasVisitSync { get; set; }
        public int AcuID { get; set; }
        public string AcuObservation { get; set; }
        public int VstID { get; set; }
        public byte? TypeActivity { get; set; }
        public byte? AcuStatus { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int UsrUpdateID { get; set; }
        public Guid? UUID { get; set; }
    }

    public class TasVisitRecomendationObsSync
    {
        public virtual TasVisitSync TasVisitSync { get; set; }
        public int RobID { get; set; }
        public string RobObs { get; set; }
        public byte SecStatus { get; set; }
        public DateTime SecCreate { get; set; }
        public DateTime? SecUpdate { get; set; }
        public int UsrCreateID { get; set; }
        public int? UsrUpdateID { get; set; }
        public int VstID { get; set; }
        public Guid? UUID { get; set; }
    }
}


