using System;
using System.Collections.Generic;
using SunExpert.TechnicalAssistance.Domain.Customize;

namespace SunExpert.TechnicalAssistance.Domain
{
    public class TasTechnicalVisitCE
    {
        public int? TvID { get; set; }
        public DateTime? TvDate { get; set; }
        public string FltName { get; set; }
        public int? FltID { get; set; }
        public int? PrdID { get; set; }
        public int? FagID { get; set; }
        public string PrdText { get; set; }
        public string PrdCardName { get; set; }
        public string TvSupervisorName { get; set; }
        public int? TvSupervisorPrsID { get; set; }
        public int? TypeVisit { get; set; }
        public string TypeVisitName { get; set; }
        public byte? TypeCultive { get; set; }
        public string TypeCultiveName { get; set; }
        public int? DedID { get; set; }

        public string TvObservation { get; set; }
        public string Cultivo { get; set; }
        public string TipoVisita { get; set; }
        public byte? TvStatus { get; set; }
        public byte? SecStatus { get; set; }
        public int? VrtID { get; set; }
        public string HvsFundText { get; set; }


        public string TypeElaboration { get; set; }
        public DateTime? DateBegin { get; set; }
        public DateTime? DateEnd { get; set; }


        //campos visitas cristhian
        public string FagName { get; set; }

        public string VrtName { get; set; }
        public string CtvName { get; set; }
        public string FltLatituded { get; set; }
        public string FltLength { get; set; }
        public decimal? FltCylinder { get; set; }

        public int? VstID { get; set; }
        public string FagAddress { get; set; }
        public string FagPlotReference { get; set; }

        public int? ListadoNsa { get; set; }
        //

        public int? NtpSuperviceID { get; set; }

        public DateTime? LastVisitDate { get; set; }
        public string NextVisitDay { get; set; }
        public int? DaysToExpire { get; set; }
        public string TypeCropName { get; set; }
        public byte? TypeCrop { get; set; }

        public string ZonName { get; set; }
        public string ZonDescription { get; set; }
        public string SzoName { get; set; }
        public int? FltPlants { get; set; }
        public decimal? FltFlow { get; set; }
        public string FltSowingYear { get; set; }
        public decimal? FltVolume { get; set; }
        public string FrcName { get; set; }
        public string ZonGroupName { get; set; }
        public decimal? FltHectares { get; set; }
        public string FltCodeOrganic { get; set; }
        public string FltCodSenasa { get; set; }
        public string CmpName { get; set; }
        public byte? StateVisit {  get; set; }
        public List<TasVisitInstallationEvaluationCE> InstallationEvaluation { get; set; }
        public List<TasVisitPerformedActivitiesCE> PerformedActivities { get; set; }
        public List<TasVisitPerformedApplicationCE> PhytosanitaryEvaluation { get; set; }
        public List<TasVisitActivityCulturalCE> VisitActivityCultural { get; set; }
        public List<TasVisitRecomendationCE> VisitRecomendation { get; set; }
    }
}

